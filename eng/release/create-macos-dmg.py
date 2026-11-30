#!/usr/bin/env python3
"""Create a compressed DMG, retrying failed or hung hdiutil attempts."""

import argparse
import os
import shutil
import signal
import subprocess
import sys
import tempfile
import time
from pathlib import Path


def stop_process_group(process: subprocess.Popen[bytes]) -> None:
    try:
        os.killpg(process.pid, signal.SIGTERM)
    except ProcessLookupError:
        return
    try:
        process.wait(timeout=5)
    except subprocess.TimeoutExpired:
        try:
            os.killpg(process.pid, signal.SIGKILL)
        except ProcessLookupError:
            pass
        process.wait()


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("app", type=Path)
    parser.add_argument("output", type=Path)
    parser.add_argument("--timeout-seconds", type=int, default=180)
    parser.add_argument("--retry-delay-seconds", type=int, default=5)
    args = parser.parse_args()

    if not args.app.is_dir():
        parser.error(f"App bundle does not exist: {args.app}")
    if args.timeout_seconds < 1:
        parser.error("--timeout-seconds must be positive")
    if args.retry_delay_seconds < 0:
        parser.error("--retry-delay-seconds cannot be negative")

    args.output.parent.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory(prefix="mauigallery-dmg-") as temp_dir:
        staging = Path(temp_dir)
        shutil.copytree(args.app, staging / args.app.name, symlinks=True)
        (staging / "Applications").symlink_to("/Applications")

        command = [
            "hdiutil",
            "create",
            "-volname",
            ".NET MAUI Gallery",
            "-srcfolder",
            str(staging),
            "-ov",
            "-format",
            "UDZO",
            str(args.output),
        ]
        for attempt in range(1, 4):
            args.output.unlink(missing_ok=True)
            process = subprocess.Popen(command, start_new_session=True)
            try:
                exit_code = process.wait(timeout=args.timeout_seconds)
            except subprocess.TimeoutExpired:
                print(
                    f"::warning::hdiutil attempt {attempt} exceeded "
                    f"{args.timeout_seconds}s; stopping it.",
                    file=sys.stderr,
                )
                stop_process_group(process)
                exit_code = -1

            if exit_code == 0 and args.output.is_file() and args.output.stat().st_size > 0:
                print(f"Created {args.output}")
                return 0

            args.output.unlink(missing_ok=True)
            if attempt < 3:
                print(f"::warning::hdiutil attempt {attempt} failed; retrying.", file=sys.stderr)
                time.sleep(attempt * args.retry_delay_seconds)

        print("::error::hdiutil failed to create the disk image after three attempts.", file=sys.stderr)
        return 1


if __name__ == "__main__":
    raise SystemExit(main())
