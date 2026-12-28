param([Parameter(Mandatory = $true)][string]$Rid)

$ErrorActionPreference = "Stop"
$repo = Split-Path -Parent $PSScriptRoot
$tuiDir = Join-Path $repo "tui"
$outDir = Join-Path $repo "Scaffolder\tui-bin"

$targets = @{
  "linux-x64"       = "bun-linux-x64"
  "linux-musl-x64"  = "bun-linux-x64-musl"
  "linux-arm64"     = "bun-linux-arm64"
  "linux-musl-arm64"= "bun-linux-arm64-musl"
  "win-x64"         = "bun-windows-x64"
  "win-arm64"       = "bun-windows-arm64"
  "osx-x64"         = "bun-darwin-x64"
  "osx-arm64"       = "bun-darwin-arm64"
}

if (-not $targets.ContainsKey($Rid)) {
  Write-Host "TUI non disponible pour $Rid (ignoré)."
  exit 0
}

New-Item -ItemType Directory -Path $outDir -Force | Out-Null
$exeName = if ($Rid.StartsWith("win-")) { "scaffold-tui-$Rid.exe" } else { "scaffold-tui-$Rid" }
$tmpExe = Join-Path $outDir $exeName
$gz = "$tmpExe.gz"
$libc = if ($Rid -like "linux-musl*") { "musl" } else { "glibc" }

Push-Location $tuiDir
try {
  bun install --frozen-lockfile --os="*" --cpu="*" --libc="*"
  bun build --compile --target=$($targets[$Rid]) --define "process.env.OPENTUI_LIBC=`"$libc`"" ./src/main.ts --outfile $tmpExe
} finally {
  Pop-Location
}

if (Test-Path $gz) { Remove-Item $gz -Force }
$src = [System.IO.File]::OpenRead($tmpExe)
$dst = [System.IO.File]::Create($gz)
$compressed = [System.IO.Compression.GZipStream]::new($dst, [System.IO.Compression.CompressionLevel]::Optimal)
try { $src.CopyTo($compressed) } finally { $compressed.Dispose(); $dst.Dispose(); $src.Dispose(); Remove-Item $tmpExe -Force }
Write-Host "TUI prêt: $gz"
