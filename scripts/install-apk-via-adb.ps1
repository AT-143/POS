# Installs an APK over USB without browser WebUSB (avoids AI Studio "Connection lost").
param(
    [string]$ApkPath = "",
    [switch]$KillAdbFirst
)

$adb = Join-Path $env:LOCALAPPDATA "Android\Sdk\platform-tools\adb.exe"
if (-not (Test-Path $adb)) {
    throw "adb not found at $adb — install Android SDK Platform-Tools."
}

if ($KillAdbFirst) {
    Get-Process adb -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
    & $adb kill-server | Out-Null
    Start-Sleep -Seconds 2
    & $adb start-server | Out-Null
}

$serial = (& $adb devices | Select-String "^\S+\s+device$" | ForEach-Object { ($_ -split "\s+")[0] } | Select-Object -First 1)
if ([string]::IsNullOrWhiteSpace($serial)) {
    throw "No device in 'device' state. Enable USB debugging, unlock phone, accept RSA prompt, replug USB."
}

if ([string]::IsNullOrWhiteSpace($ApkPath)) {
    $root = Split-Path $PSScriptRoot -Parent
    $ApkPath = Join-Path $root "src\RestaurantPOS.Android\bin\Debug\net10.0-android\com.restaurantpos.mobile-Signed.apk"
}

if (-not (Test-Path $ApkPath)) {
    throw "APK not found: $ApkPath — build with: dotnet build -f net10.0-android"
}

Write-Host "Installing $ApkPath ..."
& $adb install -r $ApkPath
if ($LASTEXITCODE -eq 0) {
    Write-Host "Installed OK. Open app on phone; set Branch URL to http://<PC_LAN_IP>:5030" -ForegroundColor Green
}