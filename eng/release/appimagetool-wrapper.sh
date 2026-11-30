#!/usr/bin/env bash
set -euo pipefail

: "${APPIMAGETOOL_EXECUTABLE:?APPIMAGETOOL_EXECUTABLE must point to a verified appimagetool binary}"
: "${APPIMAGE_UPDATE_INFORMATION:?APPIMAGE_UPDATE_INFORMATION must define the AppImage update channel}"

if [[ ${1-} == "--appimage-extract-and-run" ]]; then
    shift
    exec "$APPIMAGETOOL_EXECUTABLE" --appimage-extract-and-run \
        --updateinformation "$APPIMAGE_UPDATE_INFORMATION" "$@"
fi

exec "$APPIMAGETOOL_EXECUTABLE" --updateinformation "$APPIMAGE_UPDATE_INFORMATION" "$@"
