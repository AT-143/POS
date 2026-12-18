<#
.SYNOPSIS
  Publishes the desktop bundle (self-contained) and builds a single Setup.exe with Inno Setup.

.EXAMPLE
  .\scripts\build-windows-installer.ps1
  .\scripts\build-windows-installer.ps1 -SkipSelfContained   # smaller; client must install .NET 10 Desktop Runtime
#>
param(
    [switch]$SkipSelfContained
)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
$publishScript = Join-Path $PSScriptRoot "publish-desktop-bundle.ps1"

if ($SkipSelfContained) {
    & $publishScript -Configuration Release -Runtime win-x64
}
else {
    & $publishScript -Configuration Release -Runtime win-x64 -SelfContained
}

$iscc = @(
    "$env:ProgramFiles\Inno Setup 7\ISCC.exe",
    "${env:ProgramFiles(x86)}\Inno Setup 7\ISCC.exe",
    "$env:ProgramFiles\Inno Setup 6\ISCC.exe",
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "${env:LocalAppData}\Programs\Inno Setup 6\ISCC.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1

if (-not $iscc) {
    Write-Host ""
    Write-Host "Inno Setup not found. Install Inno Setup 6 or 7, then run:" -ForegroundColor Yellow
    Write-Host '  & "$env:ProgramFiles\Inno Setup 7\ISCC.exe" "installer\RestaurantPOS.iss"' -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Bundle folder is ready to zip or feed to any installer:" -ForegroundColor Green
    Write-Host "  $root\publish\desktop-bundle"
    exit 0
}

& $iscc (Join-Path $root "installer\RestaurantPOS.iss")
Write-Host ""
Write-Host "Installer output:" -ForegroundColor Green
Get-ChildItem (Join-Path $root "publish\ChittibabuPOS-Setup-*-win-x64.exe"), (Join-Path $root "publish\RestaurantPOS-Setup-*-win-x64.exe") -ErrorAction SilentlyContinue |
    ForEach-Object { $_.FullName }