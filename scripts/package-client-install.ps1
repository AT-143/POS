# Builds a self-contained POS folder + ZIP for installing on a client PC (same Neon .env as this machine).
param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [string]$ZipName = "Chittibabu-POS-client.zip"
)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
$bundleScript = Join-Path $PSScriptRoot "publish-desktop-bundle.ps1"

function Stop-RestaurantPosBundleProcesses {
    foreach ($name in @("RestaurantPOS.Desktop", "RestaurantPOS.CloudApi", "RestaurantPOS.BranchApi")) {
        Get-Process -Name $name -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
    }
    Start-Sleep -Milliseconds 500
}

& $bundleScript -Configuration $Configuration -Runtime $Runtime -SelfContained

$out = Join-Path $root "publish\desktop-bundle"

foreach ($sub in @(
        (Join-Path $out "appsettings.Development.json"),
        (Join-Path $out "servers\cloud\appsettings.Development.json"),
        (Join-Path $out "servers\branch\appsettings.Development.json"))) {
    if (Test-Path $sub) {
        Remove-Item -Force $sub
        Write-Host "Removed $sub"
    }
}

$envPath = Join-Path $out ".env.local"
if (-not (Test-Path $envPath)) {
    Write-Warning "No .env.local in bundle. Copy POS\.env.local before giving this to the client, or run this script from a machine that has it."
}

$setupText = @"
Chittibabu POS — client install
==============================

1) Copy this ENTIRE folder to the client PC (e.g. C:\ChittibabuPOS\).
   Do not move only RestaurantPOS.Desktop.exe — keep servers\cloud and servers\branch.

2) Keep these files next to RestaurantPOS.Desktop.exe:
   - .env.local     (Neon database + RESTAURANTPOS_SEED_ADMIN_* — same as your dev machine)
   - appsettings.json (restaurant name, printer, GST — edit per site if needed)

3) First run: double-click RestaurantPOS.Desktop.exe
   - Embedded Cloud + Branch APIs start in the background (no console).
   - Menu and bills sync to the SAME Neon project as your .env.local.

4) After install once:
   - Operations → Menu list → Sync to Neon (or wait for background sync).
   - Categories should match your Neon menu.

5) Logs if something fails:
   %LocalAppData%\RestaurantPOS\logs\
   RestaurantPOS.CloudApi.log
   RestaurantPOS.BranchApi.log

6) Local data on THIS PC only (not in the zip):
   %LocalAppData%\RestaurantPOS\pos-local.db
   Bills finalize to Neon when .env.local credentials are valid.

7) Thermal printer: Settings → set printer name and paper width (58 or 80 mm).

8) Updates: replace the folder from a new zip; keep or copy the same .env.local.

Security: .env.local contains database and admin passwords — treat like a secret; do not email unencrypted.
"@

Set-Content -Path (Join-Path $out "SETUP-ON-CLIENT.txt") -Value $setupText -Encoding UTF8

$zipPath = Join-Path $root "publish\$ZipName"
if (Test-Path $zipPath) {
    Remove-Item -Force $zipPath
}

Write-Host "Stopping POS / API processes so files are not locked..."
Stop-RestaurantPosBundleProcesses

$staging = Join-Path $root "publish\.client-zip-staging"
if (Test-Path $staging) {
    Remove-Item -Recurse -Force $staging
}
New-Item -ItemType Directory -Force -Path $staging | Out-Null
Copy-Item -Path (Join-Path $out "*") -Destination $staging -Recurse -Force

try {
    Compress-Archive -Path (Join-Path $staging "*") -DestinationPath $zipPath -Force
}
catch {
    Write-Error @"
ZIP failed (files may still be in use). Close Restaurant POS completely, end Task Manager processes:
  RestaurantPOS.Desktop, RestaurantPOS.CloudApi, RestaurantPOS.BranchApi
Then run: .\scripts\package-client-install.ps1
Or copy the folder manually: $out
"@
}
finally {
    Remove-Item -Recurse -Force $staging -ErrorAction SilentlyContinue
}

if (-not (Test-Path $zipPath)) {
    throw "ZIP was not created. Use folder install: $out"
}

Write-Host ""
Write-Host "Client package: $out"
Write-Host "Client ZIP:     $zipPath"
Write-Host "Give the client the ZIP (or the folder). They extract and run RestaurantPOS.Desktop.exe."