# Shared parts of the voucher save parity suites (dot-sourced). The caller sets $V before:
#   $V = @{ Vind = 3000; Route = '/SalesInvoice'; Users = 9101..9103 }
# and gets: HTTP/DB helpers, snapshot + cleanup SQL ($snapshotSql, $cleanup), ReferenceForm, Save,
# CompareVoucher (+ CompareArchived for vouchers the desktop deleted), WebHid.
# Test vouchers are numbered 'WT-...' or created by the suite's users; everything is removed afterwards.
$ErrorActionPreference = 'Stop'
$base = if ($env:MANISHEE_BASE) { $env:MANISHEE_BASE } else { 'https://localhost:7228' }  # another running instance: set MANISHEE_BASE
$pass = 0; $fail = 0
$V.Extra = "fl_extrabody$($V.Vind)"; $V.Custom = "fl_customheader$($V.Vind)"
$JarDir = Split-Path -Parent $PSScriptRoot  # tests/e2e (this file is in tests/e2e/lib)
$V.UserMin = ($V.Users | Measure-Object -Minimum).Minimum; $V.UserMax = ($V.Users | Measure-Object -Maximum).Maximum

function Check($name, $cond, $detail = $null) {
    if ($cond) { $script:pass++; "PASS  $name"; return }
    $script:fail++; "FAIL  $name"; if ($detail) { foreach ($d in @($detail)) { "        $d" } }
}
function Token($html) { if ($html -match 'name="__RequestVerificationToken" type="hidden" value="([^"]+)"') { $Matches[1] } else { throw 'no antiforgery token' } }
function UseJar($name) { $script:jar = Join-Path $JarDir "jar-$name.txt"; Remove-Item $script:jar -ErrorAction SilentlyContinue }
function SetJar($name) { $script:jar = Join-Path $JarDir "jar-$name.txt" }
function Http([string[]]$curlArgs) {
    $out = (& curl.exe -sk -L -c $script:jar -b $script:jar -w "`n@@%{http_code} %{url_effective}" @curlArgs) -join "`n"
    $i = $out.LastIndexOf('@@'); $meta = $out.Substring($i + 2).Split(' ')
    [pscustomobject]@{ Content = $out.Substring(0, $i); StatusCode = [int]$meta[0]; Path = ([Uri]$meta[1]).AbsolutePath }
}
function Get($path) { Http @("$base$path") }
function PostPairs($path, $pairs) { $a = @("$base$path"); foreach ($p in $pairs) { $a += @('--data-urlencode', "$($p[0])=$($p[1])") }; Http $a }
function Post($path, $form) { $a = @("$base$path"); foreach ($k in $form.Keys) { $a += @('--data-urlencode', "$k=$($form[$k])") }; Http $a }
function Db($sql, $params = @{}) {
    $cn = New-Object System.Data.SqlClient.SqlConnection 'Server=.;Database=Manishee00002;Integrated Security=True'; $cn.Open()
    $c = $cn.CreateCommand(); $c.CommandText = $sql; $c.CommandTimeout = 120
    foreach ($k in $params.Keys) { [void]$c.Parameters.AddWithValue($k, $params[$k]) }
    $a = New-Object System.Data.SqlClient.SqlDataAdapter($c); $t = New-Object System.Data.DataTable; [void]$a.Fill($t); $cn.Close(); ,$t
}
function Scalar($sql) { (Db $sql).Rows[0][0] }
function Login($user, $pw) { for ($try = 1; $try -le 3; $try++) { $r = Get '/Account/Login'; $res = Post '/Account/Login' @{ Company = 'Manishee00002'; UserName = $user; Password = $pw; __RequestVerificationToken = (Token $r.Content) }; if ($res.StatusCode -ne 429) { return $res }; Write-Host "      (login rate limit hit, waiting 61s)"; Start-Sleep -Seconds 61 }; $res }
function NewPw { -join ((48..57) + (65..90) + (97..122) | Get-Random -Count 16 | ForEach-Object { [char]$_ }) }
function Inv($v) { ([double]$v).ToString('R', [Globalization.CultureInfo]::InvariantCulture) }
function Errors($resp) { [regex]::Matches($resp.Content, '(?s)class="(?:text-danger[^"]*field-validation-error|alert alert-(?:danger|warning)[^"]*)"[^>]*>(.*?)</(?:span|div)>') | ForEach-Object { ($_.Groups[1].Value -replace '<[^>]+>', ' ' -replace '\s+', ' ').Trim() } | Where-Object { $_ } }

