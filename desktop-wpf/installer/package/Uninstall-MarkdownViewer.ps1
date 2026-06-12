param([switch]$Quiet)

$ErrorActionPreference = 'Stop'

$installDir = Join-Path $env:LOCALAPPDATA 'Programs\MarkdownViewer'
$shortcutPath = Join-Path $env:APPDATA 'Microsoft\Windows\Start Menu\Programs\Markdown Viewer.lnk'
$classesRoot = 'HKCU:\Software\Classes'

Remove-Item -LiteralPath $shortcutPath -Force -ErrorAction SilentlyContinue
Remove-Item -Path (Join-Path $classesRoot 'MarkdownViewer.md') -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item -Path (Join-Path $classesRoot 'Applications\MarkdownViewer.exe') -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item -Path 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\MarkdownViewer' -Recurse -Force -ErrorAction SilentlyContinue

foreach ($extension in '.md', '.markdown') {
    $openWithKey = Join-Path $classesRoot "$extension\OpenWithProgids"
    Remove-ItemProperty -Path $openWithKey -Name 'MarkdownViewer.md' -Force -ErrorAction SilentlyContinue
}

if (Test-Path -LiteralPath $installDir) {
    Remove-Item -LiteralPath $installDir -Recurse -Force
}

if (-not $Quiet) {
    Write-Host 'Markdown Viewer da duoc go cai dat.'
}
