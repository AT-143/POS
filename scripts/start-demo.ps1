param(
    [switch]$SkipDocker
)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent

# Prefer scripts\start-dev-local.ps1 for daily work — same behavior, clearer name.
# After clone-neon-to-local-postgres.ps1, this stack uses the copy — not live Neon.
$env:DOTNET_ENVIRONMENT = "Development"
$env:RESTAURANTPOS_LOCAL_DATABASE_ONLY = "1"
$localCloudDb = "Host=localhost;Port=5432;Database=restaurantpos_cloud;Username=restaurantpos;Password=dev_password_change_me"
$env:ConnectionStrings__CloudDatabase = $localCloudDb
$env:Desktop__AutoStartEmbeddedServers = "false"
Remove-Item Env:DATABASE_URL -ErrorAction SilentlyContinue
Remove-Item Env:DATABASE_URL_UNPOOLED -ErrorAction SilentlyContinue

if (-not $SkipDocker) {
    docker compose -f "$root\docker-compose.yml" up -d
}

$dataDir = Join-Path $root "data"
New-Item -ItemType Directory -Force -Path $dataDir | Out-Null
$branchDb = Join-Path $dataDir "branch-demo.db"

$cloudCmd = @"
Set-Location '$root'
`$env:RESTAURANTPOS_LOCAL_DATABASE_ONLY = '1'
`$env:ConnectionStrings__CloudDatabase = '$localCloudDb'
Remove-Item Env:DATABASE_URL -ErrorAction SilentlyContinue
Remove-Item Env:DATABASE_URL_UNPOOLED -ErrorAction SilentlyContinue
dotnet run --project 'src\RestaurantPOS.CloudApi\RestaurantPOS.CloudApi.csproj' --launch-profile http
"@
Start-Process powershell -ArgumentList @("-NoExit", "-Command", $cloudCmd)

Start-Sleep -Seconds 3

Start-Process powershell -ArgumentList @(
    "-NoExit",
    "-Command",
    "`$env:RESTAURANTPOS_LOCAL_DATABASE_ONLY = '1'; `$env:Testing__SqliteDatabasePath = '$branchDb'; cd '$root'; dotnet run --project 'src\RestaurantPOS.BranchApi\RestaurantPOS.BranchApi.csproj' --launch-profile http"
)

Start-Sleep -Seconds 5

dotnet build "$root\src\RestaurantPOS.Desktop\RestaurantPOS.Desktop.csproj" -c Release | Out-Null
$desktopDir = Join-Path $root "src\RestaurantPOS.Desktop\bin\Release\net10.0-windows"
Start-Process -WorkingDirectory $desktopDir -FilePath (Join-Path $desktopDir "RestaurantPOS.Desktop.exe")

Write-Host "Demo started: Cloud (5031), Branch (5030), Desktop POS."