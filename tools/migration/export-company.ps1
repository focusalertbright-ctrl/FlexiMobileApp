# Writes the rows of a company database as PostgreSQL for the shared Supabase database: one company, every row with
# its company_id. See docs/migration/supabase.md.
#
#   Template (the seed of every new company; nobody signs into it):
#     tools/migration/export-company.ps1 -Database Manishee00002 -Template -Out supabase/migrations/20261021000200_template_company.sql
#   A customer's existing desktop database, as their company, given to the owner's e-mail:
#     tools/migration/export-company.ps1 -Database Manishee00001 -OwnerEmail owner@example.com -Out manishee00001.sql
#   ... in parts small enough for the Management API (supabase db query --linked -f), each its own transaction:
#     tools/migration/export-company.ps1 -Database Manishee00001 -OwnerEmail owner@example.com -Out manishee00001.sql -ChunkBytes 700000
#   writes manishee00001.001.sql, .002.sql, ...: run them in order. Tables are written referenced-first (users, accounts,
#   products before the vouchers that point at them), so every part is complete on its own; if one fails, delete the
#   company (its rows go with it) and run them again.
#
# Column rules are gen-supabase-schema.ps1's: names lower-cased; password / token columns left out; image / varbinary
# columns become '' (no Storage file yet); custom-field columns (text in PostgreSQL) get dates as yyyy-MM-dd.
#
# -Template keeps only what a new company starts from: every setting table; the standard account groups and ledgers
# (ids 0-30, the desktop's seed, plus the purchase / sales ledgers); the top group of each other tree master ("All
# Products", "All Warehouse", ...); user 1; the company row with its name and identifiers blanked; the print layouts with
# their embedded pictures (logos) replaced by a transparent pixel. Never the company's customers, suppliers, products,
# its own product / cost center groups, vouchers, bank accounts or GST / mail / WhatsApp credentials.
param(
    [string]$Server = '.',
    [Parameter(Mandatory)][string]$Database,
    [switch]$Template,
    [string]$OwnerEmail,
    [string]$CompanyName,
    [string]$CompanyId,
    [Parameter(Mandatory)][string]$Out,
    [int]$ChunkBytes = 0,
    [int]$MaxStatementBytes = 300000
)
$ErrorActionPreference = 'Stop'
if (-not $Template -and -not $OwnerEmail) { throw 'Give -OwnerEmail (the customer who signs in to this company), or -Template.' }
if ($Template -and $ChunkBytes -gt 0) { throw 'The template is one migration: no -ChunkBytes.' }
if ($OwnerEmail -and $OwnerEmail -notmatch '^[^@\s]+@[^@\s]+\.[^@\s]+$') { throw "Not an e-mail: $OwnerEmail" }

if ($env:MANISHEE_TEST_DB -and -not $PSBoundParameters.ContainsKey('Server')) {
    $b = New-Object System.Data.SqlClient.SqlConnectionStringBuilder $env:MANISHEE_TEST_DB; $b['Initial Catalog'] = $Database; $cs = $b.ConnectionString
} else { $cs = "Server=$Server;Database=$Database;Integrated Security=True" }
$cn = New-Object System.Data.SqlClient.SqlConnection $cs; $cn.Open()
function Q($sql) { $c = $cn.CreateCommand(); $c.CommandText = $sql; $c.CommandTimeout = 600; $a = New-Object System.Data.SqlClient.SqlDataAdapter($c); $t = New-Object System.Data.DataTable; [void]$a.Fill($t); ,$t }

# ---------------------------------------------------------------- rules (as gen-supabase-schema.ps1)

$skipTables = @('fl_patchstatus')
$secret = @{
    'fl_user' = @('pass', 'confirm_password', 'email_password')
    'fl_companydetails' = @('fpassword', 'fcnfrmpass')
    'fl_emailsettings' = @('fpassword')
    'fl_emailprintsettings' = @('fpassword')
    'fl_whatsapp' = @('ftoken')
    'fl_gstconfiguration' = @('fcol12', 'fcol14')
}
function Is-CustomField($table, $column) {
    ($table -match '^fl_customheader\d+$' -and $column -match '^fcustom\d+$') -or
    ($table -match '^fl_extrabody\d+$' -and $column -match '^fextra\d+$') -or
    ($table -match '^fl_\w+mastercustom$' -and $column -match '^fcustom\d+$')
}
$transactionTables = '^(fl_header|fl_data|fl_screendata|fl_screenfooter|fl_headerpost|fl_billadjust|fl_stock|fl_snotracking|fl_attachheader|fl_customheader\d+|fl_extrabody\d+|fl_einvoice|fl_ewaybill|fl_eexport|fl_\w+delete)$'

