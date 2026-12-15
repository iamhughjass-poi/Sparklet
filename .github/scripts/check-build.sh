#!/usr/bin/env bash
set -euo pipefail

site="${1:?Usage: check-build.sh path/to/web-build}"

if [[ ! -s "$site/index.html" || ! -d "$site/Build" ]]; then
  echo "::error::Expected a Unity WebGL build with index.html and a Build directory in $site."
  exit 1
fi

# Gzip/Brotli files without Unity's .unityweb fallback require server headers.
# GitHub Pages does not let this workflow set those headers.
compressed=$(find "$site/Build" -type f \( -name '*.gz' -o -name '*.br' \) -print -quit)
if [[ -n "$compressed" ]]; then
  echo "::error::Unity output contains $compressed. For GitHub Pages, set Web Publishing Settings > Compression Format to Disabled (or enable Decompression Fallback for compressed builds), then commit ProjectSettings and rebuild."
  exit 1
fi

# Avoid deploying incomplete builds. Hashed filenames are also supported.
for pattern in '*.loader.js' '*.wasm*' '*.data*'; do
  if [[ -z "$(find "$site/Build" -type f -name "$pattern" -size +0c -print -quit)" ]]; then
    echo "::error::Missing WebGL build file matching $pattern in $site/Build."
    exit 1
  fi
done

touch "$site/.nojekyll"
echo "WebGL output validated: $site"
