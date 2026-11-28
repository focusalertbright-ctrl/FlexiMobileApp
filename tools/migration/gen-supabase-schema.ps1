# Generates supabase/migrations/20261018000200_manishee_tables.sql from a company database: every Manishee table the web
# uses, as PostgreSQL, with company_id, a per-company key, the legacy foreign keys scoped to the company, indexes and
# Row Level Security. See docs/migration/supabase.md.
#
#   tools/migration/gen-supabase-schema.ps1 -Database Manishee00001
#
# Regenerate whenever the company schema changes. Rules applied to the SQL Server columns:
#   names lower-cased (PostgreSQL folds unquoted names: fGSTIN -> fgstin, RoleId -> roleid);
#   int -> integer, bigint -> bigint, float -> double precision, date -> date, datetime -> timestamp,
#   (n)varchar / nchar (n) -> varchar(n), (max) -> text;
#   image / varbinary -> text: the Supabase Storage path of the file (bucket "manishee", '<company_id>/...');
#   the custom-field columns whose type the company chooses (fcustomN / fextraN; the web ALTERs them) -> text;
#   password / token columns are left out (app_private.company_secrets).
param(
    [string]$Server = '.',
    [string]$Database = 'Manishee00001',
    [string]$Out = (Join-Path $PSScriptRoot '..\..\supabase\migrations\20261018000200_manishee_tables.sql')
)
$ErrorActionPreference = 'Stop'

if ($env:MANISHEE_TEST_DB -and -not $PSBoundParameters.ContainsKey('Server')) {
    $b = New-Object System.Data.SqlClient.SqlConnectionStringBuilder $env:MANISHEE_TEST_DB; $b['Initial Catalog'] = $Database; $cs = $b.ConnectionString
} else { $cs = "Server=$Server;Database=$Database;Integrated Security=True" }
$cn = New-Object System.Data.SqlClient.SqlConnection $cs; $cn.Open()
function Q($sql) { $c = $cn.CreateCommand(); $c.CommandText = $sql; $c.CommandTimeout = 300; $a = New-Object System.Data.SqlClient.SqlDataAdapter($c); $t = New-Object System.Data.DataTable; [void]$a.Fill($t); ,$t }

# ---------------------------------------------------------------- rules

# Not tenant data: the SQL Server patch log.
$skipTables = @('fl_patchstatus')
$secret = @{
    'fl_user' = @('pass', 'confirm_password', 'email_password')
    'fl_companydetails' = @('fpassword', 'fcnfrmpass')
    'fl_emailsettings' = @('fpassword')
    'fl_emailprintsettings' = @('fpassword')
    'fl_whatsapp' = @('ftoken')
    'fl_gstconfiguration' = @('fcol12', 'fcol14')
}
# Columns whose type each company sets in Transaction / Master Settings.
function Is-CustomField($table, $column) {
    ($table -match '^fl_customheader\d+$' -and $column -match '^fcustom\d+$') -or
    ($table -match '^fl_extrabody\d+$' -and $column -match '^fextra\d+$') -or
    ($table -match '^fl_\w+mastercustom$' -and $column -match '^fcustom\d+$')
}
$transactionTables = '^(fl_header|fl_data|fl_screendata|fl_screenfooter|fl_headerpost|fl_billadjust|fl_stock|fl_snotracking|fl_attachheader|fl_customheader\d+|fl_extrabody\d+|fl_einvoice|fl_ewaybill|fl_eexport|fl_\w+delete)$'
$logTables = '^(fl_logindetails|fl_emailhistory)$'
# Tables without a primary key: a surrogate rowid, and a unique key where the data has one.
$uniqueKeys = @{ 'fl_stock' = @('fprodid', 'fdate', 'fwarehouse') }
$naturalKeys = @{ 'fl_sales' = @('fmasterid') }
# Lookups the reports and the voucher screen run (on top of the primary keys, all of which start with company_id).
$extraIndexes = @{
    'fl_data' = @('fhid', 'fdate', 'fdebitacc, fdate', 'fcreditacc, fdate', 'fprodid, fwarehouse, fdate', 'fvchindex, ffinid', 'fserialnoid')
    'fl_header' = @('vind, ffinid, vno')
    'fl_billadjust' = @('faccid', 'frefid', 'fref')
    'fl_snotracking' = @('fproductid, fwarid', 'fserialid', 'fserialno')
    'fl_ratemaster' = @('fprodid, fpricebookid')
    'fl_salespricebook' = @('fproductid, fpricebookid')
    'fl_pricebookrate' = @('fproductid, fpricebookid')
    'fl_customermaster' = @('fgrpid', 'fcode', 'fname', 'fheaderid')
    'fl_productmaster' = @('fgrpid', 'fcode', 'fname', 'fbarcode', 'fheaderid')
    'fl_shiptomaster' = @('fgrpid', 'fcustid', 'fheaderid')
    'fl_costcentermaster' = @('fgrpid', 'fheaderid')
    'fl_warehouse' = @('fgrpid', 'fheaderid')
    'fl_financialyearsetting' = @('fvind, ffinid')
    'fl_financialyearsetting1' = @('fvind, ffinid, fcostcenterid')
    'fl_reportvchcolumn' = @('fflg')
    'fl_user' = @('auth_user_id')
}