# ---------------------------------------------------------------- snapshot / cleanup
$tables = 'fl_data', 'fl_header', 'fl_screendata', 'fl_screenfooter', $V.Extra, $V.Custom, 'fl_attachheader', 'fl_headerpost', 'fl_billadjust', 'fl_stock', 'fl_headerdelete', 'fl_datadelete', 'fl_screendatadelete', 'fl_screenfooterdelete', 'fl_user', 'fl_role'
$snapshotSql = 'select ' + (($tables | ForEach-Object {
    $cols = if ($_ -eq 'fl_attachheader') { "fattid, hashbytes('SHA2_256', cast(fimage1 as varbinary(max)))" } elseif ($_ -eq 'fl_user') { 'fmasterid, fname, RoleId, Block_User' } else { '*' }
    "(select count(*) from $_) [$_], (select checksum_agg(binary_checksum($cols)) from $_) [$($_)_c]" }) -join ', ')

$mine = "(vno like 'WT-%' or fuserid between $($V.UserMin) and $($V.UserMax)) and vind = $($V.Vind)"
$cleanup = @"
declare @h table (hid int); insert into @h select hid from fl_header where $mine;
declare @b table (fbid int); insert into @b select fbid from fl_data where fhid in (select hid from @h) and fvchindex = $($V.Vind);
declare @dh table (hid int); insert into @dh select hid from fl_headerdelete where $mine;
declare @k table (p int, d date, w int); insert into @k select fprodid, fdate, fwarehouse from fl_data where fbid in (select fbid from @b) and fprodid <> 0
    union select fprodid, fdate, fwarehouse from fl_datadelete where fhid in (select hid from @dh) and fvchindex = $($V.Vind) and fprodid <> 0;
delete from fl_screendata where fscreenid in (select fbid from @b);
delete from $($V.Extra) where feid in (select fbid from @b);
delete from fl_billadjust where fRefId in (select fbid from @b);
delete from fl_data where fbid in (select fbid from @b);
delete from fl_screenfooter where fscreenid in (select hid from @h);
delete from $($V.Custom) where fcustomid in (select hid from @h);
delete from fl_attachheader where fattid in (select hid from @h);
delete from fl_headerpost where fhid in (select hid from @h);
delete from fl_header where hid in (select hid from @h);
delete from fl_screendatadelete where fscreenid in (select fbid from fl_datadelete where fhid in (select hid from @dh) and fvchindex = $($V.Vind));
delete from fl_screenfooterdelete where fscreenid in (select hid from @dh);
delete from fl_datadelete where fhid in (select hid from @dh) and fvchindex = $($V.Vind);
delete from fl_headerdelete where hid in (select hid from @dh);
declare @p int, @d date, @w int;
declare c cursor local for select distinct p, d, w from @k; open c; fetch next from c into @p, @d, @w;
while @@fetch_status = 0 begin exec dbo.InsertUpdateStock @fprodid = @p, @fdate = @d, @fwarehouse = @w; fetch next from c into @p, @d, @w; end
close c; deallocate c;
delete from fl_logindetails where fuserid between $($V.UserMin) and $($V.UserMax);
delete from fl_user where fmasterid between $($V.UserMin) and $($V.UserMax);
delete from fl_role where froleid between $($V.UserMin) and $($V.UserMax);
"@

