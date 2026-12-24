param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [switch]$SelfContained,
    [ValidateSet("Neon", "Demo", "Both")]
    [string]$BundleProfile = "Both"
)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
$staging = Join-Path $root "publish\desktop-bundle-staging"
$cloudOut = Join-Path $staging "servers\cloud"
$branchOut = Join-Path $staging "servers\branch"

function Stop-PosPublishProcesses {
    foreach ($name in @("RestaurantPOS.CloudApi", "RestaurantPOS.BranchApi", "RestaurantPOS.Desktop")) {
        Get-Process -Name $name -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
    }
    Start-Sleep -Milliseconds 400
}

function Clear-Directory([string]$Path) {
    if (-not (Test-Path $Path)) { return }
    Stop-PosPublishProcesses
    Remove-Item -Recurse -Force $Path -ErrorAction SilentlyContinue
    if (Test-Path $Path) {
        throw "Could not clear $Path — close Restaurant POS and API processes, then retry."
    }
}

function Get-ProductVersion {
    $version = "3.0.0"
    try {
        $props = [xml](Get-Content (Join-Path $root "Directory.Build.props"))
        $verNode = $props.Project.PropertyGroup.Version | Select-Object -First 1
        if ($verNode) { $version = $verNode.Trim() }
    }
    catch { }
    return $version
}

function Set-DesktopBundleAppsettings {
    param(
        [string]$BundleRoot,
        [ValidateSet("Neon", "Demo")]
        [string]$Profile
    )

    $appSettingsPath = Join-Path $BundleRoot "appsettings.json"
    if (-not (Test-Path $appSettingsPath)) {
        throw "Missing appsettings.json in $BundleRoot"
    }

    $json = Get-Content $appSettingsPath -Raw | ConvertFrom-Json
    if (-not $json.Desktop) {
        $json | Add-Member -NotePropertyName Desktop -NotePropertyValue ([pscustomobject]@{})
    }

    $desktop = $json.Desktop
    if ($null -eq $desktop) {
        $desktop = [pscustomobject]@{}
        $json.Desktop = $desktop
    }

    if ($Profile -eq "Demo") {
        $desktop | Add-Member -NotePropertyName EmbeddedCloudUsesSqlite -NotePropertyValue $true -Force
        $desktop | Add-Member -NotePropertyName DemoAutoSignIn -NotePropertyValue $true -Force
        $desktop | Add-Member -NotePropertyName DemoLoginEmail -NotePropertyValue "admin@demo.local" -Force
        $desktop | Add-Member -NotePropertyName DemoLoginPassword -NotePropertyValue "Password123!" -Force
        if (Test-Path (Join-Path $BundleRoot ".env.local")) {
            Remove-Item -Force (Join-Path $BundleRoot ".env.local")
        }
    }
    else {
        $desktop | Add-Member -NotePropertyName EmbeddedCloudUsesSqlite -NotePropertyValue $false -Force
        $desktop | Add-Member -NotePropertyName DemoAutoSignIn -NotePropertyValue $false -Force
        $desktop | Add-Member -NotePropertyName DemoLoginEmail -NotePropertyValue "" -Force
        $desktop | Add-Member -NotePropertyName DemoLoginPassword -NotePropertyValue "" -Force
    }

    $json | ConvertTo-Json -Depth 12 | Set-Content -Path $appSettingsPath -Encoding UTF8
}

function New-ProfileBundle {
    param(
        [ValidateSet("Neon", "Demo")]
        [string]$Profile,
        [string]$Version
    )

    $folder = if ($Profile -eq "Demo") { "desktop-bundle-demo" } else { "desktop-bundle-neon" }
    $dest = Join-Path $root "publish\$folder"
    Clear-Directory $dest
    New-Item -ItemType Directory -Force -Path $dest | Out-Null
    Copy-Item -Path (Join-Path $staging "*") -Destination $dest -Recurse -Force

    if ($Profile -eq "Neon") {
        $envLocal = Join-Path $root ".env.local"
        if (Test-Path $envLocal) {
            Copy-Item -Force $envLocal (Join-Path $dest ".env.local")
            Write-Host "[$Profile] Copied .env.local (Neon production credentials)."
        }
        else {
            Write-Warning "[$Profile] No POS\.env.local — Neon installer will need .env.local beside the exe before first run."
        }
    }

    Set-DesktopBundleAppsettings -BundleRoot $dest -Profile $Profile

    $label = if ($Profile -eq "Demo") {
        "Demo — local SQLite cloud + branch (admin@demo.local / Password123!)"
    }
    else {
        "Neon production — menu and bills sync to Neon Postgres (.env.local)"
    }

    Set-Content -Path (Join-Path $dest "BUNDLE-PROFILE.txt") -Value @(
        "Chittibabu POS $Version"
        "Profile: $Profile"
        $label
        "Built: $(Get-Date -Format o)"
    ) -Encoding UTF8

    Set-Content -Path (Join-Path $dest "VERSION.txt") -Value "Chittibabu POS $Version ($Profile)`r`nBuilt: $(Get-Date -Format o)" -Encoding UTF8
    Write-Host "[$Profile] Bundle ready: $dest"
}

Clear-Directory $staging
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
dotnet publish (Join-Path $root "src\RestaurantPOS.Desktop\RestaurantPOS.Desktop.csproj") @publishArgs -o $staging

foreach ($devSettings in @(
        (Join-Path $staging "appsettings.Development.json"),
        (Join-Path $cloudOut "appsettings.Development.json"),
        (Join-Path $branchOut "appsettings.Development.json"))) {
    if (Test-Path $devSettings) {
        Remove-Item -Force $devSettings
        Write-Host "Removed $(Split-Path $devSettings -Leaf) from publish output."
    }
}

$version = Get-ProductVersion
$profilesToEmit = switch ($BundleProfile) {
    "Neon" { @("Neon") }
    "Demo" { @("Demo") }
    default { @("Neon", "Demo") }
}

foreach ($profile in $profilesToEmit) {
    New-ProfileBundle -Profile $profile -Version $version
}

Write-Host ""
Write-Host "Publish complete (v$version). Staging (shared build output): $staging"
Write-Host "Run build-windows-installer.ps1 -Profile Neon|Demo|All to create Setup.exe files."