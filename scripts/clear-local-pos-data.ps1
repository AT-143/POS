# Wipes local SQLite caches on this PC (menu cache, bills, expenses, held orders). Neon/cloud DB is untouched.
$ErrorActionPreference = "Stop"
$localRoot = Join-Path $env:LOCALAPPDATA "RestaurantPOS"
$files = @(
    (Join-Path $localRoot "pos-local.db"),
    (Join-Path $localRoot "pos-local.db-wal"),
    (Join-Path $localRoot "pos-local.db-shm")
)
foreach ($path in $files) {
    if (Test-Path $path) {
        Remove-Item -Force $path
        Write-Host "Removed $path" -ForegroundColor Yellow
    }
}
Write-Host "Local POS cache cleared. Next launch with Neon will pull menu/bills from cloud." -ForegroundColor Green