#!/usr/bin/env bash
set -euo pipefail

: "${APPIMAGETOOL_EXECUTABLE:?APPIMAGETOOL_EXECUTABLE must point to a verified appimagetool binary}"
: "${APPIMAGE_UPDATE_INFORMATION:?APPIMAGE_UPDATE_INFORMATION must define the AppImage update channel}"

exec "$APPIMAGETOOL_EXECUTABLE" --updateinformation "$APPIMAGE_UPDATE_INFORMATION" "$@"
