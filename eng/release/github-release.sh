#!/usr/bin/env bash
# Prepares direct-download packages, then publishes them only after provenance is attested.
#
# Usage: eng/release/github-release.sh <artifacts folder> [--publish]
# Environment: VERSION, BUILD, GH_TOKEN, GITHUB_REPOSITORY, GITHUB_REF_TYPE, GITHUB_REF_NAME, GITHUB_SERVER_URL,
# GITHUB_RUN_ID, RUNNER_TEMP.
set -euo pipefail
shopt -s nullglob

artifacts="${1:?Usage: $0 <artifacts folder> [--publish]}"
mode="${2:-prepare}"
if [[ "$mode" != prepare && "$mode" != --publish ]]; then
  echo "Usage: $0 <artifacts folder> [--publish]" >&2
  exit 2
fi

assets="${RUNNER_TEMP:-$(pwd)}/release-assets"

add() {
  local matches=()
  # The pattern is expanded on purpose (nullglob), so it isn't quoted.
  # shellcheck disable=SC2206
  matches=($1)
  local platform="$2" extension="$3"
  if (( ${#matches[@]} != 1 )); then
    echo "::error::Expected one $platform package for '$1', found ${#matches[@]}."
    exit 1
  fi
  local file="${matches[0]}" name="MauiGallery-$VERSION-$BUILD-$platform.$extension"
  cp "$file" "$assets/$name"
  echo "$(basename "$file") -> $name"
}

if [[ "$mode" == prepare ]]; then
  rm -rf "$assets"
  mkdir -p "$assets"

  add "$artifacts/linux-${VERSION}-${BUILD}-linux-x64/*.AppImage" linux-x64 AppImage
  add "$artifacts/linux-${VERSION}-${BUILD}-linux-x64/*.AppImage.zsync" linux-x64 AppImage.zsync
  add "$artifacts/linux-${VERSION}-${BUILD}-linux-arm64/*.AppImage" linux-arm64 AppImage
  add "$artifacts/linux-${VERSION}-${BUILD}-linux-arm64/*.AppImage.zsync" linux-arm64 AppImage.zsync
  add "$artifacts/macos-appkit-${VERSION}-${BUILD}-osx-arm64/*.dmg" macos-appkit-apple-silicon dmg
  add "$artifacts/macos-appkit-${VERSION}-${BUILD}-osx-x64/*.dmg" macos-appkit-intel dmg
  (cd "$assets" && sha256sum ./*.AppImage ./*.AppImage.zsync ./*.dmg > SHA256SUMS)

  echo "Prepared direct-download release assets:"
  ls -lh "$assets"
  exit 0
fi

if [[ "$GITHUB_REF_TYPE" != tag || "$GITHUB_REF_NAME" != v"$VERSION" ]]; then
  echo "::error::Publishing requires a v$VERSION tag; found $GITHUB_REF_NAME ($GITHUB_REF_TYPE)."
  exit 1
fi
if [[ ! -f "$assets/SHA256SUMS" ]]; then
  echo "::error::Prepared release assets are missing at $assets."
  exit 1
fi

repository="${GITHUB_REPOSITORY:?GITHUB_REPOSITORY is required}"
tag="$GITHUB_REF_NAME"
notes_file="${RUNNER_TEMP:-$(pwd)}/release-notes.md"
highlights="$(cat eng/release/whatsnew/whatsnew-en-US)"
run_url="$GITHUB_SERVER_URL/$repository/actions/runs/$GITHUB_RUN_ID"
cat > "$notes_file" <<EOF
**What's new**

$highlights

**Store and web links**

Store availability may vary by region and release status.

- [App Store (iPhone, iPad and Mac Catalyst)](https://apps.apple.com/app/id6839980440)
- [Google Play](https://play.google.com/store/apps/details?id=com.jfversluis.mauigallery)
- [Microsoft Store](https://apps.microsoft.com/detail/9NMT1SVSFG7V)
- [Web version](https://gallery.dotnetmaui.com)

**Direct downloads**

- Linux GTK4: x64 and arm64 AppImages with delta-update metadata. Requires GTK 4.14+ and WebKitGTK 6.0. Make the
  file executable with \`chmod +x <file>.AppImage\`, then run it. If it cannot mount in your environment, use
  \`--appimage-extract-and-run\`.
- Native macOS AppKit: Apple silicon and Intel DMGs. Requires macOS 14 or later. Open the DMG and drag the app to
  Applications.

The Linux and macOS AppKit builds are previews. Compare a downloaded file's checksum with \`SHA256SUMS\` using
\`sha256sum <file>\` on Linux or \`shasum -a 256 <file>\` on macOS. Verify build provenance with
\`gh attestation verify <file> --repo $repository\`.

Packages were built by [this Release run]($run_url). The generated release notes below list the changes since the
previous release.
EOF

generated_notes="$(gh api "repos/$repository/releases/generate-notes" --method POST -f "tag_name=$tag" --jq '.body')"
printf '\n%s\n' "$generated_notes" >> "$notes_file"

get_release() {
  local releases
  releases="$(gh api --paginate "repos/$repository/releases?per_page=100" | jq -s 'add')"
  jq -c --arg tag "$tag" '[.[] | select(.tag_name == $tag)][0] // empty' <<< "$releases"
}

get_assets() {
  gh api --paginate "repos/$repository/releases/$1/assets?per_page=100" | jq -s 'add'
}

verify_assets() {
  local remote_assets="$1"
  local expected_count actual_count name remote_digest local_digest
  expected_count="$(find "$assets" -maxdepth 1 -type f | wc -l | tr -d ' ')"
  actual_count="$(jq 'length' <<< "$remote_assets")"
  if [[ "$actual_count" != "$expected_count" ]]; then
    echo "::error::Release has $actual_count assets; expected $expected_count."
    return 1
  fi

  while IFS=$'\t' read -r name remote_digest; do
    if [[ ! -f "$assets/$name" ]]; then
      echo "::error::Unexpected release asset: $name."
      return 1
    fi
    local_digest="sha256:$(sha256sum "$assets/$name" | cut -d ' ' -f 1)"
    if [[ "$remote_digest" != "$local_digest" ]]; then
      echo "::error::Digest mismatch for release asset $name (expected $local_digest, found ${remote_digest:-missing})."
      return 1
    fi
  done < <(jq -r '.[] | [.name, (.digest // "")] | @tsv' <<< "$remote_assets")
}

release="$(get_release)"
if [[ -z "$release" ]]; then
  gh release create "$tag" --draft --verify-tag --title "$tag" --notes-file "$notes_file"
  release="$(get_release)"
  if [[ -z "$release" ]]; then
    echo "::error::Could not find the newly-created draft release for $tag."
    exit 1
  fi
fi

release_id="$(jq -r '.id' <<< "$release")"
is_draft="$(jq -r '.draft' <<< "$release")"
remote_assets="$(get_assets "$release_id")"

if [[ "$is_draft" != true ]]; then
  if verify_assets "$remote_assets"; then
    echo "Published release $tag already has the expected assets and SHA-256 digests; leaving it unchanged."
    exit 0
  fi
  echo "::error::Published release $tag differs from this build; refusing to mutate published assets."
  exit 1
fi

# Drafts are safe to repair: remove obsolete assets, replace matching names, then verify every digest before publishing.
while IFS=$'\t' read -r asset_id asset_name; do
  if [[ ! -f "$assets/$asset_name" ]]; then
    gh api --method DELETE "repos/$repository/releases/assets/$asset_id"
  fi
done < <(jq -r '.[] | [.id, .name] | @tsv' <<< "$remote_assets")

gh release upload "$tag" "$assets"/* --clobber
gh release edit "$tag" --notes-file "$notes_file"
remote_assets="$(get_assets "$release_id")"
verify_assets "$remote_assets"
gh release edit "$tag" --draft=false

echo "### GitHub release [$tag]($GITHUB_SERVER_URL/$repository/releases/tag/$tag)" >> "${GITHUB_STEP_SUMMARY:-/dev/null}"