$insertUserSql = "insert into fl_user(fmasterid,fname,empid,pass,confirm_password,email,email_password,Mobile,Phone,Block_User,fcostcenter,Photo,Signatures,RoleId,fwarehouse) values(@id,@n,0,@p,@p,'','','','',0,0,0x,0x,@r,0)"
function NewUser([int]$id, [string]$name, [string]$rights) {
    $p = NewPw
    Db "insert into fl_role(froleid,frolename,Rights,restricts) values(@id, @n, @r, '')" @{ '@id' = $id; '@n' = "WebTest $name"; '@r' = $rights } | Out-Null
    Db $insertUserSql @{ '@id' = $id; '@n' = "webtest_$($name.ToLowerInvariant())"; '@p' = $p; '@r' = $id } | Out-Null
    $p
}

# ---------------------------------------------------------------- building the web form from a desktop voucher
function ReferenceFormFrom([string]$data, [string]$screen, [string]$header, [string]$footer, [int]$hid, [string]$number, $overrides) {
    $h = (Db "select top 1 d.*, hd.fcustomerorderno, hd.fcustomerorderdate, hd.fcurrency, (select f.fscreenvalue15 from $footer f where f.fscreenid = hd.hid) roff from $data d join $header hd on hd.hid = d.fhid where d.fhid = $hid and d.ffirstrowflag <> 2 order by d.fseqid").Rows[0]
    $pairs = New-Object System.Collections.Generic.List[object]
    function Add($k, $v) { $pairs.Add(@($k, $v)) }
    Add 'Input.Number' $number
    Add 'Input.Date' $h.fdate.ToString('yyyy-MM-dd'); Add 'Input.DueDate' $h.fduedate.ToString('yyyy-MM-dd')
    Add 'Input.PartyId' $h.fdebitacc; Add 'Input.AccountId' $h.fcreditacc; Add 'Input.PlaceOfSupplyId' $h.fstate
    Add 'Input.ShipToId' $h.fshipto; Add 'Input.PaymentTermsId' $h.fpaymentterms; Add 'Input.PriceBookId' $h.fpricebookid
    Add 'Input.CostCenterId' $h.fcostcenter; Add 'Input.WarehouseId' $h.fwarehouse; Add 'Input.CurrencyId' $h.fcurrency
    Add 'Input.UpdateStock' $(if ($h.finvupdate -eq 1) { 'true' } else { 'false' })
    Add 'Input.CustomerOrderNo' $h.fcustomerorderno; Add 'Input.CustomerOrderDate' $h.fcustomerorderdate.ToString('yyyy-MM-dd')
    Add 'Input.RoundOff' $(if ($h.roff -is [DBNull]) { '' } else { Inv $h.roff })  # ignored where round-off is automatic
    $extraJoin = if ($data -eq 'fl_data') { "left join $($V.Extra) e on e.feid = d.fbid" } else { "left join (select null feid, null fextra1) e on 1 = 0" }
    $lines = Db "select d.fprodid, d.funit, d.fqty, d.frate, d.ftax, cast(e.fextra1 as nvarchar(max)) descr, s.fdisper, s.fpackingper, s.ffreightper from $data d join $screen s on s.fscreenid = d.fbid $extraJoin where d.fhid = $hid and d.ffirstrowflag <> 2 order by d.fseqid"
    $i = 0
    foreach ($l in $lines.Rows) {
        $p = "Input.Lines[$i]"
        Add "$p.ProductId" $l.fprodid; Add "$p.ProductText" ''; Add "$p.Description" $(if ($l.descr -is [DBNull]) { '' } else { $l.descr }); Add "$p.UnitId" $l.funit
        Add "$p.Quantity" (Inv $l.fqty); Add "$p.Rate" (Inv $l.frate); Add "$p.TaxId" $l.ftax
        foreach ($col in 'fdisper', 'fpackingper', 'ffreightper') { Add "$p.Entries[$col]" $(if ($l.$col -ne 0) { Inv $l.$col } else { '' }) }
        $i++
    }
    if ($data -eq 'fl_data') {
        $j = 0
        foreach ($a in (Db "select b.fRef, abs(b.fAmount) amt from fl_billadjust b join fl_data d on d.fbid = b.fRefId where d.fhid = $hid and b.freftype = 3 order by b.fRef").Rows) {
            Add "Input.Adjustments[$j].BillNo" $a.fRef; Add "Input.Adjustments[$j].Amount" (Inv $a.amt); $j++
        }
    }
    foreach ($k in $overrides.Keys) { $found = $false; for ($j = 0; $j -lt $pairs.Count; $j++) { if ($pairs[$j][0] -eq $k) { $pairs[$j] = @($k, $overrides[$k]); $found = $true } }; if (-not $found) { Add $k $overrides[$k] } }
    $pairs
}
function ReferenceForm([int]$hid, [string]$number, $overrides = @{}) { ReferenceFormFrom 'fl_data' 'fl_screendata' 'fl_header' 'fl_screenfooter' $hid $number $overrides }
# For a voucher the desktop deleted: rebuilt from the fl_*delete archive (description defaults to the print name).
function ArchivedForm([int]$hid, [string]$number, $overrides = @{}) { ReferenceFormFrom 'fl_datadelete' 'fl_screendatadelete' 'fl_headerdelete' 'fl_screenfooterdelete' $hid $number $overrides }

