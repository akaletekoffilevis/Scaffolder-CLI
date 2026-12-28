#!/usr/bin/env bash
set -euo pipefail

RID="${1:?Usage: build-tui.sh <rid>}"
REPO="$(cd "$(dirname "$0")/.." && pwd)"
TUI_DIR="$REPO/tui"
OUT_DIR="$REPO/Scaffolder/tui-bin"

case "$RID" in
  linux-x64)        TARGET="bun-linux-x64";        LIBC="glibc" ;;
  linux-musl-x64)   TARGET="bun-linux-x64-musl";   LIBC="musl" ;;
  linux-arm64)      TARGET="bun-linux-arm64";      LIBC="glibc" ;;
  linux-musl-arm64) TARGET="bun-linux-arm64-musl"; LIBC="musl" ;;
  win-x64)          TARGET="bun-windows-x64";      LIBC="glibc" ;;
  win-arm64)        TARGET="bun-windows-arm64";    LIBC="glibc" ;;
  osx-x64)          TARGET="bun-darwin-x64";       LIBC="glibc" ;;
  osx-arm64)        TARGET="bun-darwin-arm64";     LIBC="glibc" ;;
  *) echo "TUI non disponible pour $RID (ignoré)."; exit 0 ;;
esac

mkdir -p "$OUT_DIR"
if [[ "$RID" == win-* ]]; then EXE="scaffold-tui-$RID.exe"; else EXE="scaffold-tui-$RID"; fi
TMP_EXE="$OUT_DIR/$EXE"
GZ="$TMP_EXE.gz"

# Sur Git Bash/MSYS2, bun.exe attend un chemin Windows.
BUN_OUT="$TMP_EXE"
if command -v cygpath >/dev/null 2>&1; then BUN_OUT="$(cygpath -w "$TMP_EXE")"; fi

(
  cd "$TUI_DIR"
  bun install --frozen-lockfile --os="*" --cpu="*" --libc="*"
  bun build --compile --target="$TARGET" --define "process.env.OPENTUI_LIBC=\"$LIBC\"" ./src/main.ts --outfile "$BUN_OUT"
)

gzip -9 -c "$TMP_EXE" > "$GZ"
rm -f "$TMP_EXE"
echo "TUI prêt: $GZ"
