$ErrorActionPreference = 'Stop'
$base = 'https://localhost:7228'
$pass = 0; $fail = 0
function Check($name, $cond, $detail = $null) {
    if ($cond) { $script:pass++; "PASS  $name"; return }
    $script:fail++; "FAIL  $name"; if ($detail) { "        $detail" }
}
function Token($html) { if ($html -match 'name="__RequestVerificationToken" type="hidden" value="([^"]+)"') { $Matches[1] } else { throw 'no antiforgery token' } }
function UseJar($name) { $script:jar = Join-Path $PSScriptRoot "jar-$name.txt"; Remove-Item $script:jar -ErrorAction SilentlyContinue }
function Http([string[]]$curlArgs) {
    $out = (& curl.exe -sk -L -c $script:jar -b $script:jar -w "`n@@%{http_code} %{url_effective}" @curlArgs) -join "`n"
    $i = $out.LastIndexOf('@@'); $meta = $out.Substring($i + 2).Split(' ')
    [pscustomobject]@{ Content = $out.Substring(0, $i); StatusCode = [int]$meta[0]; Path = ([Uri]$meta[1]).AbsolutePath }
}
function Get($path) { Http @("$base$path") }
function Post($path, $form) { $a = @("$base$path"); foreach ($k in $form.Keys) { $a += @('--data-urlencode', "$k=$($form[$k])") }; Http $a }
function Db($sql, $params = @{}) {
    $cn = New-Object System.Data.SqlClient.SqlConnection 'Server=.;Database=Manishee00002;Integrated Security=True'; $cn.Open()
    $c = $cn.CreateCommand(); $c.CommandText = $sql
    foreach ($k in $params.Keys) { [void]$c.Parameters.AddWithValue($k, $params[$k]) }
    $a = New-Object System.Data.SqlClient.SqlDataAdapter($c); $t = New-Object System.Data.DataTable; [void]$a.Fill($t); $cn.Close(); ,$t
}
function Scalar($sql) { (Db $sql).Rows[0][0] }
function Login($user, $pw) { for ($try = 1; $try -le 3; $try++) { $r = Get '/Account/Login'; $res = Post '/Account/Login' @{ Company = 'Manishee00002'; UserName = $user; Password = $pw; __RequestVerificationToken = (Token $r.Content) }; if ($res.StatusCode -ne 429) { return $res }; Write-Host "      (login rate limit hit, waiting 61s)"; Start-Sleep -Seconds 61 }; $res }
function NewPw { -join ((48..57) + (65..90) + (97..122) | Get-Random -Count 16 | ForEach-Object { [char]$_ }) }
function Money($v) { ([double]$v).ToString('#,##0.00', [Globalization.CultureInfo]::InvariantCulture) }
function Html($s) { [Net.WebUtility]::HtmlEncode($s) }

$snapshotSql = @"
select (select count(*) from fl_data) d, (select checksum_agg(binary_checksum(*)) from fl_data) dc,
       (select count(*) from fl_header) h, (select checksum_agg(binary_checksum(*)) from fl_header) hc,
       (select checksum_agg(binary_checksum(*)) from fl_screendata) sc, (select checksum_agg(binary_checksum(*)) from fl_screenfooter) fc,
       (select count(*) from fl_customheader3000) ch, (select count(*) from fl_user) u, (select count(*) from fl_role) r
"@
$before = Db $snapshotSql
$cleanup = "delete from fl_logindetails where fuserid in (9097, 9098); delete from fl_user where fmasterid in (9097, 9098); delete from fl_role where froleid in (9097, 9098);"
Db $cleanup | Out-Null
$pwSales = NewPw; $pwNone = NewPw
Db "insert into fl_role(froleid,frolename,Rights,restricts) values(9097,'WebTest SalesViewer','Sales Invoice,view;',''),(9098,'WebTest NoSales','Bank Master,view;','')" | Out-Null
$insertUser = "insert into fl_user(fmasterid,fname,empid,pass,confirm_password,email,email_password,Mobile,Phone,Block_User,fcostcenter,Photo,Signatures,RoleId,fwarehouse) values(@id,@n,0,@p,@p,'','','','',0,0,0x,0x,@r,0)"
Db $insertUser @{ '@id' = 9097; '@n' = 'webtest_salesviewer'; '@p' = $pwSales; '@r' = 9097 } | Out-Null
Db $insertUser @{ '@id' = 9098; '@n' = 'webtest_nosales'; '@p' = $pwNone; '@r' = 9098 } | Out-Null

