param(
    [string]$SigningStorePass = "",
    [string]$SigningKeyPass = ""
)

$ErrorActionPreference = "Stop"
$project = Join-Path $PSScriptRoot "..\src\RestaurantPOS.Android\RestaurantPOS.Android.csproj"

if (-not (Test-Path (Join-Path (Split-Path $project) "restaurantpos.keystore"))) {
    Write-Warning "restaurantpos.keystore not found next to the Android project. APK will be unsigned (debug keystore only)."
}

dotnet publish $project `
    -f net10.0-android `
    -c Release `
    -p:AndroidPackageFormat=apk `
    -p:AndroidSigningStorePass=$SigningStorePass `
    -p:AndroidSigningKeyPass=$SigningKeyPass

Write-Host "APK published under src/RestaurantPOS.Android/bin/Release/net10.0-android/publish/"