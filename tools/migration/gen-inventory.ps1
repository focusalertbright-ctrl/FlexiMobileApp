param([string]$Scratch, [string]$Root = "E:\Softwares\Tera Coding\Manishee")

$rows   = Import-Csv "$Scratch\sp-calls.csv"
$inline = Import-Csv "$Scratch\inline-sql.csv"
$sb = New-Object System.Text.StringBuilder
function W([string]$s = '') { [void]$sb.AppendLine($s) }

$named   = $rows | Where-Object { $_.SP -notlike '(dynamic)*' }
$dynamic = $rows | Where-Object { $_.SP -like '(dynamic)*' }
$distinct = $named | ForEach-Object { ($_.SP -split ' ')[0] } | Sort-Object -Unique

# SP names passed into the dynamic helpers (CheckDuplicate, AccountSearch, ...)
$dynNames = Select-String -Path "$Root\Manishee\*.cs" -Pattern '(\w+)\s*\([^;]*?"(\w+)"\s*\)' -AllMatches |
    Where-Object { $_.Line -notmatch '^\s*//' } |
    ForEach-Object { foreach ($m in $_.Matches) {
        $h = $m.Groups[1].Value
        if ($h -match '^(CheckDuplicate\w*|AccountSearch|GetRates|userlogincheck|CheckSNOTracking)$') {
            [pscustomobject]@{ Helper = $h; SP = $m.Groups[2].Value; Caller = "$($_.Filename):$($_.LineNumber)" } } } }

W "# Stored Procedure & SQL Inventory - Manishee WinForms"
W
W "Generated $(Get-Date -Format 'yyyy-MM-dd') by parsing ``Manishee/*.cs`` (``*.Designer.cs`` and commented-out lines excluded)."
W "Regenerate whenever the WinForms code changes; this file is the checklist for the migration."
W
W "## Summary"
W
W "| Metric | Count |"
W "|---|---|"
W "| Active ``CommandType.StoredProcedure`` call sites | $($rows.Count) |"
W "| ...with a literal SP name | $($named.Count) |"
W "| ...with a runtime-built SP name (``""[dbo].["" + Storeproc + ""]""``) | $($dynamic.Count) |"
W "| Distinct literal SP names | $($distinct.Count) |"
W "| Distinct SP names passed into dynamic helpers | $(($dynNames | Select-Object -Unique SP).Count) |"
W "| Files containing SP calls | $(($rows | Select-Object -Unique File).Count) |"
W "| Inline SQL statements (non-SP) | $(($inline | Measure-Object InlineSql -Sum).Sum) |"
W "| ...built by string concatenation (SQL-injection risk) | $(($inline | Measure-Object Concatenated -Sum).Sum) |"
W
W "> **Note on ``DbHelper.cs``:** it contains no stored procedure calls. It is a 52-line unused helper (``FastSearchApp`` namespace) with one inline query, a debug ``MessageBox``, and a hard-coded ``sa`` password. All real data access goes through ``Connection.cs`` + the ``I*.cs`` classes. See [connection-map.md](connection-map.md)."
W
W "## Defects found during audit"
W
W "| Location | Issue | Migration action |"
W "|---|---|---|"
W "| ``DbHelper.cs:20`` | Hard-coded ``sa`` credentials in source | Rotate password; never port. Connection strings live in user-secrets / env vars |"
W "| ``Iheader.cs:1813`` | ``CommandText = ""[dbo].[Getscreen,]""`` - stray comma, SP cannot resolve; ``Getscreenfooter`` always fails | Verify intended SP (likely ``Getscreenfooter``) against DB |"
W "| ``Iheader.cs:2755`` | ``""[dbo].[Insertcustomheader ]""`` - trailing space inside identifier | Use exact name ``Insertcustomheader`` |"
W "| ``IBankMaster.cs:67-71`` | ``@fmasterid`` added twice (Output **and** ReturnValue); id read from return value | Repository reads the SP return value only; confirm SP signature |"
W "| ``IBankMaster.cs:131-141`` | ``UpdateBankMaster`` output ``@status`` read but ignored, always returns ``true`` | Surface ``@status`` to service layer |"
W "| ``IBankMaster.cs:166`` | ``DELETE ... WHERE fmasterid="" + mid`` - concatenated SQL | Parameterised Dapper command |"
W "| ``IUser.cs:2240`` ``GetMasterList`` | View name, column and search text all concatenated into SQL | Per-module repository search with whitelisted columns + parameters |"
W "| ``IUser.cs:2185`` ``CheckDuplicate`` | Returns ``""Y""`` (duplicate) on any exception - DB errors masquerade as duplicates | Let exceptions propagate; log them |"
W "| All ``I*.cs`` | ``con.Close()`` in ``catch`` on a possibly-null connection; no ``using``; ``MessageBox`` inside data layer | Dapper + ``using``/``await using``; no UI in data layer |"
W
W "## Distinct stored procedures"
W
W "| # | Stored procedure | Call sites |"
W "|---|---|---|"
$n = 0
foreach ($sp in $distinct) {
    $n++
    $sites = ($named | Where-Object { ($_.SP -split ' ')[0] -eq $sp } | ForEach-Object { "``$($_.File):$($_.Line)``" }) -join ', '
    W "| $n | ``$sp`` | $sites |"
}
W
W "## SP names resolved through dynamic helpers"
W
W "These SPs are never named in a ``CommandText`` literal; callers pass the name into a shared helper. All ``CheckDuplicate*`` SPs share the contract ``@master`` / ``@fmid`` in, ``@Status char(1)`` out (``'Y'``/``'N'``)."
W
W "| Helper | SP name | Caller |"
W "|---|---|---|"
foreach ($d in $dynNames | Sort-Object Helper, SP) { W "| ``$($d.Helper)`` | ``$($d.SP)`` | ``$($d.Caller)`` |" }
W
W "## Call sites by file"
W
W "Parameter notation: plain name = input; ``[output:Type(len)]`` / ``[return]`` = non-input direction."
foreach ($g in $rows | Group-Object File | Sort-Object Name) {
    W
    W "### $($g.Name) ($($g.Count))"
    W
    W "| Line | Method | SP | Exec | Parameters |"
    W "|---|---|---|---|---|"
    foreach ($r in $g.Group | Sort-Object { [int]$_.Line }) {
        $spCell = if ($r.SP -like '(dynamic)*') { '*(dynamic)*' } else { "``$($r.SP -replace '\|','/')``" }
        W "| $($r.Line) | ``$($r.Method)`` | $spCell | $($r.Exec) | $($r.Params) |"
    }
}
W
W "## Inline (non-SP) SQL by file"
W
W "Statements matched by ``""select|insert|update|delete|exec|truncate|alter|create|drop ...``. Each concatenated statement must become a parameterised query (or SP) when its module is migrated."
W
W "| File | Inline SQL | Concatenated |"
W "|---|---|---|"
foreach ($i in $inline) { W "| ``$($i.File)`` | $($i.InlineSql) | $($i.Concatenated) |" }

$out = "$Root\docs\migration\sp-inventory.md"
New-Item -ItemType Directory -Force (Split-Path $out) | Out-Null
[System.IO.File]::WriteAllText($out, $sb.ToString(), (New-Object System.Text.UTF8Encoding $false))
"Wrote $out ($((Get-Content $out).Count) lines)"
