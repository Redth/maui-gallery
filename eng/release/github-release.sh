#!/usr/bin/env bash
# Collects direct-download packages from the Release workflow and attaches them to a GitHub release with generated
# notes. On a v* tag it creates the release (or updates its files when the run is retried); otherwise it only lists
# what it would attach.
#
# Usage: eng/release/github-release.sh <artifacts folder>
# Environment: VERSION, BUILD, GH_TOKEN, GITHUB_REPOSITORY, GITHUB_REF_TYPE, GITHUB_REF_NAME, GITHUB_SERVER_URL,
# GITHUB_RUN_ID.
set -euo pipefail
shopt -s nullglob

artifacts="${1:?Usage: $0 <artifacts folder>}"
assets="${RUNNER_TEMP:-$(pwd)}/release-assets"
rm -rf "$assets"
mkdir -p "$assets"

add() {
  # The pattern is expanded on purpose (nullglob), so it isn't quoted.
  # shellcheck disable=SC2206
  local matches=($1) platform="$2"
  if (( ${#matches[@]} != 1 )); then
    echo "::error::Expected one $platform package for '$1', found ${#matches[@]}."
    exit 1
  fi
  local file="${matches[0]}" name="MauiGallery-$VERSION-$BUILD-$platform"
  cp "$file" "$assets/$name.${file##*.}"
  echo "$(basename "$file") -> $name.${file##*.}"
}

add "$artifacts/linux-${VERSION}-${BUILD}-linux-x64/*.AppImage" linux-x64
add "$artifacts/linux-${VERSION}-${BUILD}-linux-arm64/*.AppImage" linux-arm64
add "$artifacts/macos-appkit-${VERSION}-${BUILD}-osx-arm64/*.dmg" macos-appkit-arm64
add "$artifacts/macos-appkit-${VERSION}-${BUILD}-osx-x64/*.dmg" macos-appkit-x64
(cd "$assets" && sha256sum ./*.AppImage ./*.dmg > SHA256SUMS)

run_url="$GITHUB_SERVER_URL/$GITHUB_REPOSITORY/actions/runs/$GITHUB_RUN_ID"
highlights="$(cat eng/release/whatsnew/whatsnew-en-US)"
notes="**What's new**

$highlights

**Store and web links**

Store availability may vary by region and release status.

- [App Store (iPhone, iPad and Mac Catalyst)](https://apps.apple.com/app/id6839980440)
- [Google Play](https://play.google.com/store/apps/details?id=com.jfversluis.mauigallery)
- [Microsoft Store](https://apps.microsoft.com/detail/9NMT1SVSFG7V)
- [Web version](https://gallery.dotnetmaui.com)

**Direct downloads**

- Linux GTK4: x64 and arm64 AppImages. Requires GTK 4.14+ and WebKitGTK 6.0. Make the file executable with
  \`chmod +x <file>.AppImage\`, then run it. Without FUSE 2, add \`--appimage-extract-and-run\`.
- Native macOS AppKit: Apple silicon and Intel DMGs. Requires macOS 14 or later. Open the DMG and drag the app to
  Applications.

The Linux and macOS AppKit builds are previews. Compare a downloaded file's checksum with \`SHA256SUMS\` using
\`sha256sum <file>\` on Linux or \`shasum -a 256 <file>\` on macOS. Verify build provenance with
\`gh attestation verify <file> --repo jfversluis/maui-gallery\`.

Packages were built by [this Release run]($run_url). The generated release notes below list the changes since the
previous release."

if [[ "$GITHUB_REF_TYPE" != "tag" ]]; then
  echo "Not a tag ($GITHUB_REF_NAME): skipping the GitHub release. It would attach:"
  ls -l "$assets"
  exit 0
fi

tag="$GITHUB_REF_NAME"
if gh release view "$tag" > /dev/null 2>&1; then
  echo "Release $tag exists: replacing its files."
  gh release upload "$tag" "$assets"/* --clobber
else
  gh release create "$tag" "$assets"/* --verify-tag --title "$tag" --notes "$notes" --generate-notes
fi
echo "### GitHub release [$tag]($GITHUB_SERVER_URL/$GITHUB_REPOSITORY/releases/tag/$tag)" >> "${GITHUB_STEP_SUMMARY:-/dev/null}"
