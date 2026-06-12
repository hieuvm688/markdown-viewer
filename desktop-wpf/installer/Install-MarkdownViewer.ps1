$ErrorActionPreference = 'Stop'

$appName = 'MarkdownViewer'
$displayName = 'Markdown Viewer'
$installDir = Join-Path $env:LOCALAPPDATA 'Programs\MarkdownViewer'
$sourceZip = Join-Path $PSScriptRoot 'app.zip'
$exePath = Join-Path $installDir 'MarkdownViewer.exe'
$uninstallPath = Join-Path $installDir 'Uninstall-MarkdownViewer.ps1'
$startMenuDir = Join-Path $env:APPDATA 'Microsoft\Windows\Start Menu\Programs'
$shortcutPath = Join-Path $startMenuDir 'Markdown Viewer.lnk'

New-Item -ItemType Directory -Force -Path $installDir | Out-Null
Expand-Archive -LiteralPath $sourceZip -DestinationPath $installDir -Force
Copy-Item -Path (Join-Path $PSScriptRoot 'Uninstall-MarkdownViewer.ps1') -Destination $uninstallPath -Force

$shell = New-Object -ComObject WScript.Shell
$shortcut = $shell.CreateShortcut($shortcutPath)
$shortcut.TargetPath = $exePath
$shortcut.WorkingDirectory = $installDir
$shortcut.IconLocation = "$exePath,0"
$shortcut.Save()

$progId = 'MarkdownViewer.md'
$classesRoot = 'HKCU:\Software\Classes'
$progKey = Join-Path $classesRoot $progId
$commandKey = Join-Path $progKey 'shell\open\command'
$iconKey = Join-Path $progKey 'DefaultIcon'

New-Item -Path $commandKey -Force | Out-Null
New-Item -Path $iconKey -Force | Out-Null
New-ItemProperty -Path $progKey -Name '(default)' -Value 'Markdown Document' -PropertyType String -Force | Out-Null
New-ItemProperty -Path $iconKey -Name '(default)' -Value "$exePath,0" -PropertyType String -Force | Out-Null
New-ItemProperty -Path $commandKey -Name '(default)' -Value "`"$exePath`" `"%1`"" -PropertyType String -Force | Out-Null

foreach ($extension in '.md', '.markdown') {
    $openWithKey = Join-Path $classesRoot "$extension\OpenWithProgids"
    New-Item -Path $openWithKey -Force | Out-Null
    New-ItemProperty -Path $openWithKey -Name $progId -Value ([byte[]]@()) -PropertyType Binary -Force | Out-Null
}

$appKey = Join-Path $classesRoot 'Applications\MarkdownViewer.exe'
$appCommandKey = Join-Path $appKey 'shell\open\command'
$appIconKey = Join-Path $appKey 'DefaultIcon'
$appTypesKey = Join-Path $appKey 'SupportedTypes'
New-Item -Path $appKey -Force | Out-Null
New-ItemProperty -Path $appKey -Name FriendlyAppName -Value $displayName -PropertyType String -Force | Out-Null
New-Item -Path $appIconKey -Force | Out-Null
New-ItemProperty -Path $appIconKey -Name '(default)' -Value "$exePath,0" -PropertyType String -Force | Out-Null
New-Item -Path $appTypesKey -Force | Out-Null
New-ItemProperty -Path $appTypesKey -Name '.md' -Value '' -PropertyType String -Force | Out-Null
New-ItemProperty -Path $appTypesKey -Name '.markdown' -Value '' -PropertyType String -Force | Out-Null
New-Item -Path $appCommandKey -Force | Out-Null
New-ItemProperty -Path $appCommandKey -Name '(default)' -Value "`"$exePath`" `"%1`"" -PropertyType String -Force | Out-Null

$uninstallKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\MarkdownViewer'
New-Item -Path $uninstallKey -Force | Out-Null
New-ItemProperty -Path $uninstallKey -Name DisplayName -Value $displayName -PropertyType String -Force | Out-Null
New-ItemProperty -Path $uninstallKey -Name DisplayIcon -Value "$exePath,0" -PropertyType String -Force | Out-Null
New-ItemProperty -Path $uninstallKey -Name Publisher -Value 'SH Portal' -PropertyType String -Force | Out-Null
New-ItemProperty -Path $uninstallKey -Name DisplayVersion -Value '1.0.0' -PropertyType String -Force | Out-Null
New-ItemProperty -Path $uninstallKey -Name UninstallString -Value "powershell.exe -NoProfile -ExecutionPolicy Bypass -File `"$uninstallPath`"" -PropertyType String -Force | Out-Null
New-ItemProperty -Path $uninstallKey -Name QuietUninstallString -Value "powershell.exe -NoProfile -ExecutionPolicy Bypass -File `"$uninstallPath`" -Quiet" -PropertyType String -Force | Out-Null

Start-Process "$env:SystemRoot\System32\ie4uinit.exe" -ArgumentList '-show' -WindowStyle Hidden -ErrorAction SilentlyContinue
Write-Host "$displayName da duoc cai dat."
