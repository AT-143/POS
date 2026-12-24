# Stops adb daemon and clears device transports (helps when Chrome WebUSB + adb fight).
$ErrorActionPreference = "Stop"
$adb = Join-Path $env:LOCALAPPDATA "Android\Sdk\platform-tools\adb.exe"
if (-not (Test-Path $adb)) {
    Write-Error "adb not found at $adb"
}

Write-Host "Devices before:" -ForegroundColor Cyan
& $adb devices -l

Get-Process adb -ErrorAction SilentlyContinue | ForEach-Object {
    Write-Host "Stopping adb.exe PID $($_.Id)"
    Stop-Process -Id $_.Id -Force
}

& $adb kill-server 2>$null
Start-Sleep -Seconds 2

$on5037 = Get-NetTCPConnection -LocalPort 5037 -State Listen -ErrorAction SilentlyContinue
if ($on5037) {
    foreach ($c in $on5037) {
        if ($c.OwningProcess -gt 0) {
            Write-Host "Killing listener on port 5037 PID $($c.OwningProcess)"
            Stop-Process -Id $c.OwningProcess -Force -ErrorAction SilentlyContinue
        }
    }
    Start-Sleep -Seconds 1
}

Write-Host "adb stopped. Close Google AI Studio USB tab before replugging phone." -ForegroundColor Yellow
Write-Host "Restart:  & '$adb' start-server" -ForegroundColor Gray
Write-Host "Then:     & '$adb' devices" -ForegroundColor Gray