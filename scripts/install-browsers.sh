#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT_DIR="$(cd "$SCRIPT_DIR/.." && pwd)"
PW_DIR="$ROOT_DIR/tests/CSharpAuto.Tests/bin/Debug/net11.0/.playwright"

if [ ! -d "$PW_DIR" ]; then
  echo "Building project first so Playwright runtime files are copied..."
  dotnet build "$ROOT_DIR/cSharpAuto_S4BT.sln"
fi

OS="$(uname -s)"
ARCH="$(uname -m)"

if [ "$OS" = "Darwin" ]; then
  if [ "$ARCH" = "arm64" ]; then
    NODE_BIN="$PW_DIR/node/darwin-arm64/node"
  else
    NODE_BIN="$PW_DIR/node/darwin-x64/node"
  fi
else
  if [ "$ARCH" = "aarch64" ] || [ "$ARCH" = "arm64" ]; then
    NODE_BIN="$PW_DIR/node/linux-arm64/node"
  else
    NODE_BIN="$PW_DIR/node/linux-x64/node"
  fi
fi

BROWSER="${1:-chromium}"
echo "Installing Playwright browser: $BROWSER"
"$NODE_BIN" "$PW_DIR/package/cli.js" install "$BROWSER"
