param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [switch]$SelfContained
)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
$out = Join-Path $root "publish\desktop-bundle"
$cloudOut = Join-Path $out "servers\cloud"
$branchOut = Join-Path $out "servers\branch"

if (Test-Path $out) {
    foreach ($name in @("RestaurantPOS.CloudApi", "RestaurantPOS.BranchApi", "RestaurantPOS.Desktop")) {
        Get-Process -Name $name -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
    }
    Start-Sleep -Milliseconds 400
    Remove-Item -Recurse -Force $out -ErrorAction SilentlyContinue
    if (Test-Path $out) {
        throw "Could not clear $out — close Restaurant POS and end any RestaurantPOS.CloudApi / BranchApi processes in Task Manager, then retry."
    }
}
New-Item -ItemType Directory -Force -Path $cloudOut | Out-Null
New-Item -ItemType Directory -Force -Path $branchOut | Out-Null

$publishArgs = @("-c", $Configuration, "-r", $Runtime)
if ($SelfContained) {
    $publishArgs += "-p:SelfContained=true"
    $publishArgs += "-p:PublishSingleFile=true"
}

Write-Host "Publishing Cloud API..."
dotnet publish (Join-Path $root "src\RestaurantPOS.CloudApi\RestaurantPOS.CloudApi.csproj") @publishArgs -o $cloudOut

Write-Host "Publishing Branch API..."
dotnet publish (Join-Path $root "src\RestaurantPOS.BranchApi\RestaurantPOS.BranchApi.csproj") @publishArgs -o $branchOut

Write-Host "Publishing Desktop POS..."
dotnet publish (Join-Path $root "src\RestaurantPOS.Desktop\RestaurantPOS.Desktop.csproj") @publishArgs -o $out

foreach ($devSettings in @(
        (Join-Path $out "appsettings.Development.json"),
        (Join-Path $cloudOut "appsettings.Development.json"),
        (Join-Path $branchOut "appsettings.Development.json"))) {
    if (Test-Path $devSettings) {
        Remove-Item -Force $devSettings
        Write-Host "Removed $(Split-Path $devSettings -Leaf) from $(Split-Path (Split-Path $devSettings -Parent) -Leaf) (avoids demo login overriding .env.local)."
    }
}

$envLocal = Join-Path $root ".env.local"
if (Test-Path $envLocal) {
    Copy-Item -Force $envLocal (Join-Path $out ".env.local")
    Write-Host "Copied .env.local into bundle (Neon + auto-sync credentials)."
}

Write-Host ""
Write-Host "Bundle ready: $out"
Write-Host "Run RestaurantPOS.Desktop.exe — local APIs start hidden (no hosting required)."
Write-Host "APIs use SQLite under %LocalAppData%\RestaurantPOS\servers\"