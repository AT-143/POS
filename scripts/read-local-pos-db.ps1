param([string]$DbPath = "$env:LOCALAPPDATA\RestaurantPOS\pos-local.db")
$desktopBin = Join-Path $PSScriptRoot "..\src\RestaurantPOS.Desktop\bin\Release\net10.0-windows"
$dll = Join-Path $desktopBin "Microsoft.Data.Sqlite.dll"
$batteries = Join-Path $desktopBin "SQLitePCLRaw.batteries_v2.dll"
$provider = Join-Path $desktopBin "e_sqlite3.dll"
if (-not (Test-Path $dll)) { throw "Build Desktop Release first: $dll missing" }
[void][Reflection.Assembly]::LoadFrom((Join-Path $desktopBin "SQLitePCLRaw.core.dll"))
[void][Reflection.Assembly]::LoadFrom($batteries)
[void][Reflection.Assembly]::LoadFrom($dll)
$connType = [Microsoft.Data.Sqlite.SqliteConnection]
$conn = $connType::new("Data Source=$DbPath")
$conn.Open()
function Q($sql) {
    $cmd = $conn.CreateCommand()
    $cmd.CommandText = $sql
    $r = $cmd.ExecuteReader()
    $rows = @()
    while ($r.Read()) {
        $o = [ordered]@{}
        for ($i = 0; $i -lt $r.FieldCount; $i++) { $o[$r.GetName($i)] = $r.GetValue($i) }
        $rows += [pscustomobject]$o
    }
    $r.Close()
    $rows
}
"--- CachedProducts ---"
Q "SELECT Name, CategoryName, Id FROM CachedProducts ORDER BY Name" | Format-Table -AutoSize
"--- Pending (unsynced) ---"
Q "SELECT OperationType, substr(PayloadJson,1,100) AS Payload FROM PendingTransactions WHERE SyncedAtUtc IS NULL" | Format-Table -AutoSize
$conn.Close()