# The GST tables are created on first use by the desktop / web (no definition in a fresh company database);
# their columns as Manishee.Data/Gst/EDocumentRepository.cs and GstRepository.cs write them.
$fcols = { (1..5 | % { "fcol$_|int|" }) + (6..10 | % { "fcol$_|text|" }) + (11..15 | % { "fcol$_|int|" }) }
$gstTables = [ordered]@{
    'fl_ewaybill' = @('fewayid|int|PK', 'ftransport_mode|text|', 'fetranstype|text|', 'fdistance|float|', 'ftransporter_id|text|', 'ftrans_doc_no|text|',
        'ftrans_doc_date|text|', 'fvehicle_no|text|', 'fsupplytype|text|', 'fsub_supply_type|text|', 'fdoctype|text|', 'fewbcancelreason|text|', 'fewb_no|text|',
        'fewb_gendt|text|', 'fewb_valid_till|text|', 'fewbcanceldt|varchar(50)|', 'fewbrejectdt|varchar(50)|', 'fewb_status|text|', 'fremaingdistance|float|',
        'ftripsheetno|text|', 'ftripsheetdate|varchar(50)|') + (& $fcols) + @('ftransporter_name|text|')
    'fl_einvoice' = @('feinvid|int|PK', 'ftransactiontype|text|', 'firn|text|', 'fack_no|text|', 'fack_dt|text|', 'fsigned_qr_code|text|',
        'feinvoicecanceldt|varchar(50)|', 'feinvoicereason|text|', 'fdespatchname|text|', 'fdespatchaddress1|text|', 'fdespatchaddress2|text|',
        'fdespatchcity|int|', 'fdespatchpin|text|', 'fdespatchstate|int|', 'fqr_code|text|') + (& $fcols)
    'fl_eexport' = @('fexpid|int|PK', 'fportcode|text|', 'fshippingbillno|text|', 'fshippingbilldate|date|', 'fportofloading|text|', 'fdestination|text|',
        'fmodeofshipment|text|', 'fclaimrefund|text|', 'fexporttype|text|') + (& $fcols)
    'fl_gstconfiguration' = @('fmasterid|int|PK', 'fname|text|', 'flegalname|text|', 'fgstin|varchar(50)|', 'fgstdate|timestamp|', 'ftin|text|', 'fstate|int|',
        'fpin|varchar(50)|', 'faggregate1|float|', 'fpan|varchar(50)|', 'ftaxpayertype|int|', 'fbankname|text|', 'fbranch|text|', 'faccountno|text|',
        'fbranchifsc|text|', 'finvoiceno|int|', 'fgstvoucher|int|', 'faccountmaster|int|', 'fdateapplyfrom|timestamp|', 'feinvoicehsn|int|', 'fqrcode|int|',
        'fcontactperson|text|', 'fmobileno|text|', 'fphoneno|text|', 'faddress1|text|', 'faddress2|text|', 'fcity|text|', 'fdistrict|text|', 'femail|text|') +
        (1..5 | % { "fcol$_|int|" }) + (6..20 | % { "fcol$_|text|" }) + (21..30 | % { "fcol$_|float|" })
    'fl_gstvouchertype' = @('fmasterid|int|PK', 'fvouchertype|int|', 'fbusinesstype|text|', 'fnatureofdoc|text|')
}

# ---------------------------------------------------------------- read the company database

$cols = Q @"
select lower(t.name) tbl, lower(c.name) col, type_name(c.user_type_id) type,
       columnproperty(c.object_id, c.name, 'charmaxlen') len, c.is_nullable nullable, c.column_id,
       case when pk.column_id is not null then 1 else 0 end in_pk, isnull(pk.key_ordinal, 0) pk_ord, dc.definition def
from sys.tables t join sys.columns c on c.object_id = t.object_id
left join (select ic.object_id, ic.column_id, ic.key_ordinal from sys.indexes i join sys.index_columns ic on ic.object_id = i.object_id and ic.index_id = i.index_id
           where i.is_primary_key = 1) pk on pk.object_id = c.object_id and pk.column_id = c.column_id
