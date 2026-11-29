#!/usr/bin/env python3
"""Launch a signed AppKit app briefly to catch startup failures in packaged builds."""

import argparse
import subprocess
import sys
from pathlib import Path


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("executable", type=Path)
    parser.add_argument("--architecture", choices=("arm64", "x86_64"), required=True)
    parser.add_argument("--seconds", type=int, default=10)
    args = parser.parse_args()

    if not args.executable.is_file():
        parser.error(f"App executable does not exist: {args.executable}")

    command = [str(args.executable)]
    if args.architecture == "x86_64":
        rosetta = subprocess.run(
            ["arch", "-x86_64", "/usr/bin/true"],
            check=False,
            stdout=subprocess.DEVNULL,
            stderr=subprocess.DEVNULL,
        )
        if rosetta.returncode != 0:
            print("::warning::Rosetta is unavailable; skipping the Intel AppKit launch smoke test.")
            return 0
        command = ["arch", "-x86_64", *command]

    with open("/tmp/mauigallery-appkit-smoke.log", "w", encoding="utf-8") as log:
        process = subprocess.Popen(command, stdout=log, stderr=subprocess.STDOUT)
        try:
            exit_code = process.wait(timeout=args.seconds)
        except subprocess.TimeoutExpired:
            process.terminate()
            try:
                process.wait(timeout=5)
            except subprocess.TimeoutExpired:
                process.kill()
                process.wait()
            print(f"AppKit {args.architecture} app remained running for {args.seconds}s.")
            return 0

    log_text = Path("/tmp/mauigallery-appkit-smoke.log").read_text(encoding="utf-8")
    print(log_text, end="", file=sys.stderr)
    print(f"::error::AppKit app exited during startup with status {exit_code}.", file=sys.stderr)
    return 1


if __name__ == "__main__":
    raise SystemExit(main())
