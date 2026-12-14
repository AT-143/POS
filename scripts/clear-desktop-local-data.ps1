<#
.SYNOPSIS
  Removes all RestaurantPOS local counter data (SQLite, prefs, embedded server DBs, logs).

  Close RestaurantPOS.Desktop and embedded branch/cloud processes before running.
#>
param(
    [switch]$IncludeRepoDemoDb
)

$ErrorActionPreference = "Stop"

$localApp = Join-Path $env:LOCALAPPDATA "RestaurantPOS"
if (Test-Path $localApp) {
    Remove-Item -LiteralPath $localApp -Recurse -Force
    Write-Host "Removed: $localApp"
}
else {
    Write-Host "No local app data at: $localApp"
}

if ($IncludeRepoDemoDb) {
    $root = Split-Path $PSScriptRoot -Parent
    $dataDir = Join-Path $root "data"
    if (Test-Path $dataDir) {
        Remove-Item -LiteralPath $dataDir -Recurse -Force
        Write-Host "Removed: $dataDir"
    }
}

Write-Host "Done. Next launch will create a fresh pos-local.db; sign in and let cloud sync pull production menu."