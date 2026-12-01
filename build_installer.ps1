param([string]$OutputDirectory)
$ErrorActionPreference='Stop'
if(!$OutputDirectory){$OutputDirectory=Join-Path $PSScriptRoot '빌드_v1.0.0'}
$OutputDirectory=[IO.Path]::GetFullPath($OutputDirectory)
New-Item -ItemType Directory -Force -Path $OutputDirectory | Out-Null
$compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if(!(Test-Path -LiteralPath $compiler)){throw '.NET Framework 4.x compiler is required'}
$core=Join-Path $OutputDirectory 'PatchCore.exe'
$argsCore=@('/nologo','/target:exe','/platform:x64','/optimize+',"/out:$core",'/r:System.dll','/r:System.Core.dll','/r:System.Web.Extensions.dll','/r:System.IO.Compression.dll','/r:System.IO.Compression.FileSystem.dll',"/resource:$(Join-Path $PSScriptRoot 'manifest.json'),PatchManifest","/resource:$(Join-Path $PSScriptRoot 'payload.zip'),PatchPayload",(Join-Path $PSScriptRoot 'PatchCore.cs'))
$argsCore += (Join-Path $PSScriptRoot 'AssemblyInfo.cs')
& $compiler @argsCore
if($LASTEXITCODE -ne 0){throw 'Patch engine build failed'}
$configPath=Join-Path $PSScriptRoot 'game.json'
$config=Get-Content -LiteralPath $configPath -Raw -Encoding UTF8 | ConvertFrom-Json
$config.coreHash=(Get-FileHash -LiteralPath $core -Algorithm SHA256).Hash.ToLowerInvariant()
[IO.File]::WriteAllText($configPath,($config|ConvertTo-Json),[Text.UTF8Encoding]::new($false))
$output=Join-Path $OutputDirectory 'Re메타모르포제 캔디나 한국어 패치 v1.0.0.exe'
$icon=Join-Path $PSScriptRoot 'KR_배지아이콘.ico'
$capsule=Join-Path $PSScriptRoot 'Steam_세로캡슐.jpg'
$argsUi=@('/nologo','/target:winexe','/platform:x64','/optimize+','/main:ModernInstaller',"/out:$output",'/r:System.dll','/r:System.Core.dll','/r:System.Drawing.dll','/r:System.Windows.Forms.dll','/r:System.Web.Extensions.dll',"/win32icon:$icon","/resource:$icon,InstallerIcon","/resource:$capsule,InstallerLogo","/resource:$core,PatchCore","/resource:$configPath,GameConfig","/resource:$(Join-Path $PSScriptRoot 'patched-files.tsv'),PatchedFiles",(Join-Path $PSScriptRoot 'ModernInstaller.cs'))
$argsUi += (Join-Path $PSScriptRoot 'AssemblyInfo.cs')
& $compiler @argsUi
if($LASTEXITCODE -ne 0){throw 'Installer UI build failed'}
[ordered]@{exe=[IO.Path]::GetFileName($output);sha256=(Get-FileHash -LiteralPath $output).Hash.ToLowerInvariant();coreSha256=$config.coreHash;version='1.0.0'}|ConvertTo-Json|Set-Content -LiteralPath (Join-Path $OutputDirectory '빌드결과.json') -Encoding UTF8
Write-Output $output
