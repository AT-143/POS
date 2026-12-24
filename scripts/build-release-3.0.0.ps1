<#
.SYNOPSIS
  One-shot release: Windows installers (Neon + Demo) and waiter APKs at Directory.Build.props version.

.EXAMPLE
  .\scripts\build-release-3.0.0.ps1
  .\scripts\build-release-3.0.0.ps1 -SkipWaiter
#>
param(
    [switch]$SkipSelfContained,
    [switch]$SkipWaiter,
    [switch]$SkipInstaller
)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
$scripts = Join-Path $root "scripts"

Write-Host "=== Chittibabu POS release build ===" -ForegroundColor Cyan

if (-not $SkipInstaller) {
    $installerArgs = @{ Profile = "All" }
    if ($SkipSelfContained) { $installerArgs.SkipSelfContained = $true }
    & (Join-Path $scripts "build-windows-installer.ps1") @installerArgs
}

if (-not $SkipWaiter) {
    & (Join-Path $scripts "build-waiter-apks.ps1") -Profile All
}

Write-Host ""
Write-Host "=== Release artifacts (publish\) ===" -ForegroundColor Green
Get-ChildItem (Join-Path $root "publish") -Include "*.exe", "*.apk" -Recurse -ErrorAction SilentlyContinue |
    Sort-Object FullName |
    ForEach-Object { $_.FullName }