import json
import os
import subprocess
import tempfile
import unittest
from pathlib import Path


ROOT = Path(__file__).resolve().parents[3]
RELEASE_SCRIPT = ROOT / "eng/release/github-release.sh"
DMG_SCRIPT = ROOT / "eng/release/create-macos-dmg.py"
MACOS_SMOKE_SCRIPT = ROOT / "eng/release/smoke-test-macos-app.py"
APPIMAGETOOL_WRAPPER = ROOT / "eng/release/appimagetool-wrapper.sh"


FAKE_GH = r"""#!/usr/bin/env python3
import hashlib
import json
import os
import pathlib
import sys

state_path = pathlib.Path(os.environ["FAKE_GH_STATE"])
if state_path.exists():
    state = json.loads(state_path.read_text())
else:
    state = {"releases": []}

def save():
    state_path.write_text(json.dumps(state))

args = sys.argv[1:]
if args[0] == "api":
    path = next(arg for arg in args if arg.startswith("repos/"))
    if path.endswith("/releases/generate-notes"):
        print(json.dumps({"body": "generated notes"}))
    elif "/assets?" in path:
        release_id = int(path.split("/releases/")[1].split("/")[0])
        release = next(item for item in state["releases"] if item["id"] == release_id)
        print(json.dumps(release["assets"]))
    elif "/releases/assets/" in path:
        asset_id = int(path.rsplit("/", 1)[1])
        for release in state["releases"]:
            release["assets"] = [asset for asset in release["assets"] if asset["id"] != asset_id]
        save()
    elif path.endswith("/releases?per_page=100"):
        print(json.dumps(state["releases"]))
    else:
        raise SystemExit(f"unexpected gh api path: {path}")
elif args[:2] == ["release", "create"]:
    state["releases"].append({
        "id": 123,
        "tag_name": args[2],
        "draft": True,
        "assets": [],
    })
    save()
elif args[:2] == ["release", "upload"]:
    release = next(item for item in state["releases"] if item["tag_name"] == args[2])
    for arg in args[3:]:
        path = pathlib.Path(arg)
        if not path.is_file():
            continue
        digest = "sha256:" + hashlib.sha256(path.read_bytes()).hexdigest()
        release["assets"] = [asset for asset in release["assets"] if asset["name"] != path.name]
        release["assets"].append({
            "id": len(release["assets"]) + 1,
            "name": path.name,
            "digest": digest,
        })
    save()
elif args[:2] == ["release", "edit"]:
    release = next(item for item in state["releases"] if item["tag_name"] == args[2])
    if "--draft=false" in args:
        release["draft"] = False
    if "--notes-file" in args:
        release["body"] = pathlib.Path(args[args.index("--notes-file") + 1]).read_text()
    save()
else:
    raise SystemExit(f"unexpected gh command: {args}")
"""


MOCK_HDIUTIL = r"""#!/usr/bin/env python3
import os
import pathlib
import sys
import time

state = pathlib.Path(os.environ["MOCK_HDIUTIL_STATE"])
count = int(state.read_text()) + 1 if state.exists() else 1
state.write_text(str(count))
output = pathlib.Path(sys.argv[-1])
if os.environ.get("MOCK_HDIUTIL_MODE") == "timeout":
    time.sleep(30)
elif count == 1:
    output.write_bytes(b"partial image")
    raise SystemExit(1)
else:
    output.write_bytes(b"complete image")
"""


class ReleaseScriptTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.temp_path = Path(self.temp.name)
        self.artifacts = self.temp_path / "artifacts"
        self.runner_temp = self.temp_path / "runner"
        self.runner_temp.mkdir()
        self.state = self.temp_path / "gh-state.json"
        self.env = os.environ | {
            "RUNNER_TEMP": str(self.runner_temp),
            "VERSION": "1.2.3",
            "BUILD": "42",
            "GITHUB_REPOSITORY": "jfversluis/maui-gallery",
            "GITHUB_REF_TYPE": "branch",
            "GITHUB_REF_NAME": "main",
            "GITHUB_SERVER_URL": "https://github.com",
            "GITHUB_RUN_ID": "1234",
            "FAKE_GH_STATE": str(self.state),
        }
        self.make_artifacts("42")

    def tearDown(self):
        self.temp.cleanup()

    def make_artifacts(self, build):
        files = (
            (f"linux-1.2.3-{build}-linux-x64", "gallery-x64.AppImage", b"x64 appimage"),
            (f"linux-1.2.3-{build}-linux-x64", "gallery-x64.AppImage.zsync", b"x64 update"),
            (f"linux-1.2.3-{build}-linux-arm64", "gallery-arm64.AppImage", b"arm64 appimage"),
            (f"linux-1.2.3-{build}-linux-arm64", "gallery-arm64.AppImage.zsync", b"arm64 update"),
            (f"macos-appkit-1.2.3-{build}-osx-arm64", "gallery-arm64.dmg", b"arm64 dmg"),
            (f"macos-appkit-1.2.3-{build}-osx-x64", "gallery-x64.dmg", b"x64 dmg"),
        )
        for directory, name, content in files:
            path = self.artifacts / directory / name
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_bytes(content)

    def run_release_script(self, mode=None, env=None, check=True):
        result = subprocess.run(
            ["bash", str(RELEASE_SCRIPT), str(self.artifacts), *([mode] if mode else [])],
            cwd=ROOT,
            env=self.env | (env or {}),
            text=True,
            stdout=subprocess.PIPE,
            stderr=subprocess.STDOUT,
            check=False,
        )
        if check:
            self.assertEqual(result.returncode, 0, result.stdout)
        return result

    def test_prepare_stages_named_assets_and_checksums(self):
        self.run_release_script()
        assets = self.runner_temp / "release-assets"
        self.assertEqual(
            sorted(path.name for path in assets.iterdir()),
            [
                "MauiGallery-1.2.3-42-linux-arm64.AppImage",
                "MauiGallery-1.2.3-42-linux-arm64.AppImage.zsync",
                "MauiGallery-1.2.3-42-linux-x64.AppImage",
                "MauiGallery-1.2.3-42-linux-x64.AppImage.zsync",
                "MauiGallery-1.2.3-42-macos-appkit-apple-silicon.dmg",
                "MauiGallery-1.2.3-42-macos-appkit-intel.dmg",
                "SHA256SUMS",
            ],
        )
        subprocess.run(["sha256sum", "--check", "SHA256SUMS"], cwd=assets, check=True)

    def test_publish_recovers_drafts_and_refuses_to_mutate_published_release(self):
        self.run_release_script()
        fake_bin = self.temp_path / "bin"
        fake_bin.mkdir()
        fake_gh = fake_bin / "gh"
        fake_gh.write_text(FAKE_GH)
        fake_gh.chmod(0o755)
        publish_env = {
            "PATH": f"{fake_bin}:{os.environ['PATH']}",
            "GITHUB_REF_TYPE": "tag",
            "GITHUB_REF_NAME": "v1.2.3",
            "GH_TOKEN": "test-token",
        }

        self.run_release_script("--publish", publish_env)
        published = json.loads(self.state.read_text())["releases"][0]
        self.assertFalse(published["draft"])
        self.assertEqual(len(published["assets"]), 7)
        self.assertIn("generated notes", published["body"])

        original_assets = {
            asset["name"]: asset["digest"] for asset in published["assets"]
        }
        published["draft"] = True
        published["assets"].append({"id": 99, "name": "obsolete.AppImage", "digest": "sha256:obsolete"})
        self.state.write_text(json.dumps({"releases": [published]}))
        self.run_release_script("--publish", publish_env)
        recovered = json.loads(self.state.read_text())["releases"][0]
        self.assertFalse(recovered["draft"])
        recovered_assets = {
            asset["name"]: asset["digest"] for asset in recovered["assets"]
        }
        self.assertEqual(recovered_assets, original_assets)

        self.make_artifacts("43")
        self.env["BUILD"] = "43"
        self.run_release_script(env=publish_env)
        before = self.state.read_text()
        result = self.run_release_script("--publish", publish_env, check=False)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("refusing to mutate published assets", result.stdout)
        self.assertEqual(self.state.read_text(), before)


class ReleaseHelperTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.temp_path = Path(self.temp.name)

    def tearDown(self):
        self.temp.cleanup()

    def test_appimagetool_wrapper_injects_update_information(self):
        args_file = self.temp_path / "args.txt"
        tool = self.temp_path / "tool"
        tool.write_text("#!/usr/bin/env bash\nprintf '%s\\n' \"$@\" > \"$ARGS_FILE\"\n")
        tool.chmod(0o755)
        env = os.environ | {
            "APPIMAGETOOL_EXECUTABLE": str(tool),
            "APPIMAGE_UPDATE_INFORMATION": "gh-releases-zsync|owner|repo|latest|App-*.AppImage.zsync",
            "ARGS_FILE": str(args_file),
        }
        subprocess.run(["bash", str(APPIMAGETOOL_WRAPPER), "AppDir", "output.AppImage"], env=env, check=True)
        self.assertEqual(
            args_file.read_text().splitlines(),
            [
                "--updateinformation",
                "gh-releases-zsync|owner|repo|latest|App-*.AppImage.zsync",
                "AppDir",
                "output.AppImage",
            ],
        )
        subprocess.run(
            [
                "bash",
                str(APPIMAGETOOL_WRAPPER),
                "--appimage-extract-and-run",
                "--no-appstream",
                "AppDir",
                "output.AppImage",
            ],
            env=env,
            check=True,
        )
        self.assertEqual(
            args_file.read_text().splitlines(),
            [
                "--appimage-extract-and-run",
                "--updateinformation",
                "gh-releases-zsync|owner|repo|latest|App-*.AppImage.zsync",
                "--no-appstream",
                "AppDir",
                "output.AppImage",
            ],
        )

    def test_dmg_creation_retries_and_times_out_hung_attempts(self):
        app = self.temp_path / "MAUI Gallery.app"
        app.mkdir()
        mock_bin = self.temp_path / "bin"
        mock_bin.mkdir()
        hdiutil = mock_bin / "hdiutil"
        hdiutil.write_text(MOCK_HDIUTIL)
        hdiutil.chmod(0o755)
        env = os.environ | {
            "PATH": f"{mock_bin}:{os.environ['PATH']}",
            "MOCK_HDIUTIL_STATE": str(self.temp_path / "hdiutil-state"),
        }
        output = self.temp_path / "first.dmg"
        subprocess.run(
            [
                "python3",
                str(DMG_SCRIPT),
                str(app),
                str(output),
                "--retry-delay-seconds",
                "0",
            ],
            env=env,
            check=True,
        )
        self.assertEqual(output.read_bytes(), b"complete image")

        timeout_state = self.temp_path / "timeout-state"
        timeout_env = env | {
            "MOCK_HDIUTIL_MODE": "timeout",
            "MOCK_HDIUTIL_STATE": str(timeout_state),
        }
        failed_output = self.temp_path / "timeout.dmg"
        result = subprocess.run(
            [
                "python3",
                str(DMG_SCRIPT),
                str(app),
                str(failed_output),
                "--timeout-seconds",
                "1",
                "--retry-delay-seconds",
                "0",
            ],
            env=timeout_env,
            text=True,
            stdout=subprocess.PIPE,
            stderr=subprocess.STDOUT,
            check=False,
        )
        self.assertEqual(result.returncode, 1, result.stdout)
        self.assertFalse(failed_output.exists())

    def test_macos_launch_smoke_detects_early_exit(self):
        executable = self.temp_path / "app"
        executable.write_text("#!/usr/bin/env python3\nimport time\ntime.sleep(30)\n")
        executable.chmod(0o755)
        subprocess.run(
            ["python3", str(MACOS_SMOKE_SCRIPT), str(executable), "--architecture", "arm64", "--seconds", "1"],
            check=True,
        )

        executable.write_text("#!/usr/bin/env python3\nraise SystemExit(7)\n")
        result = subprocess.run(
            ["python3", str(MACOS_SMOKE_SCRIPT), str(executable), "--architecture", "arm64", "--seconds", "1"],
            text=True,
            stdout=subprocess.PIPE,
            stderr=subprocess.STDOUT,
            check=False,
        )
        self.assertEqual(result.returncode, 1)
        self.assertIn("status 7", result.stdout)


if __name__ == "__main__":
    unittest.main()
