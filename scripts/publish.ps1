param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [string]$OutputDirectory = "",
    [switch]$SelfContained,
    [switch]$NoClean,
    [switch]$NoZip
)

$ErrorActionPreference = "Stop"

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
$projectPath = Join-Path $repoRoot "src\Switcher.App\Switcher.App.csproj"

if ([string]::IsNullOrWhiteSpace($OutputDirectory)) {
    $OutputDirectory = Join-Path $repoRoot "dist\Switcher"
}

$OutputDirectory = [System.IO.Path]::GetFullPath($OutputDirectory)
$zipPath = Join-Path (Split-Path $OutputDirectory -Parent) "Switcher.zip"

if (-not $NoClean) {
    Remove-Item -LiteralPath $OutputDirectory -Recurse -Force -ErrorAction SilentlyContinue
    Remove-Item -LiteralPath $zipPath -Force -ErrorAction SilentlyContinue
}

$publishArgs = @(
    "publish",
    $projectPath,
    "-c", $Configuration,
    "-r", $Runtime,
    "--self-contained:$($SelfContained.IsPresent.ToString().ToLowerInvariant())",
    "-o", $OutputDirectory,
    "/p:PublishSingleFile=true",
    "/p:IncludeNativeLibrariesForSelfExtract=true"
)

dotnet @publishArgs
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

if (-not $NoZip) {
    Compress-Archive -Path (Join-Path $OutputDirectory "*") -DestinationPath $zipPath -Force
    Write-Host "Switcher package: $zipPath"
}

Write-Host "Switcher published to: $OutputDirectory"