# Template: what each table keeps (a SQL Server WHERE), or $null to leave the table out.
$seedAccounts = 'fmasterid <= 30 OR (fisgrp = 0 AND fAccounType IN (16, 17) AND fmasterid IN (SELECT MIN(fmasterid) FROM fl_customermaster WHERE fisgrp = 0 AND fAccounType = 16 UNION SELECT MIN(fmasterid) FROM fl_customermaster WHERE fisgrp = 0 AND fAccounType = 17 AND fmasterid > 30))'
$groupsOnly = 'fmasterid = 0 OR (fIsGrp = 1 AND fgrpid = -1)'
$templateRules = @{
    'fl_customermaster' = $seedAccounts
    'fl_customerheader' = "fheaderid IN (SELECT fheaderid FROM fl_customermaster WHERE $seedAccounts)"
    'fl_customermastercustom' = "fcustomid IN (SELECT fcustomid FROM fl_customermaster WHERE $seedAccounts)"
    'fl_customermasterattach' = "fattid IN (SELECT fattid FROM fl_customermaster WHERE $seedAccounts)"
    'fl_productmaster' = $groupsOnly
    'fl_productheader' = "fheaderid IN (SELECT fheaderid FROM fl_productmaster WHERE $groupsOnly)"
    'fl_productmastercustom' = "fcustomid IN (SELECT fcustomid FROM fl_productmaster WHERE $groupsOnly)"
    'fl_productmasterattach' = "fattid IN (SELECT fattid FROM fl_productmaster WHERE $groupsOnly)"
    'fl_unitconversion' = "fproductid IN (SELECT fmasterid FROM fl_productmaster WHERE $groupsOnly)"
    'fl_shiptomaster' = $groupsOnly
    'fl_shiptoheader' = "fheaderid IN (SELECT fheaderid FROM fl_shiptomaster WHERE $groupsOnly)"
    'fl_shiptomastercustom' = "fcustomid IN (SELECT fcustomid FROM fl_shiptomaster WHERE $groupsOnly)"
    'fl_shiptomasterattach' = "fattid IN (SELECT fattid FROM fl_shiptomaster WHERE $groupsOnly)"
    'fl_costcentermaster' = $groupsOnly
    'fl_costcenterheader' = "fheaderid IN (SELECT fheaderid FROM fl_costcentermaster WHERE $groupsOnly)"
    'fl_costcentermastercustom' = "fcustomid IN (SELECT fcustomid FROM fl_costcentermaster WHERE $groupsOnly)"
    'fl_costcentermasterattach' = "fattid IN (SELECT fattid FROM fl_costcentermaster WHERE $groupsOnly)"
    'fl_warehouse' = $groupsOnly
    'fl_warehouseheader' = "fheaderid IN (SELECT fheaderid FROM fl_warehouse WHERE $groupsOnly)"
    'fl_warehousemastercustom' = "fcustomid IN (SELECT fcustomid FROM fl_warehouse WHERE $groupsOnly)"
    'fl_warehousemasterattach' = "fattid IN (SELECT fattid FROM fl_warehouse WHERE $groupsOnly)"
    'fl_user' = 'fmasterid IN (0, 1)'
    'fl_userdashboard' = 'fuserid IN (0, 1)'
    # The business's own records and credentials: not in the template.
    'fl_ratemaster' = $null; 'fl_salespricebook' = $null; 'fl_pricebookrate' = $null; 'fl_customerpropertyy' = $null
    'fl_bankmaster' = $null; 'fl_gstconfiguration' = $null; 'fl_whatsapp' = $null; 'fl_emailprintsettings' = $null
    'fl_emailsettings' = $null; 'fl_emailhistory' = $null; 'fl_remainder' = $null; 'fl_sales' = $null; 'fl_logindetails' = $null
    'fl_barcodefile' = $null
}
# The company row of the template: the name and identifiers blanked (create_company sets the new name).
$templateCompany = @{ fname = 'Template'; fcode = ''; fcompanyaddress = ''; fpin = ''; fgstin = ''; fpan = ''; femail = ''; fextn = '';
                      fphone = ''; fcountrycode = ''; fmobile = ''; fwebsite = ''; fturnover = 0 }