try {
    UseJar 'none'; $r = Login 'webtest_nosales' $pwNone
    Check 'no Sales menu without Sales Invoice,view' ($r.Content -notmatch '/SalesInvoice"')
    Check 'register refused without the right' ((Get '/SalesInvoice').StatusCode -eq 403)
    Check 'voucher view refused without the right' ((Get '/SalesInvoice/Details/56').StatusCode -eq 403)

    UseJar 'sales'; $r = Login 'webtest_salesviewer' $pwSales
    Check 'Sales menu with Sales Invoice link' ($r.Content -match 'href="/SalesInvoice"')

    # ---------------- register
    $year = [int](Scalar "select ffyear from fl_companydetails where fmasterid=1")
    $expected = Db "select d.fhid, d.fvoucherno, d.fsuspendflg from fl_data d where d.fvchindex=3000 and d.ffinid=$year and d.ffirstrowflag=0 and d.fsuspendflg<>2"
    $reg = Get '/SalesInvoice'
    $links = [regex]::Matches($reg.Content, 'href="/SalesInvoice/Details/(\d+)"') | ForEach-Object { [int]$_.Groups[1].Value }
    Check "register lists every invoice of the current year ($($expected.Rows.Count))" ($links.Count -eq $expected.Rows.Count -and $reg.Content -match "$($expected.Rows.Count) voucher\(s\)") "listed $($links.Count)"
    $yearName = [System.Net.WebUtility]::HtmlEncode([string](Scalar "select fname from fl_finacialyear where fmasterid = $year"))
    Check 'register shows the selected financial year (no year picker of its own)' ($reg.Content.Contains($yearName) -and $reg.Content -notmatch 'name="year"')
    $other = Scalar "select top 1 fmasterid from fl_finacialyear where fmasterid not in (0, $year)"
    if ($other) {
        $n = [int](Scalar "select count(*) from fl_data where fvchindex=3000 and ffinid=$other and ffirstrowflag=0 and fsuspendflg<>2")
        # The year is switched in the header (it stays selected), then switched back.
        Post '/Home/FinancialYear' @{ id = $other; returnUrl = '/SalesInvoice'; __RequestVerificationToken = (Token $reg.Content) } | Out-Null
        $o = Get '/SalesInvoice'
        Post '/Home/FinancialYear' @{ id = $year; returnUrl = '/SalesInvoice'; __RequestVerificationToken = (Token $o.Content) } | Out-Null
        $count = ([regex]::Matches($o.Content, 'href="/SalesInvoice/Details/\d+"')).Count
        Check "other financial year shows its own invoices ($n)" ($count -eq $n)
    }
    $one = $expected.Rows[0]
    $s = Get "/SalesInvoice?q=$([Uri]::EscapeDataString($one.fvoucherno))"
    Check 'search by voucher number' ($s.Content -match "Details/$($one.fhid)`"")
    $cust = Db "select top 1 c.fname, d.fhid from fl_data d join fl_customermaster c on c.fmasterid=d.fdebitacc where d.fvchindex=3000 and d.ffinid=$year and d.ffirstrowflag=0 and d.fsuspendflg<>2 and len(c.fname) > 3"
    if ($cust.Rows.Count) {
        $part = $cust.Rows[0].fname.Substring(1, 3)
        $s = Get "/SalesInvoice?q=$([Uri]::EscapeDataString($part))"
        Check 'search by customer name (contains)' ($s.Content -match "Details/$($cust.Rows[0].fhid)`"")
    }

    # ---------------- every voucher: page renders, net = stored footer net, no totals warning
    $all = Db "select h.hid, d.fvoucherno, d.fsuspendflg, f.fscreenvalue16 net from fl_header h join fl_data d on d.fhid=h.hid and d.ffirstrowflag=0 and d.fsuspendflg<>2 left join fl_screenfooter f on f.fscreenid=h.hid where h.vind=3000"
    $bad = @()
    foreach ($v in $all.Rows) {
        $p = Get "/SalesInvoice/Details/$($v.hid)"
        $netText = if ($v.net -is [DBNull]) { $null } else { Money $v.net }
        $ok = $p.StatusCode -eq 200 -and $p.Content -match [regex]::Escape((Html $v.fvoucherno)) -and $p.Content -notmatch 'does not equal the line totals'
        if ($netText) { $ok = $ok -and $p.Content -match "Net Amount</th><td class=`"text-end fw-bold`">$([regex]::Escape($netText))<" }
        if ($v.fsuspendflg -eq 3) { $ok = $ok -and $p.Content -match 'Imported voucher' }
        if (-not $ok) { $bad += "hid=$($v.hid) status=$($p.StatusCode)" }
    }
    Check "all $($all.Rows.Count) sales invoices render with the stored net and consistent totals" ($bad.Count -eq 0) ($bad -join ', ')

    # ---------------- one voucher in detail
    $hid = [int](Scalar "select top 1 d.fhid from fl_data d join fl_screendata s on s.fscreenid=d.fbid where d.fvchindex=3000 and s.fcgstper > 0 and d.fsuspendflg=0 order by d.fhid desc")
    $p = (Get "/SalesInvoice/Details/$hid").Content
    $lines = Db "select p.fname product, d.fqty, s.fcgstper, s.fcgstval, s.ftaxableval from fl_data d join fl_screendata s on s.fscreenid=d.fbid left join fl_productmaster p on p.fmasterid=d.fprodid where d.fhid=$hid and d.ffirstrowflag<>2 order by d.fseqid"
    $l = $lines.Rows[0]
    Check 'lines show product names from the product master' (@($lines.Rows | Where-Object { $p -notmatch [regex]::Escape((Html $_.product)) }).Count -eq 0)
    Check 'CGST column shows the rate and the amount' ($p -match ([regex]::Escape(([double]$l.fcgstper).ToString('0.##', [Globalization.CultureInfo]::InvariantCulture) + '%') + '\s*<div class="small text-muted">' + [regex]::Escape((Money $l.fcgstval))))
    Check 'Taxable Value column shows the stored taxable amount' ($p -match [regex]::Escape((Money $l.ftaxableval)))
    $cgstTotal = [double](Scalar "select sum(s.fcgstval) from fl_data d join fl_screendata s on s.fscreenid=d.fbid where d.fhid=$hid and d.ffirstrowflag<>2")
    Check 'totals breakdown shows the CGST total' ($p -match "CGST</th><td class=`"text-end`">$([regex]::Escape((Money $cgstTotal)))<")
    Check 'hidden header fields (cost center, warehouse per settings) are not shown' ($p -notmatch '>Cost Center<' -and $p -notmatch '>Warehouse<')
    Check 'previous/next navigation present' ($p -match 'Previous</a>' -or $p -match 'Next &rarr;</a>')

    $withCustom = Db "select top 1 fcustomid, convert(varchar(max), fcustom1) v from fl_customheader3000 where len(convert(varchar(max), fcustom1)) > 0 and fcustomid in (select fhid from fl_data where fvchindex=3000 and fsuspendflg<>2)"
    if ($withCustom.Rows.Count) {
        $p = (Get "/SalesInvoice/Details/$($withCustom.Rows[0].fcustomid)").Content
        Check 'custom header field shown with its configured label' ($p -match 'Delivery Note</dt>' -and $p -match [regex]::Escape((Html $withCustom.Rows[0].v.Trim())))
    }
    else { Check 'custom header fields: none stored in demo data (skipped)' $true }

    $purchase = Scalar "select top 1 hid from fl_header where vind=1"
    Check 'a voucher of another type is not served as a sales invoice' ((Get "/SalesInvoice/Details/$purchase").StatusCode -eq 404)
    Check 'unknown id -> 404' ((Get '/SalesInvoice/Details/999999').StatusCode -eq 404)
}
finally {
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col" } }
    Check 'voucher tables untouched (read-only), test users removed' $same
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
