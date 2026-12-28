$ErrorActionPreference = 'Stop'
$toolsDir = "$(Split-Path -parent $MyInvocation.MyCommand.Definition)"
$url = 'https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/download/v2.7.0/scaffold-win-x64.tar.gz'
$checksum = 'b0fc9e413895dc40b00c558457e379ea610addc05f2e169faabb95d559edf6b5'

$packageArgs = @{
  packageName    = 'scaffold'
  url            = $url
  checksum       = $checksum
  checksumType   = 'sha256'
  unzipLocation  = $toolsDir
}

Install-ChocolateyZipPackage @packageArgs
Install-ChocolateyPath -PathToInstall (Join-Path $toolsDir 'scaffold.exe') -PathType 'Machine'
