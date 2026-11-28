# Row-level diff of every table between a company database and a database snapshot of it.
# Used to capture exactly what a desktop operation writes (see docs/migration/vouchers.md).
#
#   CREATE DATABASE SnapRef_Manishee00002 ON (NAME = Manishee_data, FILENAME = '...\SnapRef_Manishee00002.ss') AS SNAPSHOT OF Manishee00002
#   tools/migration/db-diff.ps1 -Database Manishee00002 -Snapshot SnapRef_Manishee00002 -Out diff.txt
#
# Changed rows are paired by primary key (or the first column) and shown as column: old -> new.
# Password columns are never compared or printed. Binary/image columns are compared by SHA-256.
param(
    [string]$Server = '.',
    [string]$Database = 'Manishee00002',
    [Parameter(Mandatory)][string]$Snapshot,
    [string]$Out,
    [string[]]$IgnoreTables = @()
)
$ErrorActionPreference = 'Stop'
$secret = @{ 'fl_user' = @('pass', 'confirm_password', 'email_password') }
# Tables without a primary key whose rows are identified by more than their first column.
$keys = @{ 'fl_stock' = @('fprodid', 'fDate', 'fwarehouse') }

if ($env:MANISHEE_TEST_DB -and -not $PSBoundParameters.ContainsKey('Server')) {
    $b = New-Object System.Data.SqlClient.SqlConnectionStringBuilder $env:MANISHEE_TEST_DB; $b['Initial Catalog'] = $Database; $cs = $b.ConnectionString
} else { $cs = "Server=$Server;Database=$Database;Integrated Security=True" }
$cn = New-Object System.Data.SqlClient.SqlConnection $cs; $cn.Open()
function Q($sql) { $c = $cn.CreateCommand(); $c.CommandText = $sql; $c.CommandTimeout = 300; $a = New-Object System.Data.SqlClient.SqlDataAdapter($c); $t = New-Object System.Data.DataTable; [void]$a.Fill($t); ,$t }

$tables = Q @"
select t.name, t.object_id from sys.tables t where t.is_ms_shipped = 0 and schema_name(t.schema_id) = 'dbo'
  and exists (select 1 from [$Snapshot].sys.tables s where s.name = t.name)
order by t.name
"@
$report = New-Object System.Collections.Generic.List[string]
$summary = New-Object System.Collections.Generic.List[string]
$newTables = Q "select t.name from sys.tables t where t.is_ms_shipped = 0 and not exists (select 1 from [$Snapshot].sys.tables s where s.name = t.name) order by t.name"
foreach ($t in $newTables.Rows) { $summary.Add("NEW TABLE  $($t.name)") }

foreach ($t in $tables.Rows) {
    $name = $t.name
    if ($IgnoreTables -contains $name) { continue }
    $cols = Q "select c.name, type_name(c.user_type_id) type, c.column_id from sys.columns c where c.object_id = $($t.object_id) order by c.column_id"
    $snapCols = (Q "select c.name from [$Snapshot].sys.columns c where c.object_id = object_id('[$Snapshot].dbo.[$name]')").name
    $skip = @($secret[$name])
    $exprs = @(); $names = @()
    foreach ($c in $cols.Rows) {
        if ($skip -contains $c.name -or $snapCols -notcontains $c.name) { continue }
        $q = "[$($c.name)]"
        $e = switch ($c.type) {
            { $_ -in 'image', 'varbinary', 'binary', 'timestamp', 'rowversion' } { "convert(varchar(66), hashbytes('SHA2_256', cast($q as varbinary(max))), 1)" }
            'text' { "cast($q as varchar(max))" }
            'ntext' { "cast($q as nvarchar(max))" }
            'xml' { "cast($q as nvarchar(max))" }
            'sql_variant' { "cast($q as nvarchar(4000))" }
            default { $q }
        }
        $exprs += "$e as $q"; $names += $c.name
    }
    if ($names.Count -eq 0) { continue }
    $pk = (Q "select c.name from sys.indexes i join sys.index_columns ic on ic.object_id = i.object_id and ic.index_id = i.index_id join sys.columns c on c.object_id = ic.object_id and c.column_id = ic.column_id where i.object_id = $($t.object_id) and i.is_primary_key = 1 order by ic.key_ordinal").name
    if ($keys.ContainsKey($name)) { $pk = $keys[$name] }
    if (-not $pk) { $pk = @($names[0]) }
    $pk = @($pk | Where-Object { $names -contains $_ })
    if (-not $pk) { $pk = @($names[0]) }

    $select = $exprs -join ', '
    $added = Q "select $select from dbo.[$name] except select $select from [$Snapshot].dbo.[$name]"
    $removed = Q "select $select from [$Snapshot].dbo.[$name] except select $select from dbo.[$name]"
    if ($added.Rows.Count -eq 0 -and $removed.Rows.Count -eq 0) { continue }

    function Key($row) { ($pk | ForEach-Object { "$($row[$_])" }) -join '|' }
    $old = @{}; foreach ($r in $removed.Rows) { $old[(Key $r)] = $r }
    $new = @{}; foreach ($r in $added.Rows) { $new[(Key $r)] = $r }
    $changed = @($new.Keys | Where-Object { $old.ContainsKey($_) })
    $ins = @($new.Keys | Where-Object { -not $old.ContainsKey($_) })
    $del = @($old.Keys | Where-Object { -not $new.ContainsKey($_) })
    $summary.Add(("{0,-38} +{1,-4} ~{2,-4} -{3}" -f $name, $ins.Count, $changed.Count, $del.Count))

    $report.Add(""); $report.Add("=== $name  (key: $($pk -join ', '))")
    function Nonempty($row) { ($names | Where-Object { $v = "$($row[$_])"; $v -ne '' -and $v -ne '0' } | ForEach-Object { "$_=$($row[$_])" }) -join '; ' }
    foreach ($k in ($ins | Sort-Object)) { $report.Add("  + [$k] " + (Nonempty $new[$k])) }
    foreach ($k in ($changed | Sort-Object)) {
        $diffs = $names | Where-Object { "$($old[$k][$_])" -ne "$($new[$k][$_])" } | ForEach-Object { "$_ : $($old[$k][$_]) -> $($new[$k][$_])" }
        $report.Add("  ~ [$k] " + ($diffs -join '; '))
    }
    foreach ($k in ($del | Sort-Object)) { $report.Add("  - [$k] " + (Nonempty $old[$k])) }
}
$cn.Close()

$text = @("Diff $Database vs snapshot $Snapshot  ($(Get-Date -Format 'yyyy-MM-dd HH:mm'))", "(+ inserted, ~ changed, - deleted rows)", "") + $summary + $report
if ($Out) { $text | Out-File $Out -Encoding utf8 }
if ($summary.Count -eq 0) { "No differences." } else { $summary }