# A transparent 1x1 PNG: a layout keeps its image items, without another business's logo.
$blankPng = 'iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg=='
function Neutral([string]$text) { [regex]::Replace($text, '(?s)(<ImageData>).*?(</ImageData>)', "`${1}$blankPng`${2}") }

# ---------------------------------------------------------------- values

$inv = [Globalization.CultureInfo]::InvariantCulture
function Lit($v, [string]$sqlType, [bool]$custom) {
    if ($v -is [DBNull] -or $null -eq $v) { return 'null' }
    if ($sqlType -in 'image', 'varbinary') { return "''" }
    if ($v -is [datetime]) {
        if ($custom) { return "'" + $v.ToString('yyyy-MM-dd', $inv) + "'" }
        return "'" + $v.ToString($(if ($sqlType -eq 'date') { 'yyyy-MM-dd' } else { 'yyyy-MM-dd HH:mm:ss.fff' }), $inv) + "'"
    }
    if ($v -is [bool]) { return $(if ($v) { 'true' } else { 'false' }) }
    if ($v -is [double] -or $v -is [single]) {
        if ([double]::IsNaN($v) -or [double]::IsInfinity($v)) { return '0' }
        $t = ([double]$v).ToString('R', $inv); if ($custom) { return "'$t'" }; return $t
    }
    if ($v -is [decimal] -or $v -is [int] -or $v -is [long] -or $v -is [int16] -or $v -is [byte]) {
        $t = ([decimal]$v).ToString($inv); if ($custom) { return "'$t'" }; return $t
    }
    return "'" + ([string]$v).Replace("'", "''").Replace([string][char]0, '') + "'"
}

# ---------------------------------------------------------------- write

if (-not $CompanyId) { $CompanyId = [guid]::NewGuid().ToString() }
$name = if ($CompanyName) { $CompanyName } elseif ($Template) { 'Template' } else { (Q "SELECT TOP 1 fname FROM fl_companydetails ORDER BY fmasterid").Rows[0].fname }
$outPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Out)
$header = @("-- GENERATED by tools/migration/export-company.ps1 from $Database ($((Get-Date).ToString('yyyy-MM-dd'))). Do not edit; regenerate.",
    $(if ($Template) { "-- The template company: the seed every new company is copied from (create_company). Nobody signs into it." }
      else { "-- One customer's company; $OwnerEmail becomes its owner on signing in with that (confirmed) e-mail." }))
$utf8 = New-Object System.Text.UTF8Encoding $false
$script:part = 0; $script:w = $null; $script:size = 0; $files = New-Object System.Collections.Generic.List[string]
function Open-Part {
    $script:part++
    $path = if ($ChunkBytes -gt 0) { [IO.Path]::ChangeExtension($outPath, ('{0:000}.sql' -f $script:part)) } else { $outPath }
    $files.Add($path)
    $script:w = New-Object System.IO.StreamWriter($path, $false, $utf8)
    foreach ($h in $header) { $script:w.WriteLine($h) }
    # A migration runs in its own transaction; a customer's load (or each part of it) is one too.
    if (-not $Template) { $script:w.WriteLine('begin;') }
    $script:w.WriteLine('set constraints all deferred;')
    $script:size = 0
}
function Close-Part { if (-not $Template) { $script:w.WriteLine('commit;') }; $script:w.Close() }
function Emit([string]$statement) {
    $bytes = $utf8.GetByteCount($statement)
    if ($ChunkBytes -gt 0 -and $script:size -gt 0 -and $script:size + $bytes -gt $ChunkBytes) { Close-Part; Open-Part }
    $script:w.WriteLine($statement); $script:size += $bytes
}
Open-Part
$legacy = if ($Template) { 'null' } else { "'$Database'" }
Emit "insert into public.companies (id, name, legacy_code, is_template) values ('$CompanyId', $(Lit $name 'nvarchar' $false), $legacy, $(if ($Template) { 'true' } else { 'false' }));"
if ($Template) {
    # One template: the previous one stops being it.
    Emit "update public.companies set is_template = false where is_template and id <> '$CompanyId';"
}