# Receipt / payment: party = fcreditacc, cash/bank = fdebitacc, one line (amount + extra fields), adjustments, remainder type.
function CashReferenceForm([int]$hid, [string]$number, $overrides = @{}) {
    $h = (Db "select top 1 d.*, hd.fcurrency from fl_data d join fl_header hd on hd.hid = d.fhid where d.fhid = $hid order by d.fseqid").Rows[0]
    $pairs = New-Object System.Collections.Generic.List[object]
    function Add($k, $v) { $pairs.Add(@($k, $v)) }
    Add 'Input.Number' $number; Add 'Input.Date' $h.fdate.ToString('yyyy-MM-dd')
    Add 'Input.PartyId' $h.fcreditacc; Add 'Input.AccountId' $h.fdebitacc; Add 'Input.CurrencyId' $h.fcurrency
    Add 'Input.PlaceOfSupplyId' $h.fstate; Add 'Input.PaymentTermsId' $h.fpaymentterms; Add 'Input.PriceBookId' $h.fpricebookid
    Add 'Input.Amount' (Inv $h.fgross)
    $e = (Db "select * from $($V.Extra) where feid = $($h.fbid)").Rows
    if ($e.Count) { foreach ($col in $e[0].Table.Columns.ColumnName | Where-Object { $_ -like 'fextra*' }) {
        $val = $e[0][$col]
        $text = if ($val -is [DateTime]) { if ($val.Year -gt 1950) { $val.ToString('yyyy-MM-dd') } else { '' } } elseif ($val -is [DBNull]) { '' } else { "$val".Trim() }
        if ($text) { Add "Input.Extras[$col]" $text } } }
    $j = 0
    foreach ($a in (Db "select b.fRef, abs(b.fAmount) amt from fl_billadjust b where b.fRefId = $($h.fbid) and b.freftype = 3 order by b.fRef").Rows) {
        Add "Input.Adjustments[$j].BillNo" $a.fRef; Add "Input.Adjustments[$j].Amount" (Inv $a.amt); $j++
    }
    $newRef = [int](Scalar "select count(*) from fl_billadjust where fRefId = $($h.fbid) and freftype = 1")
    Add 'Input.RemainderOnAccount' $(if ($newRef -gt 0) { 'false' } else { 'true' })
    foreach ($k in $overrides.Keys) { $found = $false; for ($i = 0; $i -lt $pairs.Count; $i++) { if ($pairs[$i][0] -eq $k) { $pairs[$i] = @($k, $overrides[$k]); $found = $true } }; if (-not $found) { Add $k $overrides[$k] } }
    $pairs
}

