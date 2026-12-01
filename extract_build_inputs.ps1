param([Parameter(Mandatory=$true)][string]$InstallerPath)
$ErrorActionPreference='Stop'
if((Get-FileHash -LiteralPath $InstallerPath).Hash.ToLowerInvariant() -ne '50bc2443b5e20219b10c44f097f19d1736de9a1dbbc6892bc05102fbab79bd84'){throw '지원 설치 EXE 해시가 아닙니다'}
$asm=[Reflection.Assembly]::Load([IO.File]::ReadAllBytes((Resolve-Path -LiteralPath $InstallerPath)))
function Read-Resource($assembly,$name){$stream=$assembly.GetManifestResourceStream($name);$mem=[IO.MemoryStream]::new();$stream.CopyTo($mem);$stream.Dispose();return ,$mem.ToArray()}
function Check-Bytes($bytes,$hash){$sha=[Security.Cryptography.SHA256]::Create();if([BitConverter]::ToString($sha.ComputeHash($bytes)).Replace('-','').ToLowerInvariant() -ne $hash){throw '리소스 해시 불일치'}}
$bytes=Read-Resource $asm 'InstallerIcon'
Check-Bytes $bytes '7e0351d1ed63e05febdf42ebe3b0ad95a5b5ce067c73a5dcc94ce2a25b0ed479'
[IO.File]::WriteAllBytes((Join-Path $PSScriptRoot 'KR_배지아이콘.ico'),$bytes)
$bytes=Read-Resource $asm 'InstallerLogo'
Check-Bytes $bytes '6e0d3e2bb2c45d93a4ce26b4a5c686f97fa8b6928f5846965b5b5b0ac05a561a'
[IO.File]::WriteAllBytes((Join-Path $PSScriptRoot 'Steam_세로캡슐.jpg'),$bytes)
$bytes=Read-Resource $asm 'PatchCore'
Check-Bytes $bytes '5eba182ad782b3665f3bdc135f95ad48c8098c4c6688eb74f16f5848955a9f02'
$core=[Reflection.Assembly]::Load($bytes)
$bytes=Read-Resource $core 'PatchPayload'
Check-Bytes $bytes '0943714d4a2c0d81e56c8dcb4c28d5b1b26b24718a28ecd0fe7be2a98feed8ef'
[IO.File]::WriteAllBytes((Join-Path $PSScriptRoot 'payload.zip'),$bytes)
Write-Output '빌드 입력 검증 완료'
