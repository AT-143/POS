<#
.SYNOPSIS
  Builds Chittibabu Waiter APKs for Neon production and Demo counter pairing (v3.0.0).
#>
param(
    [ValidateSet("Neon", "Demo", "All")]
    [string]$Profile = "All"
)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
$waiterRoot = Join-Path $root "chittibabu-waiter"
$publishRoot = Join-Path $root "publish\android-waiter"
New-Item -ItemType Directory -Force -Path $publishRoot | Out-Null

$version = "3.0.0"
try {
    $props = [xml](Get-Content (Join-Path $root "Directory.Build.props"))
    $verNode = $props.Project.PropertyGroup.Version | Select-Object -First 1
    if ($verNode) { $version = $verNode.Trim() }
}
catch { }

$flavors = switch ($Profile) {
    "All" { @("neon", "demo") }
    default { @($Profile.ToLowerInvariant()) }
}

Push-Location $waiterRoot
try {
    foreach ($flavor in $flavors) {
        $task = "assemble$($flavor.Substring(0,1).ToUpperInvariant() + $flavor.Substring(1))Debug"
        Write-Host "Gradle: $task ..."
        & .\gradlew.bat $task --no-daemon
        if ($LASTEXITCODE -ne 0) { throw "Gradle failed for $flavor" }

        $apkDir = Join-Path $waiterRoot "app\build\outputs\apk\$flavor\debug"
        $apk = Get-ChildItem (Join-Path $apkDir "app-$flavor-debug.apk") -ErrorAction SilentlyContinue |
            Select-Object -First 1
        if (-not $apk) {
            $apk = Get-ChildItem (Join-Path $apkDir "*.apk") | Select-Object -First 1
        }
        if (-not $apk) {
            throw "APK not found under $apkDir"
        }

        $suffix = if ($flavor -eq "demo") { "Demo-LocalDB" } else { "Neon-Production" }
        $destName = "ChittibabuWaiter-$version-$suffix.apk"
        $dest = Join-Path $publishRoot $destName
        Copy-Item -Force $apk.FullName $dest
        Write-Host "APK: $dest"
    }
}
finally {
    Pop-Location
}

Write-Host ""
Write-Host "Waiter APKs (v$version):" -ForegroundColor Green
Get-ChildItem $publishRoot -Filter "*.apk" | ForEach-Object { $_.FullName }