# Custom header fields the company has made mandatory (Manishee00002 Sales Invoice: B combobox, D masked date, Q text),
# read once when the suite starts, so a field a test makes mandatory later is still left to that test.
$script:requiredCustom = @()
$cs = (Db "select * from fl_salesinvoicetransactionsettings where fvoucherindex = $($V.Vind)").Rows
if ($cs.Count) {
    foreach ($n in 1..30) {
        if ("$($cs[0]["fcustom${n}View"])" -match 'Mandatory' -and "$($cs[0]["fcustom${n}dtype"])" -ne 'Image') {
            $script:requiredCustom += [pscustomobject]@{ Slot = $n; Type = "$($cs[0]["fcustom${n}dtype"])".Trim() }
        }
    }
}
# Columns of the custom header table the suite filled in itself (compared only where the reference has a value).
$script:filledCustom = @($script:requiredCustom | ForEach-Object { "fcustom$($_.Slot)" })
# A valid value for each required custom field the form does not post (references were saved before they were required).
function WithRequiredCustom($pairs) {
    $pairs = @($pairs)
    $posted = @($pairs | ForEach-Object { $_[0] })
    $date = @($pairs | Where-Object { $_[0] -eq 'Input.Date' } | ForEach-Object { $_[1] })[0]
    if (-not $date) { $date = (Get-Date).ToString('yyyy-MM-dd') }
    foreach ($f in $script:requiredCustom) {
        $key = "Input.Custom[$($f.Slot)]"
        if ($posted -contains $key) { continue }
        $value = switch -Regex ($f.Type) {
            'Combobox' { "$(Scalar "select isnull(min(fmasterid), 0) from fl_customcomboboxvoucher where try_cast(fcolumnindex as int) = $($f.Slot) and try_cast(fvoucherindex as int) = $($V.Vind) and isnull(fview, '') <> 'Hidden' and fmasterid <> 0")" }
            'Date' { $date }
            'Number|Decimal' { '1' }
            default { 'WT' }
        }
        $pairs += ,@($key, $value)
    }
    $pairs
}

# -NoConfirm: leave a negative-stock warning unanswered (the suites checking the warning itself).
function Save($path, $pairs, [string]$submit = 'save', [switch]$NoConfirm) {
    $pairs = WithRequiredCustom $pairs
    # The references were entered before any attachment slot was made mandatory, and these posts carry no pictures:
    # mandatory attachment slots are relaxed for the post and restored right after (attachment-test covers them).
    $views = (Db "select fimage1View, fimage2View, fimage3View, fimage4View, fimage5View from fl_salesinvoicetransactionsettings where fvoucherindex = $($V.Vind)").Rows
    $relaxed = $views.Count -gt 0 -and (@(1..5 | Where-Object { "$($views[0]["fimage${_}View"])" -match 'Mandatory' }).Count -gt 0)
    if ($relaxed) { Db "update fl_salesinvoicetransactionsettings set $((1..5 | ForEach-Object { "fimage${_}View = case when fimage${_}View like '%Mandatory%' then 'Normal' else fimage${_}View end" }) -join ', ') where fvoucherindex = $($V.Vind)" | Out-Null }
    try {
        $t = Token (Get ($path -replace '/(Create|Edit/\d+)$', '/Create')).Content
        $r = PostPairs $path (@($pairs) + ,@('submit', $submit) + ,@('__RequestVerificationToken', $t))
        # Negative stock warning for users without the "alownegativestock" right: confirm, as the desktop's Yes.
        if (-not $NoConfirm -and $r.Content -match 'name="Input.ConfirmNegativeStock"') {
            $t = Token $r.Content
            $r = PostPairs $path (@($pairs) + ,@('Input.ConfirmNegativeStock', 'true') + ,@('submit', $submit) + ,@('__RequestVerificationToken', $t))
        }
    }
    finally {
        if ($relaxed) {
            $p = @{}; foreach ($i in 1..5) { $p["@v$i"] = "$($views[0]["fimage${i}View"])" }
            Db "update fl_salesinvoicetransactionsettings set $((1..5 | ForEach-Object { "fimage${_}View = @v$_" }) -join ', ') where fvoucherindex = $($V.Vind)" $p | Out-Null
        }
    }
    $r
}

