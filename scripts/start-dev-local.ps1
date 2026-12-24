# Local development only — Docker Postgres on localhost. Does NOT load POS\.env.local (Neon / live data).
param(
    [switch]$SkipDocker,
    [switch]$SkipDesktop,
    [switch]$SeparateApiWindows
)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent

$localCloudDb = "Host=localhost;Port=5432;Database=restaurantpos_cloud;Username=restaurantpos;Password=dev_password_change_me"

$dataDir = Join-Path $root "data"
New-Item -ItemType Directory -Force -Path $dataDir | Out-Null
$branchDb = Join-Path $dataDir "branch-dev-local.db"

function Set-LocalDevEnvironment {
    $env:DOTNET_ENVIRONMENT = "Development"
    $env:RESTAURANTPOS_LOCAL_DATABASE_ONLY = "1"
    $env:ConnectionStrings__CloudDatabase = $localCloudDb
    $env:Testing__SqliteDatabasePath = $branchDb
    $env:RestaurantPOS__CloudSeed__AdminEmail = "admin@demo.local"
    $env:RestaurantPOS__CloudSeed__AdminPassword = "Password123!"
    $env:RestaurantPOS__CloudSeed__AdminDisplayName = "Demo Admin"
    $env:Desktop__AutoStartEmbeddedServers = $(if ($SeparateApiWindows) { "false" } else { "true" })
    $env:Desktop__DemoAutoSignIn = "true"
    $env:Desktop__DemoLoginEmail = "admin@demo.local"
    $env:Desktop__DemoLoginPassword = "Password123!"
    Remove-Item Env:DATABASE_URL -ErrorAction SilentlyContinue
    Remove-Item Env:DATABASE_URL_UNPOOLED -ErrorAction SilentlyContinue
}

Set-LocalDevEnvironment

Write-Host "RESTAURANTPOS_LOCAL_DATABASE_ONLY=1 — using Docker Postgres at localhost:5432 (not Neon/.env.local)." -ForegroundColor Cyan
if ($SeparateApiWindows) {
    Write-Host "Separate API console windows enabled (embedded auto-start disabled)." -ForegroundColor Yellow
} else {
    Write-Host "Desktop will auto-start Cloud + Branch APIs (LAN: 0.0.0.0:5030 / 5031; desktop still uses localhost)." -ForegroundColor Cyan
}

if (-not $SkipDocker) {
    docker compose -f "$root\docker-compose.yml" up -d postgres-cloud
    Write-Host "Waiting for Postgres..."
    Start-Sleep -Seconds 4
}

if ($SeparateApiWindows) {
    $cloudCmd = @"
Set-Location '$root'
`$env:RESTAURANTPOS_LOCAL_DATABASE_ONLY = '1'
`$env:ConnectionStrings__CloudDatabase = '$localCloudDb'
Remove-Item Env:DATABASE_URL -ErrorAction SilentlyContinue
Remove-Item Env:DATABASE_URL_UNPOOLED -ErrorAction SilentlyContinue
dotnet run --project 'src\RestaurantPOS.CloudApi\RestaurantPOS.CloudApi.csproj' --launch-profile http
"@

    $branchCmd = @"
Set-Location '$root'
`$env:RESTAURANTPOS_LOCAL_DATABASE_ONLY = '1'
`$env:Testing__SqliteDatabasePath = '$branchDb'
dotnet run --project 'src\RestaurantPOS.BranchApi\RestaurantPOS.BranchApi.csproj' --launch-profile http
"@

    Start-Process powershell -ArgumentList @("-NoExit", "-Command", $cloudCmd)
    Start-Sleep -Seconds 5
    Start-Process powershell -ArgumentList @("-NoExit", "-Command", $branchCmd)
    Start-Sleep -Seconds 4

    $cloudOk = $false
    foreach ($i in 1..15) {
        try {
            $r = Invoke-WebRequest -Uri "http://localhost:5031/health" -UseBasicParsing -TimeoutSec 3
            if ($r.StatusCode -eq 200) { $cloudOk = $true; break }
        } catch { Start-Sleep -Seconds 2 }
    }

    if (-not $cloudOk) {
        Write-Warning "Cloud API health check failed — see the Cloud API console window for errors."
    } else {
        Write-Host "Cloud API healthy at http://localhost:5031" -ForegroundColor Green
    }
}

if (-not $SkipDesktop) {
    Set-LocalDevEnvironment
    & "$PSScriptRoot\Stop-RestaurantPosProcesses.ps1"
    dotnet run --project "$root\src\RestaurantPOS.Desktop\RestaurantPOS.Desktop.csproj"
}

Write-Host @"

Local dev stack:
  Cloud API:  http://localhost:5031  (local Postgres: restaurantpos_cloud)
  Branch API: http://localhost:5030  (SQLite: $branchDb)
  Login:      admin@demo.local / Password123! (empty DB only)
  Cloned DB:  RESTAURANTPOS_SEED_ADMIN_* from POS\.env.local (auto sign-in)

Live Neon is NOT used while RESTAURANTPOS_LOCAL_DATABASE_ONLY=1.
If Branch/Cloud show offline, run this script (or set Desktop:AutoStartEmbeddedServers true).
"@