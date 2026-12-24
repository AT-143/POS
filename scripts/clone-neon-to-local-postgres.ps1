# Copies the Neon cloud database into local Docker Postgres (restaurantpos_cloud).
# Does NOT modify Neon. After this, use start-dev-local.ps1 / RESTAURANTPOS_LOCAL_DATABASE_ONLY=1.
param(
    [string]$EnvFile = "",
    [switch]$SkipDockerStart,
    [switch]$Force
)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent

if ([string]::IsNullOrWhiteSpace($EnvFile)) {
    $EnvFile = Join-Path $root ".env.local"
}

if (-not (Test-Path $EnvFile)) {
    throw "Missing $EnvFile — add DATABASE_URL_UNPOOLED from Neon (neon env pull)."
}

function Get-EnvFileValue([string]$path, [string]$key) {
    foreach ($rawLine in Get-Content -LiteralPath $path) {
        $line = $rawLine.Trim()
        if ($line.Length -eq 0 -or $line.StartsWith("#")) { continue }
        $eq = $line.IndexOf("=")
        if ($eq -le 0) { continue }
        $k = $line.Substring(0, $eq).Trim()
        if ($k -ne $key) { continue }
        $v = $line.Substring($eq + 1).Trim()
        if ($v.Length -ge 2 -and $v.StartsWith('"') -and $v.EndsWith('"')) {
            $v = $v.Substring(1, $v.Length - 2)
        }
        return $v
    }
    return $null
}

$neonUrl = Get-EnvFileValue $EnvFile "DATABASE_URL_UNPOOLED"
if ([string]::IsNullOrWhiteSpace($neonUrl)) {
    $neonUrl = Get-EnvFileValue $EnvFile "DATABASE_URL"
}
if ([string]::IsNullOrWhiteSpace($neonUrl)) {
    throw "DATABASE_URL_UNPOOLED or DATABASE_URL not set in $EnvFile"
}

$localUser = "restaurantpos"
$localPass = "dev_password_change_me"
$localDb = "restaurantpos_cloud"
$composeFile = Join-Path $root "docker-compose.yml"
$dataDir = Join-Path $root "data\neon-clone"
New-Item -ItemType Directory -Force -Path $dataDir | Out-Null
$dumpFile = Join-Path $dataDir "neon-cloud-$(Get-Date -Format 'yyyyMMdd-HHmmss').sql"

if (-not $SkipDockerStart) {
    Write-Host "Starting local Postgres (docker compose)..." -ForegroundColor Cyan
    docker compose -f $composeFile up -d postgres-cloud | Out-Null
    Write-Host "Waiting for Postgres..."
    Start-Sleep -Seconds 5
}

$serviceName = "postgres-cloud"
$containerId = (docker compose -f $composeFile ps -q $serviceName 2>$null)
if ([string]::IsNullOrWhiteSpace($containerId)) {
    throw "postgres-cloud container is not running. Run: docker compose -f docker-compose.yml up -d"
}

Write-Host "Dumping Neon database (this may take a few minutes)..." -ForegroundColor Cyan
$volumeMount = "${dataDir}:/dump"
# Neon runs PostgreSQL 18+; pg_dump must be >= server version.
docker run --rm -v $volumeMount -e "NEON_DATABASE_URL=$neonUrl" postgres:18-alpine `
    sh -c 'pg_dump "$NEON_DATABASE_URL" --no-owner --no-acl --clean --if-exists -f /dump/neon.sql'
if ($LASTEXITCODE -ne 0) {
    throw "pg_dump failed (exit $LASTEXITCODE). Check Neon URL and network."
}

$rawDump = Join-Path $dataDir "neon.sql"
if (Test-Path $rawDump) {
    Move-Item -LiteralPath $rawDump -Destination $dumpFile -Force
}

if (-not (Test-Path $dumpFile) -or (Get-Item $dumpFile).Length -lt 100) {
    throw "Dump failed or empty — check Neon URL, network, and pg_dump errors in console."
}

Write-Host "Dump saved: $dumpFile ($([math]::Round((Get-Item $dumpFile).Length / 1MB, 2)) MB)" -ForegroundColor Green

if ($Force) {
    Write-Host "Recreating local database $localDb ..." -ForegroundColor Cyan
    $terminate = "SELECT pg_terminate_backend(pid) FROM pg_stat_activity WHERE datname = '$localDb' AND pid <> pg_backend_pid();"
    docker compose -f $composeFile exec -T $serviceName psql -U $localUser -d postgres -v ON_ERROR_STOP=1 -c $terminate | Out-Null
    docker compose -f $composeFile exec -T $serviceName psql -U $localUser -d postgres -v ON_ERROR_STOP=1 -c "DROP DATABASE IF EXISTS $localDb;" | Out-Null
    docker compose -f $composeFile exec -T $serviceName psql -U $localUser -d postgres -v ON_ERROR_STOP=1 -c "CREATE DATABASE $localDb OWNER $localUser;" | Out-Null
}

Write-Host "Restoring into local Postgres ($localDb)..." -ForegroundColor Cyan
Get-Content -LiteralPath $dumpFile -Raw | docker compose -f $composeFile exec -T $serviceName psql -U $localUser -d $localDb -v ON_ERROR_STOP=0 -q

Write-Host @"

Done. Local cloud DB is a copy of Neon at $dumpFile

Run dev (never hits Neon while this flag is set):
  .\scripts\start-dev-local.ps1

Or set before starting APIs/desktop:
  `$env:RESTAURANTPOS_LOCAL_DATABASE_ONLY = '1'
  `$env:ConnectionStrings__CloudDatabase = 'Host=localhost;Port=5432;Database=restaurantpos_cloud;Username=restaurantpos;Password=dev_password_change_me'

Sign in with the same admin user/password as in Neon (clone includes production users).
"@ -ForegroundColor Green