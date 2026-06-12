$ErrorActionPreference = 'Stop'

$projectDir = Split-Path -Parent $PSScriptRoot
$projectFile = Join-Path $projectDir 'MarkdownViewer.Wpf.csproj'
$publishDir = Join-Path $PSScriptRoot 'publish'
$packageDir = Join-Path $PSScriptRoot 'package'
$outputDir = Join-Path $PSScriptRoot 'output'
$installerPath = Join-Path $outputDir 'MarkdownViewerSetup.exe'
$sedPath = Join-Path $PSScriptRoot 'MarkdownViewerSetup.sed'
$appZip = Join-Path $packageDir 'app.zip'

Remove-Item -LiteralPath $publishDir, $packageDir -Recurse -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $publishDir, $packageDir, $outputDir | Out-Null

dotnet publish $projectFile -c Release -r win-x64 --self-contained false -o $publishDir /p:PublishSingleFile=true
if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish failed with exit code $LASTEXITCODE"
}

Compress-Archive -Path (Join-Path $publishDir '*') -DestinationPath $appZip -Force
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Install.cmd') -Destination $packageDir -Force
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Install-MarkdownViewer.ps1') -Destination $packageDir -Force
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Uninstall-MarkdownViewer.ps1') -Destination $packageDir -Force

$sed = @"
[Version]
Class=IEXPRESS
SEDVersion=3
[Options]
PackagePurpose=InstallApp
ShowInstallProgramWindow=0
HideExtractAnimation=1
UseLongFileName=1
InsideCompressed=0
CAB_FixedSize=0
CAB_ResvCodeSigning=0
RebootMode=N
InstallPrompt=
DisplayLicense=
FinishMessage=Markdown Viewer da duoc cai dat.
TargetName=$installerPath
FriendlyName=Markdown Viewer Setup
AppLaunched=Install.cmd
PostInstallCmd=<None>
AdminQuietInstCmd=
UserQuietInstCmd=
SourceFiles=SourceFiles
[SourceFiles]
SourceFiles0=$packageDir
[SourceFiles0]
"@

$sed | Set-Content -LiteralPath $sedPath -Encoding ASCII
Get-ChildItem -LiteralPath $packageDir -File | ForEach-Object {
    Add-Content -LiteralPath $sedPath -Value ($_.Name + '=') -Encoding ASCII
}

& "$env:SystemRoot\System32\iexpress.exe" /N $sedPath
if ($LASTEXITCODE -ne 0) {
    throw "IExpress failed with exit code $LASTEXITCODE"
}

if (-not (Test-Path -LiteralPath $installerPath)) {
    throw "Khong tao duoc installer: $installerPath"
}

Write-Host "Installer: $installerPath"
