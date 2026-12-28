#!/usr/bin/env bash
# Régénère tous les manifests de distribution à partir du tag et des vrais SHA-256
# des artefacts publiés. Usage: update-packaging.sh <version> <artifacts-dir> [repo-root]
set -euo pipefail

VERSION="${1:?Usage: update-packaging.sh <version> <artifacts-dir> [repo-root]}"
ARTIFACTS="${2:?}"
ROOT="${3:-$(cd "$(dirname "$0")/.." && pwd)}"
TAG="v${VERSION}"
BASE="https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/download/${TAG}"

asset_hash() {
  local name="$1"
  local file
  file="$(find "$ARTIFACTS" -type f -name "$name" -print -quit)"
  if [ -z "$file" ]; then
    echo "Artefact introuvable: $name (dans $ARTIFACTS)" >&2
    exit 1
  fi
  sha256sum "$file" | cut -d' ' -f1
}

H_LINUX_X64="$(asset_hash scaffold-linux-x64.tar.gz)"
H_LINUX_ARM64="$(asset_hash scaffold-linux-arm64.tar.gz)"
H_LINUX_MUSL_X64="$(asset_hash scaffold-linux-musl-x64.tar.gz)"
H_OSX_X64="$(asset_hash scaffold-osx-x64.tar.gz)"
H_OSX_ARM64="$(asset_hash scaffold-osx-arm64.tar.gz)"
H_WIN_X64="$(asset_hash scaffold-win-x64.tar.gz)"

cat > "$ROOT/packaging/homebrew/scaffold.rb" <<EOF
class Scaffold < Formula
  desc "CLI universel pour générer des projets dans tous les langages"
  homepage "https://github.com/akaletekoffilevis/Scaffolder-CLI"
  version "${VERSION}"
  license "MIT"

  on_macos do
    if Hardware::CPU.arm?
      url "${BASE}/scaffold-osx-arm64.tar.gz"
      sha256 "${H_OSX_ARM64}"
    else
      url "${BASE}/scaffold-osx-x64.tar.gz"
      sha256 "${H_OSX_X64}"
    end
  end

  on_linux do
    if Hardware::CPU.arm?
      url "${BASE}/scaffold-linux-arm64.tar.gz"
      sha256 "${H_LINUX_ARM64}"
    else
      url "${BASE}/scaffold-linux-x64.tar.gz"
      sha256 "${H_LINUX_X64}"
    end
  end

  def install
    bin.install "scaffold"
  end

  test do
    system "#{bin}/scaffold", "--version"
  end
end
EOF

cat > "$ROOT/packaging/scoop/scaffold.json" <<EOF
{
  "version": "${VERSION}",
  "description": "CLI universel pour generer des projets dans tous les langages",
  "homepage": "https://github.com/akaletekoffilevis/Scaffolder-CLI",
  "license": "MIT",
  "architecture": {
    "64bit": {
      "url": "${BASE}/scaffold-win-x64.tar.gz",
      "hash": "${H_WIN_X64}"
    },
    "arm64": {
      "url": "${BASE}/scaffold-win-arm64.tar.gz",
      "hash": "$(asset_hash scaffold-win-arm64.tar.gz)"
    }
  },
  "bin": "scaffold.exe"
}
EOF

cat > "$ROOT/packaging/chocolatey/tools/chocolateyinstall.ps1" <<EOF
\$ErrorActionPreference = 'Stop'
\$toolsDir = "\$(Split-Path -parent \$MyInvocation.MyCommand.Definition)"
\$url = '${BASE}/scaffold-win-x64.tar.gz'
\$checksum = '${H_WIN_X64}'

\$packageArgs = @{
  packageName    = 'scaffold'
  url            = \$url
  checksum       = \$checksum
  checksumType   = 'sha256'
  unzipLocation  = \$toolsDir
}

Install-ChocolateyZipPackage @packageArgs
Install-ChocolateyPath -PathToInstall (Join-Path \$toolsDir 'scaffold.exe') -PathType 'Machine'
EOF

sed -i "s|<version>.*</version>|<version>${VERSION}</version>|" "$ROOT/packaging/chocolatey/scaffold.nuspec"

cat > "$ROOT/packaging/snap/snapcraft.yaml" <<EOF
name: scaffold
version: '${VERSION}'
summary: CLI universel pour generer des projets
description: |
  Scaffolder genere des projets prets a coder dans 15 ecosystemes.
  107 commandes, interface terminal et web, mise a jour automatique.
grade: stable
confinement: strict
base: core22
parts:
  scaffold:
    plugin: dump
    source: ${BASE}/scaffold-linux-x64.tar.gz
    source-checksum: sha256/${H_LINUX_X64}
    organize:
      scaffold: bin/scaffold
EOF

cat > "$ROOT/packaging/flatpak/com.scaffolder.Scaffold.yml" <<EOF
app-id: com.scaffolder.Scaffold
runtime: org.freedesktop.Platform
runtime-version: '23.08'
sdk: org.freedesktop.Sdk
command: scaffold
modules:
  - name: scaffold
    buildsystem: simple
    build-commands:
      - install -D scaffold /app/bin/scaffold
    sources:
      - type: archive
        url: ${BASE}/scaffold-linux-x64.tar.gz
        sha256: ${H_LINUX_X64}
EOF

sed -i "s|\"version\": \".*\"|\"version\": \"${VERSION}\"|" "$ROOT/packaging/npm/package.json"
sed -i "s|releases/latest/download/scaffold_[0-9.]*_amd64.deb|releases/latest/download/scaffold_${VERSION}_amd64.deb|g" "$ROOT/packaging/README.md"

# À utiliser par le job de release: sommes de contrôle de toutes les archives.
(
  cd "$ARTIFACTS"
  find . -type f -name 'scaffold-*.tar.gz' -exec sha256sum {} \; | sed 's|^\./||' | sort -k2 > SHA256SUMS.txt
)

echo " manifests mis à jour pour ${VERSION} (${TAG})"