left join sys.default_constraints dc on dc.parent_object_id = c.object_id and dc.parent_column_id = c.column_id
where t.is_ms_shipped = 0 and schema_name(t.schema_id) = 'dbo'
order by t.name, c.column_id
"@
$fks = Q @"
select lower(object_name(f.parent_object_id)) child, lower(col_name(fc.parent_object_id, fc.parent_column_id)) col,
       lower(object_name(f.referenced_object_id)) parent, lower(col_name(fc.referenced_object_id, fc.referenced_column_id)) pcol, f.name
from sys.foreign_keys f join sys.foreign_key_columns fc on fc.constraint_object_id = f.object_id
order by 1, 2
"@

function PgType($type, $len, $table, $col) {
    if (Is-CustomField $table $col) { return 'text' }
    switch ($type) {
        'int' { 'integer' } 'bigint' { 'bigint' } 'smallint' { 'smallint' } 'bit' { 'boolean' } 'float' { 'double precision' } 'real' { 'real' }
        'date' { 'date' } 'datetime' { 'timestamp' } 'datetime2' { 'timestamp' } 'smalldatetime' { 'timestamp' }
        'image' { 'text' } 'varbinary' { 'text' } 'uniqueidentifier' { 'uuid' }
        { $_ -in @('varchar', 'nvarchar', 'char', 'nchar') } { if ($len -eq -1) { 'text' } else { "varchar($len)" } }
        default { throw "No PostgreSQL type for $table.$col ($type)" }
    }
}
function PgDefault($def) {
    if ($null -eq $def -or $def -is [DBNull]) { return '' }
    $v = $def -replace '^\(+', '' -replace '\)+$', ''
    if ($v -match "^-?\d+(\.\d+)?$") { return " default $v" }
    throw "Unknown default $def"
}

# table -> list of @{ Name; Type; NotNull; Default; Pk; Binary }
$tables = [ordered]@{}
foreach ($r in $cols.Rows) {
    if ($skipTables -contains $r.tbl) { continue }
    if ($secret[$r.tbl] -contains $r.col) { continue }
    if (-not $tables.Contains($r.tbl)) { $tables[$r.tbl] = New-Object System.Collections.Generic.List[object] }
    $tables[$r.tbl].Add([pscustomobject]@{
        Name = $r.col; Type = (PgType $r.type $r.len $r.tbl $r.col); NotNull = (-not $r.nullable) -or ($r.in_pk -eq 1); Default = (PgDefault $r.def)
        Pk = [int]$r.pk_ord; Binary = ($r.type -in @('image', 'varbinary')) })
}
foreach ($t in $gstTables.Keys) {
    if ($tables.Contains($t)) { continue }
    $tables[$t] = New-Object System.Collections.Generic.List[object]
    foreach ($spec in $gstTables[$t]) {
        $n, $ty, $pk = $spec -split '\|'
        if ($secret[$t] -contains $n) { continue }
        $pg = @{ int = 'integer'; float = 'double precision'; text = 'text'; date = 'date'; timestamp = 'timestamp' }[$ty]; if (-not $pg) { $pg = $ty }
        $tables[$t].Add([pscustomobject]@{ Name = $n; Type = $pg; NotNull = $pk -eq 'PK'; Default = ''; Pk = $(if ($pk -eq 'PK') { 1 } else { 0 }); Binary = $false })
    }
}

# ---------------------------------------------------------------- write

$sb = New-Object System.Text.StringBuilder
function W($line = '') { [void]$sb.AppendLine($line) }

W "-- GENERATED by tools/migration/gen-supabase-schema.ps1 from $Database ($((Get-Date).ToString('yyyy-MM-dd'))). Do not edit; regenerate."
W '--'
W '-- Every Manishee Billing table the ASP.NET Core web uses, one shared copy for all companies:'
W '--   company_id uuid (default: the signed-in user''s active company) first in every table and every primary key;'
W '--   the legacy integer ids numbered per company (app.assign_company_id_seq);'
W '--   the legacy foreign keys on (company_id, id), so a row can only point at its own company''s masters;'
W '--   RLS: select / insert / update / delete only where company_id = app.current_company_id().'
W '-- Column names are the legacy ones, lower-cased. Image columns hold Storage paths. Passwords: app_private.company_secrets.'
W