# ---------------------------------------------------------------- row comparison
# Every column except identities, numbers, timestamps, user/computer.
$ignore = @{
    fl_data = 'fbid', 'fhid', 'fvoucherno', 'fcreatedate', 'fcustomid', 'fscreenid', 'fcustombid', 'fbatchid'
    fl_header = 'hid', 'vno', 'creationdate', 'creationtime', 'lasteditdate', 'lastedittime', 'fuserid', 'frole', 'Computername', 'isprint'  # isprint: set by printing
    fl_screendata = 'fscreenid'; fl_screenfooter = 'fscreenid'; fl_headerpost = 'fhid'
    fl_billadjust = 'fRefId'
}
$ignore[$V.Extra] = 'feid'; $ignore[$V.Custom] = 'fcustomid'
# Suites whose references were valued in an older stock ledger (before later purchases) skip the ledger-based values.
if ($V.IgnoreStockValue) { $ignore.fl_data = @($ignore.fl_data) + 'fstockvalue', 'favgrate' }
function CompareTable($label, $table, $deskWhere, $webWhere, $order, $deskTable = $table) {
    $d = Db "select * from $deskTable where $deskWhere order by $order"; $w = Db "select * from $table where $webWhere order by $order"
    $diffs = @()
    if ($d.Rows.Count -ne $w.Rows.Count) { $diffs += "row count desktop $($d.Rows.Count) web $($w.Rows.Count)" }
    else {
        for ($i = 0; $i -lt $d.Rows.Count; $i++) {
            foreach ($col in $d.Columns.ColumnName) {
                if (@($ignore[$table]) -contains $col -or -not $w.Columns.Contains($col)) { continue }
                $a = $d.Rows[$i][$col]; $b = $w.Rows[$i][$col]
                if ($a -is [byte[]]) { $a = [BitConverter]::ToString($a); $b = [BitConverter]::ToString([byte[]]$b) }
                # New references get fresh numbers; an adjustment's fRef (> 0) is the adjusted bill and must match.
                if ($table -eq 'fl_billadjust' -and $col -eq 'fRef' -and [long]$a -lt 0) { continue }
                # A custom column added after the reference was saved holds the database default (1900-01-01), not what
                # the desktop writes for an empty field: nothing to compare.
                if ($table -eq $V.Custom -and $a -is [DateTime] -and $a.Year -eq 1900) { continue }
                # A footer slot named (add to net) after the reference was saved: the desktop now stores the sales account as
                # its posting account (frm_salinv footer loop); the reference has 0 and no amount in that slot.
                if ($table -eq 'fl_screenfooter' -and $col -match '^fscreenAccpost(\d+)$' -and [int]$Matches[1] -lt 15 -and "$a" -eq '0' -and [double]$d.Rows[$i]["fscreenper$($Matches[1])"] -eq 0 -and [double]$d.Rows[$i]["fscreenvalue$($Matches[1])"] -eq 0) { continue }
                # A required field the reference has no value for was filled in by the suite (WithRequiredCustom).
                if ($table -eq $V.Custom -and $script:filledCustom -contains $col -and ($a -is [DBNull] -or "$a".Trim() -in '', '0' -or ($a -is [DateTime] -and $a.Year -le 1950))) { continue }
                # Without an order number the desktop stamps the order date with the save date: compare each with its own day.
                if ($table -eq 'fl_header' -and $col -eq 'fcustomerorderdate' -and "$($d.Rows[$i].fcustomerorderno)".Trim() -eq '' -and "$a" -eq "$($d.Rows[$i].creationdate)" -and "$b" -eq "$($w.Rows[$i].creationdate)") { $a = $b }
                if ("$a" -ne "$b") { $diffs += "row $($i + 1) $col : desktop '$a' web '$b'" }
            }
        }
    }
    Check "$label $table matches the desktop" ($diffs.Count -eq 0) ($diffs | Select-Object -First 8)
}
# -NoBills: the reference's bills are not what the desktop means to write (journal-kind vouchers saved by builds whose
# save tests "voucherfdflg == 18 && voucherfdflg == 22" have none); the suite checks them itself.
function CompareVoucher($label, [int]$deskHid, [int]$webHid, [switch]$NoBills) {
    CompareTable $label 'fl_header' "hid=$deskHid" "hid=$webHid" 'hid'
    CompareTable $label 'fl_data' "fhid=$deskHid" "fhid=$webHid" 'ffirstrowflag, fseqid'
    CompareTable $label 'fl_screendata' "fscreenid in (select fbid from fl_data where fhid=$deskHid)" "fscreenid in (select fbid from fl_data where fhid=$webHid)" 'fscreenid'
    CompareTable $label $V.Extra "feid in (select fbid from fl_data where fhid=$deskHid)" "feid in (select fbid from fl_data where fhid=$webHid)" 'feid'
    CompareTable $label 'fl_screenfooter' "fscreenid=$deskHid" "fscreenid=$webHid" 'fscreenid'
    CompareTable $label $V.Custom "fcustomid=$deskHid" "fcustomid=$webHid" 'fcustomid'
    CompareTable $label 'fl_headerpost' "fhid=$deskHid" "fhid=$webHid" 'fhid'
    if (-not $NoBills) {
        CompareTable $label 'fl_billadjust' "fRefId in (select fbid from fl_data where fhid=$deskHid)" "fRefId in (select fbid from fl_data where fhid=$webHid)" 'fRefId, freftype, fRef'
    }
    $ph =Db "select convert(varchar(64), hashbytes('SHA2_256', cast(fimage1 as varbinary(max))), 2) a, convert(varchar(64), hashbytes('SHA2_256', cast(fimage5 as varbinary(max))), 2) b from fl_attachheader where fattid in ($deskHid, $webHid)"
    Check "$label attachment row has the desktop's placeholder images" ($ph.Rows.Count -eq 2 -and $ph.Rows[0].a -eq $ph.Rows[1].a -and $ph.Rows[0].b -eq $ph.Rows[1].b)
}
# A voucher the desktop deleted: compare against what DeleteAll archived (header, rows, screen data, footer).
function CompareArchived($label, [int]$deskHid, [int]$webHid) {
    CompareTable $label 'fl_header' "hid=$deskHid" "hid=$webHid" 'hid' 'fl_headerdelete'
    CompareTable $label 'fl_data' "fhid=$deskHid and fvchindex=$($V.Vind)" "fhid=$webHid" 'ffirstrowflag, fseqid' 'fl_datadelete'
    CompareTable $label 'fl_screendata' "fscreenid in (select fbid from fl_datadelete where fhid=$deskHid and fvchindex=$($V.Vind))" "fscreenid in (select fbid from fl_data where fhid=$webHid)" 'fscreenid' 'fl_screendatadelete'
    CompareTable $label 'fl_screenfooter' "fscreenid=$deskHid" "fscreenid=$webHid" 'fscreenid' 'fl_screenfooterdelete'
}
# Desktop vouchers temporarily taken out of the stock ledger (fsuspendflg 2, as a desktop edit does) so a web copy is
# valued in the ledger the desktop saw. Restore before the cleanup recomputes stock.
$script:hidden = @{}
function HideFromLedger([int]$hid) {
    foreach ($r in (Db "select fbid, fsuspendflg from fl_data where fhid = $hid").Rows) { $script:hidden[[int]$r.fbid] = [int]$r.fsuspendflg }
    Db "update fl_data set fsuspendflg = 2 where fhid = $hid" | Out-Null
}
function RestoreHidden {
    foreach ($k in @($script:hidden.Keys)) { Db "update fl_data set fsuspendflg = $($script:hidden[$k]) where fbid = $k" | Out-Null }
    $script:hidden = @{}
}
function WebHid($number) { [int](Scalar "select isnull(max(hid), 0) from fl_header where vno = '$number' and vind = $($V.Vind)") }
