param(
    [switch]$SkipDocker
)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent

if (-not $SkipDocker) {
    docker compose -f "$root\docker-compose.yml" up -d
}

$dataDir = Join-Path $root "data"
New-Item -ItemType Directory -Force -Path $dataDir | Out-Null
$branchDb = Join-Path $dataDir "branch-demo.db"

Start-Process powershell -ArgumentList @(
    "-NoExit",
    "-Command",
    "cd '$root'; dotnet run --project 'src\RestaurantPOS.CloudApi\RestaurantPOS.CloudApi.csproj' --launch-profile http"
)

Start-Sleep -Seconds 3

Start-Process powershell -ArgumentList @(
    "-NoExit",
    "-Command",
    "`$env:Testing__SqliteDatabasePath = '$branchDb'; cd '$root'; dotnet run --project 'src\RestaurantPOS.BranchApi\RestaurantPOS.BranchApi.csproj' --launch-profile http"
)

Start-Sleep -Seconds 5

dotnet build "$root\src\RestaurantPOS.Desktop\RestaurantPOS.Desktop.csproj" -c Release | Out-Null
$desktopDir = Join-Path $root "src\RestaurantPOS.Desktop\bin\Release\net10.0-windows"
Start-Process -WorkingDirectory $desktopDir -FilePath (Join-Path $desktopDir "RestaurantPOS.Desktop.exe")

Write-Host "Demo started: Cloud (5031), Branch (5030), Desktop POS."