foreach ($t in $tables.Keys) {
    $c = $tables[$t]
    $pk = @($c | Where-Object Pk -gt 0 | Sort-Object Pk | ForEach-Object Name)
    $rowid = $false
    if ($pk.Count -eq 0 -and $naturalKeys[$t]) { $pk = $naturalKeys[$t]; foreach ($x in $c) { if ($pk -contains $x.Name) { $x.NotNull = $true } } }
    if ($pk.Count -eq 0) { $rowid = $true }
    $lines = New-Object System.Collections.Generic.List[string]
    $lines.Add("    company_id uuid not null default app.current_company_id() references public.companies (id) on delete cascade")
    if ($rowid) { $lines.Add('    rowid bigint generated by default as identity') }
    foreach ($x in $c) {
        $note = if ($x.Binary) { '  -- Storage path' } else { '' }
        $lines.Add("    $($x.Name) $($x.Type)$(if ($x.NotNull) { ' not null' })$($x.Default)$note")
    }
    if ($t -eq 'fl_user') { $lines.Add('    auth_user_id uuid references auth.users (id) on delete set null  -- the Supabase user signing in as this Manishee user') }
    $keyCols = if ($rowid) { 'company_id, rowid' } else { 'company_id, ' + ($pk -join ', ') }
    $lines.Add("    constraint ${t}_pkey primary key ($keyCols)")
    if ($uniqueKeys[$t]) { $lines.Add("    constraint ${t}_key unique nulls not distinct (company_id, $($uniqueKeys[$t] -join ', '))") }
    if ($t -eq 'fl_user') { $lines.Add('    constraint fl_user_auth_user_key unique (company_id, auth_user_id)') }

    W "create table public.$t ("
    # Join without the trailing-comment collision: the comment goes after the comma.
    for ($i = 0; $i -lt $lines.Count; $i++) {
        $l = $lines[$i]; $sep = if ($i -lt $lines.Count - 1) { ',' } else { '' }
        if ($l -match '^(.*?)(  -- .*)$') { W "$($Matches[1])$sep$($Matches[2])" } else { W "$l$sep" }
    }
    W ');'
    if ($rowid) { W "create index ${t}_company_idx on public.$t (company_id);" }
    if ($extraIndexes[$t]) {
        foreach ($ix in $extraIndexes[$t]) { W "create index ${t}_$(($ix -replace ', ', '_'))_idx on public.$t (company_id, $ix);" }
    }
    if (-not $rowid -and $pk.Count -eq 1 -and ($c | Where-Object { $_.Name -eq $pk[0] }).Type -eq 'integer') {
        W "create trigger ${t}_id before insert on public.$t for each row execute function app.assign_company_id_seq('$($pk[0])');"
    }
    W
}

W '-- ---------------------------------------------------------------- legacy foreign keys, per company'
W '-- Deferred so a voucher, a data migration or a company seed can write its rows in any order within the transaction.'
foreach ($f in $fks.Rows) {
    if (-not ($tables.Contains($f.child) -and $tables.Contains($f.parent))) { continue }
    W "alter table public.$($f.child) add constraint $($f.child)_$($f.col)_fkey foreign key (company_id, $($f.col)) references public.$($f.parent) (company_id, $($f.pcol)) deferrable initially deferred;"
    # fl_data gets no index per master column: they would slow every voucher save for the rare master delete.
    $covered = ($f.child -eq 'fl_data') -or ($extraIndexes[$f.child] | Where-Object { ($_ -split ', ')[0] -eq $f.col })
    if (-not $covered) { W "create index $($f.child)_$($f.col)_fk_idx on public.$($f.child) (company_id, $($f.col));" }
}
W

W '-- ---------------------------------------------------------------- registry, grants and Row Level Security'
W 'insert into app.tenant_tables (table_name, kind) values'
$reg = @($tables.Keys | ForEach-Object {
    $kind = if ($_ -match $transactionTables) { 'transaction' } elseif ($_ -match $logTables) { 'log' } elseif ($_ -match 'settings?\d*$|^fl_report|^fl_vouchertypes$|^fl_custom.*combobox|^fl_chartsettings$|^fl_printsettings$|^fl_barcode') { 'setting' } else { 'master' }
    "    ('$_', '$kind')" })
W (($reg -join ",`r`n") + ';')
W
foreach ($t in $tables.Keys) {
    W "alter table public.$t enable row level security;"
    # Supabase's default privileges grant ALL, TRUNCATE included (RLS does not apply to TRUNCATE).
    W "revoke all on public.$t from anon, authenticated;"
    W "grant select, insert, update, delete on public.$t to authenticated;"
    W "create policy ${t}_select on public.$t for select to authenticated using (company_id = (select app.current_company_id()));"
    W "create policy ${t}_insert on public.$t for insert to authenticated with check (company_id = (select app.current_company_id()));"
    W "create policy ${t}_update on public.$t for update to authenticated using (company_id = (select app.current_company_id())) with check (company_id = (select app.current_company_id()));"
    W "create policy ${t}_delete on public.$t for delete to authenticated using (company_id = (select app.current_company_id()));"
    W
}

$full = [IO.Path]::GetFullPath($Out)
[IO.File]::WriteAllText($full, $sb.ToString(), (New-Object System.Text.UTF8Encoding $false))
"Wrote $($tables.Count) tables to $full"
