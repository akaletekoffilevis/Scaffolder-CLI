$ErrorActionPreference = 'Stop'
$toolsDir = "$(Split-Path -parent $MyInvocation.MyCommand.Definition)"
$url = 'https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/download/v2.6.0/scaffold-win-x64.tar.gz'
$checksum = '001d2d3f50943d89eb8acd2c3861998ffb827899e75f5ca74187dde62a7c4534'

$packageArgs = @{
  packageName    = 'scaffold'
  url            = $url
  checksum       = $checksum
  checksumType   = 'sha256'
  unzipLocation  = $toolsDir
}

Install-ChocolateyZipPackage @packageArgs
Install-ChocolateyPath -PathToInstall (Join-Path $toolsDir 'scaffold.exe') -PathType 'Machine'
