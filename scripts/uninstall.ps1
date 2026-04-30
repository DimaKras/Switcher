param(
    [string]$InstallDirectory = ""
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($InstallDirectory)) {
    $InstallDirectory = Join-Path $env:LOCALAPPDATA "Programs\Switcher"
}

$shortcutDirectory = Join-Path $env:APPDATA "Microsoft\Windows\Start Menu\Programs\Switcher"
$runKeyPath = "HKCU:\Software\Microsoft\Windows\CurrentVersion\Run"

Remove-ItemProperty -Path $runKeyPath -Name "Switcher" -ErrorAction SilentlyContinue
Remove-Item -Path $shortcutDirectory -Recurse -Force -ErrorAction SilentlyContinue

if (Test-Path $InstallDirectory) {
    Remove-Item -Path $InstallDirectory -Recurse -Force
}

Write-Host "Switcher uninstalled."
