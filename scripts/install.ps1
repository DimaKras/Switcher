param(
    [string]$SourceDirectory = "",
    [string]$InstallDirectory = "",
    [switch]$EnableAutostart,
    [switch]$StartAfterInstall,
    [switch]$UseExistingBuild
)

$ErrorActionPreference = "Stop"

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
$usingDefaultSourceDirectory = [string]::IsNullOrWhiteSpace($SourceDirectory)

if ($usingDefaultSourceDirectory) {
    $SourceDirectory = Join-Path $repoRoot "dist\Switcher"
}

if ([string]::IsNullOrWhiteSpace($InstallDirectory)) {
    $InstallDirectory = Join-Path $env:LOCALAPPDATA "Programs\Switcher"
}

if ($usingDefaultSourceDirectory -and -not $UseExistingBuild) {
    & (Join-Path $PSScriptRoot "publish.ps1") -OutputDirectory $SourceDirectory
}
elseif (-not (Test-Path (Join-Path $SourceDirectory "Switcher.App.exe"))) {
    & (Join-Path $PSScriptRoot "publish.ps1") -OutputDirectory $SourceDirectory
}

Remove-Item -LiteralPath $InstallDirectory -Recurse -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $InstallDirectory | Out-Null
Copy-Item -Path (Join-Path $SourceDirectory "*") -Destination $InstallDirectory -Recurse -Force

$exePath = Join-Path $InstallDirectory "Switcher.App.exe"
$startMenuDirectory = Join-Path $env:APPDATA "Microsoft\Windows\Start Menu\Programs\Switcher"
$shortcutPath = Join-Path $startMenuDirectory "Switcher.lnk"

New-Item -ItemType Directory -Force $startMenuDirectory | Out-Null

$shell = New-Object -ComObject WScript.Shell
$shortcut = $shell.CreateShortcut($shortcutPath)
$shortcut.TargetPath = $exePath
$shortcut.WorkingDirectory = $InstallDirectory
$shortcut.IconLocation = $exePath
$shortcut.Save()

if ($EnableAutostart) {
    $runKeyPath = "HKCU:\Software\Microsoft\Windows\CurrentVersion\Run"
    New-Item -Path $runKeyPath -Force | Out-Null
    Set-ItemProperty -Path $runKeyPath -Name "Switcher" -Value "`"$exePath`""
}

if ($StartAfterInstall) {
    Start-Process -FilePath $exePath -WorkingDirectory $InstallDirectory
}

Write-Host "Switcher installed to: $InstallDirectory"
Write-Host "Start Menu shortcut: $shortcutPath"
