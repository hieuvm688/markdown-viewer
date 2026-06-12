@echo off
setlocal
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Install-MarkdownViewer.ps1"
exit /b %ERRORLEVEL%
