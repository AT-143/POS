<#
.SYNOPSIS
  Publishes desktop bundles and builds Inno Setup installers (Neon production and/or Demo).

.EXAMPLE
  .\scripts\build-windows-installer.ps1
  .\scripts\build-windows-installer.ps1 -Profile Demo
  .\scripts\build-windows-installer.ps1 -SkipSelfContained
#>
param(
    [ValidateSet("Neon", "Demo", "All")]
    [string]$Profile = "All",
    [switch]$SkipSelfContained,
    [switch]$SkipPublish
)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
$publishScript = Join-Path $PSScriptRoot "publish-desktop-bundle.ps1"

$bundleParam = switch ($Profile) {
    "All" { "Both" }
    default { $Profile }
}

if (-not $SkipPublish) {
    if ($SkipSelfContained) {
        & $publishScript -Configuration Release -Runtime win-x64 -BundleProfile $bundleParam
    }
    else {
        & $publishScript -Configuration Release -Runtime win-x64 -SelfContained -BundleProfile $bundleParam
    }
}

$iscc = @(
    "$env:ProgramFiles\Inno Setup 7\ISCC.exe",
    "${env:ProgramFiles(x86)}\Inno Setup 7\ISCC.exe",
    "$env:ProgramFiles\Inno Setup 6\ISCC.exe",
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "${env:LocalAppData}\Programs\Inno Setup 6\ISCC.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1

$iss = Join-Path $root "installer\RestaurantPOS.iss"
$profiles = switch ($Profile) {
    "All" { @("Neon", "Demo") }
    default { @($Profile) }
}

if (-not $iscc) {
    Write-Host ""
    Write-Host "Inno Setup not found. Install Inno Setup 6 or 7, then run:" -ForegroundColor Yellow
    foreach ($p in $profiles) {
        Write-Host "  & `"$env:ProgramFiles\Inno Setup 6\ISCC.exe`" /DAppProfile=$p `"$iss`"" -ForegroundColor Cyan
    }
    Write-Host ""
    Write-Host "Bundle folders:" -ForegroundColor Green
    foreach ($p in $profiles) {
        $folder = if ($p -eq "Demo") { "desktop-bundle-demo" } else { "desktop-bundle-neon" }
        Write-Host "  $root\publish\$folder"
    }
    exit 0
}

foreach ($p in $profiles) {
    Write-Host "Compiling Inno Setup ($p)..."
    & $iscc "/DAppProfile=$p" $iss
}

Write-Host ""
Write-Host "Installer output:" -ForegroundColor Green
Get-ChildItem (Join-Path $root "publish\ChittibabuPOS-Setup-*-win-x64.exe") -ErrorAction SilentlyContinue |
    Sort-Object LastWriteTime -Descending |
    ForEach-Object { $_.FullName }