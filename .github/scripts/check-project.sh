#!/usr/bin/env bash
set -euo pipefail

# This template expects the Unity project at the repository root.
if [[ ! -d Assets || ! -f Packages/manifest.json || ! -f ProjectSettings/ProjectVersion.txt ]]; then
  echo "::error::Unity project missing. Copy Assets, Packages and ProjectSettings from your Unity project into the repository root and commit them."
  exit 1
fi

version=$(awk '/^m_EditorVersion:[[:space:]]*/ {print $2; exit}' ProjectSettings/ProjectVersion.txt | tr -d '\r')
if [[ ! "$version" =~ ^[0-9]+\.[0-9]+\.[0-9]+[abfp][0-9]+([a-z][0-9]+)?$ ]]; then
  echo "::error::ProjectSettings/ProjectVersion.txt has no recognizable m_EditorVersion. Open and save the project in Unity, then commit that file."
  exit 1
fi

echo "Building with Unity $version"
printf 'version=%s\n' "$version" >> "${GITHUB_OUTPUT:?GITHUB_OUTPUT must be set}"
