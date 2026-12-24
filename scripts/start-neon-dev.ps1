# Dev against Neon (repo .env.local) — NOT Docker local Postgres.
param([switch]$SkipDesktop)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent

function Set-NeonDevEnvironment {
    Remove-Item Env:RESTAURANTPOS_LOCAL_DATABASE_ONLY -ErrorAction SilentlyContinue
    Remove-Item Env:DATABASE_URL -ErrorAction SilentlyContinue
    Remove-Item Env:DATABASE_URL_UNPOOLED -ErrorAction SilentlyContinue
    $env:DOTNET_ENVIRONMENT = "Development"
    $env:RESTAURANTPOS_ALLOW_NEON_IN_DEV = "1"
    $env:Desktop__AutoStartEmbeddedServers = "false"
    $env:Desktop__DemoAutoSignIn = "true"
}

if (-not (Test-Path (Join-Path $root ".env.local"))) {
    Write-Error "Missing $root\.env.local — run neon init / copy .env.local.example first."
}

& "$PSScriptRoot\clear-local-pos-data.ps1"

Set-NeonDevEnvironment
Write-Host "Using Neon from .env.local (RESTAURANTPOS_ALLOW_NEON_IN_DEV=1)." -ForegroundColor Cyan

$dataDir = Join-Path $root "data"
New-Item -ItemType Directory -Force -Path $dataDir | Out-Null
$branchDb = Join-Path $dataDir "branch-dev-neon.db"

$cloudCmd = @"
Set-Location '$root'
Remove-Item Env:RESTAURANTPOS_LOCAL_DATABASE_ONLY -ErrorAction SilentlyContinue
`$env:RESTAURANTPOS_ALLOW_NEON_IN_DEV = '1'
`$env:DOTNET_ENVIRONMENT = 'Development'
dotnet run --project 'src\RestaurantPOS.CloudApi\RestaurantPOS.CloudApi.csproj' --launch-profile http
"@

$branchCmd = @"
Set-Location '$root'
`$env:RESTAURANTPOS_LOCAL_DATABASE_ONLY = '1'
`$env:Testing__SqliteDatabasePath = '$branchDb'
dotnet run --project 'src\RestaurantPOS.BranchApi\RestaurantPOS.BranchApi.csproj' --launch-profile http
"@

Start-Process powershell -ArgumentList @("-NoExit", "-Command", $cloudCmd)
Start-Sleep -Seconds 8
Start-Process powershell -ArgumentList @("-NoExit", "-Command", $branchCmd)
Start-Sleep -Seconds 5

$cloudOk = $false
foreach ($i in 1..20) {
    try {
        $r = Invoke-WebRequest -Uri "http://localhost:5031/health" -UseBasicParsing -TimeoutSec 5
        if ($r.StatusCode -eq 200) { $cloudOk = $true; break }
    } catch { Start-Sleep -Seconds 2 }
}

if (-not $cloudOk) {
    Write-Warning "Cloud API health check failed — see the Cloud API console."
} else {
    Write-Host "Cloud API healthy (Neon) at http://localhost:5031" -ForegroundColor Green
}

if (-not $SkipDesktop) {
    Set-NeonDevEnvironment
    dotnet run --project "$root\src\RestaurantPOS.Desktop\RestaurantPOS.Desktop.csproj" -c Release
}

Write-Host @"

Neon dev stack:
  Cloud API:  http://localhost:5031  (Neon via .env.local)
  Branch API: http://localhost:5030  (SQLite: $branchDb)
  Sign-in:    RESTAURANTPOS_SEED_ADMIN_* from .env.local (auto)
"@