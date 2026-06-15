$ErrorActionPreference = 'Stop'

$projectDir = Split-Path -Parent $PSScriptRoot
$projectFile = Join-Path $projectDir 'MarkdownViewer.Wpf.csproj'
$publishDir = Join-Path $PSScriptRoot 'publish'
$packageDir = Join-Path $PSScriptRoot 'package'
$outputDir = Join-Path $PSScriptRoot 'output'
$installerPath = Join-Path $outputDir 'MarkdownViewerSetup.exe'
$sedPath = Join-Path $PSScriptRoot 'MarkdownViewerSetup.sed'
$appZip = Join-Path $packageDir 'app.zip'
$iexpressWorkDir = Join-Path $env:SystemDrive 'Temp\MarkdownViewerInstaller'
$iexpressPackageDir = Join-Path $iexpressWorkDir 'package'
$iexpressInstallerPath = Join-Path $iexpressWorkDir 'MarkdownViewerSetup.exe'
$iexpressSedPath = Join-Path $iexpressWorkDir 'MarkdownViewerSetup.sed'

Remove-Item -LiteralPath $publishDir, $packageDir -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath $iexpressWorkDir -Recurse -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $publishDir, $packageDir, $outputDir, $iexpressPackageDir | Out-Null
Remove-Item -LiteralPath $installerPath -Force -ErrorAction SilentlyContinue

dotnet publish $projectFile -c Release -r win-x64 --self-contained false -o $publishDir /p:PublishSingleFile=true
if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish failed with exit code $LASTEXITCODE"
}

Compress-Archive -Path (Join-Path $publishDir '*') -DestinationPath $appZip -Force
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Install.cmd') -Destination $packageDir -Force
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Install-MarkdownViewer.ps1') -Destination $packageDir -Force
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Uninstall-MarkdownViewer.ps1') -Destination $packageDir -Force
Get-ChildItem -LiteralPath $packageDir -File | Copy-Item -Destination $iexpressPackageDir -Force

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
TargetName=$iexpressInstallerPath
FriendlyName=Markdown Viewer Setup
AppLaunched=Install.cmd
PostInstallCmd=<None>
AdminQuietInstCmd=
UserQuietInstCmd=
SourceFiles=SourceFiles
[SourceFiles]
SourceFiles0=$iexpressPackageDir
[SourceFiles0]
"@

$sed | Set-Content -LiteralPath $iexpressSedPath -Encoding ASCII
Get-ChildItem -LiteralPath $iexpressPackageDir -File | ForEach-Object {
    Add-Content -LiteralPath $iexpressSedPath -Value ($_.Name + '=') -Encoding ASCII
}
Copy-Item -LiteralPath $iexpressSedPath -Destination $sedPath -Force

$iexpress = Join-Path $env:SystemRoot 'System32\iexpress.exe'
$iexpressProcess = Start-Process -FilePath $iexpress -ArgumentList @('/N', $iexpressSedPath) -Wait -PassThru -WindowStyle Hidden
if ($iexpressProcess.ExitCode -ne 0 -and -not (Test-Path -LiteralPath $iexpressInstallerPath)) {
    throw "IExpress failed with exit code $($iexpressProcess.ExitCode)"
}

if (Test-Path -LiteralPath $iexpressInstallerPath) {
    Copy-Item -LiteralPath $iexpressInstallerPath -Destination $installerPath -Force
}

if (-not (Test-Path -LiteralPath $installerPath)) {
    throw "Khong tao duoc installer: $installerPath"
}

$installer = Get-Item -LiteralPath $installerPath
$zip = Get-Item -LiteralPath $appZip
if ($installer.LastWriteTimeUtc -lt $zip.LastWriteTimeUtc) {
    throw "Installer dang cu hon app.zip. Hay dong cac cua so dang mo file installer roi build lai: $installerPath"
}

Write-Host "Installer: $installerPath"
