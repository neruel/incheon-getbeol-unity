#!/usr/bin/env bash
# Publish Build/Web to the gh-pages branch (GitHub Pages). Run from the project root after CoastBuild.Web.
# Uses a throwaway clone of gh-pages so the main working tree is never touched; normal (non-force) push.
set -euo pipefail
ROOT="$(pwd)"
[ -f "$ROOT/Build/Web/index.html" ] || { echo "Build/Web missing - run CoastBuild.Web first"; exit 1; }
SRC="$(git rev-parse --short HEAD)"
REMOTE="$(git remote get-url origin)"
TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT
git clone -q --depth 1 --branch gh-pages "$REMOTE" "$TMP"
cd "$TMP"
find . -mindepth 1 -maxdepth 1 ! -name .git -exec rm -rf {} +
cp -r "$ROOT/Build/Web/." .
touch .nojekyll
git config user.name "$(git -C "$ROOT" config user.name)"
git config user.email "$(git -C "$ROOT" config user.email)"
git add -A
if git diff --cached --quiet; then echo "nothing to deploy"; exit 0; fi
git commit -q -m "Deploy Unity Web build (main $SRC)"
git push -q origin gh-pages
echo "deployed main $SRC -> gh-pages $(git rev-parse --short HEAD)"