# Referenced tables first (the foreign keys' parents before their children), by name otherwise.
$all = (Q "SELECT t.name, t.object_id FROM sys.tables t WHERE t.is_ms_shipped = 0 ORDER BY t.name").Rows
$parents = @{}
foreach ($f in (Q "SELECT DISTINCT object_name(parent_object_id) AS child, object_name(referenced_object_id) AS parent FROM sys.foreign_keys").Rows) {
    if ($f.child -ne $f.parent) { if (-not $parents[$f.child]) { $parents[$f.child] = @() }; $parents[$f.child] += $f.parent }
}
$done = @{}; $tables = New-Object System.Collections.Generic.List[object]
while ($tables.Count -lt $all.Count) {
    $next = $all | Where-Object { -not $done[$_.name] -and -not (@($parents[$_.name]) | Where-Object { $_ -and -not $done[$_] }) } | Select-Object -First 1
    if (-not $next) { $next = $all | Where-Object { -not $done[$_.name] } | Select-Object -First 1 }   # (a cycle: by name)
    $done[$next.name] = $true; $tables.Add($next)
}

$total = 0
foreach ($t in $tables) {
    $table = $t.name.ToLowerInvariant()
    if ($skipTables -contains $table) { continue }
    $where = '1 = 1'
    if ($Template) {
        if ($table -match $transactionTables) { continue }
        if ($templateRules.ContainsKey($table)) {
            if ($null -eq $templateRules[$table]) { continue }
            $where = $templateRules[$table]
        }
    }
    $cols = Q "SELECT c.name, type_name(c.user_type_id) AS type FROM sys.columns c WHERE c.object_id = $($t.object_id) ORDER BY c.column_id"
    $keep = @($cols.Rows | Where-Object { $secret[$table] -notcontains $_.name.ToLowerInvariant() })
    $rows = Q "SELECT * FROM [$($t.name)] WHERE $where"
    if ($rows.Rows.Count -eq 0) { continue }
    $names = ($keep | ForEach-Object { $_.name.ToLowerInvariant() }) -join ', '
    $batch = New-Object System.Collections.Generic.List[string]; $batchBytes = 0
    foreach ($r in $rows.Rows) {
        $vals = foreach ($c in $keep) {
            $n = $c.name.ToLowerInvariant()
            $v = $r[$c.name]
            if ($Template -and $table -eq 'fl_companydetails' -and $templateCompany.ContainsKey($n)) { $v = $templateCompany[$n] }
            if ($Template -and $v -is [string] -and $v.Contains('<ImageData>')) { $v = Neutral $v }
            Lit $v $c.type (Is-CustomField $table $n)
        }
        $row = "('$CompanyId', " + ($vals -join ', ') + ')'
        # 200 rows or MaxStatementBytes to a statement, whichever comes first.
        if ($batch.Count -gt 0 -and ($batch.Count -eq 200 -or $batchBytes + $row.Length -gt $MaxStatementBytes)) {
            Emit ("insert into public.$table (company_id, $names) values`n" + ($batch -join ",`n") + ';'); $batch.Clear(); $batchBytes = 0
        }
        $batch.Add($row); $batchBytes += $row.Length
    }
    if ($batch.Count -gt 0) { Emit ("insert into public.$table (company_id, $names) values`n" + ($batch -join ",`n") + ';') }
    $total += $rows.Rows.Count
}
if (-not $Template) {
    Emit "insert into public.company_invites (company_id, email, role) values ('$CompanyId', $(Lit $OwnerEmail.Trim().ToLowerInvariant() 'nvarchar' $false), 'owner');"
    # An owner who already has a confirmed account joins now.
    Emit "select app.accept_invites(u.id, u.email) from auth.users u where lower(u.email) = $(Lit $OwnerEmail.Trim().ToLowerInvariant() 'nvarchar' $false) and u.email_confirmed_at is not null;"
}
Close-Part
"Wrote $total rows of $Database as company $CompanyId in $($files.Count) file(s):"
$files
