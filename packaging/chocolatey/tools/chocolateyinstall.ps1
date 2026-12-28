$ErrorActionPreference = 'Stop'
$toolsDir = "$(Split-Path -parent $MyInvocation.MyCommand.Definition)"
$url = 'https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/download/v2.7.0/scaffold-win-x64.tar.gz'
$checksum = 'c9e4184503b5fc6f664ac0bd31d8ace9705987e050f5b2a37f59d050c8744cc1'

$packageArgs = @{
  packageName    = 'scaffold'
  url            = $url
  checksum       = $checksum
  checksumType   = 'sha256'
  unzipLocation  = $toolsDir
}

Install-ChocolateyZipPackage @packageArgs
Install-ChocolateyPath -PathToInstall (Join-Path $toolsDir 'scaffold.exe') -PathType 'Machine'
