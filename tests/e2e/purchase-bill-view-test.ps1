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

$snapshotSql = @"
select (select count(*) from fl_data) d, (select checksum_agg(binary_checksum(*)) from fl_data) dc,
       (select count(*) from fl_header) h, (select checksum_agg(binary_checksum(*)) from fl_header) hc,
       (select count(*) from fl_user) u, (select count(*) from fl_role) r
"@
$before = Db $snapshotSql
$cleanup = "delete from fl_logindetails where fuserid in (9104, 9105); delete from fl_user where fmasterid in (9104, 9105); delete from fl_role where froleid in (9104, 9105);"
Db $cleanup | Out-Null
$pwBuyer = NewPw; $pwNone = NewPw
Db "insert into fl_role(froleid,frolename,Rights,restricts) values(9104,'WebTest PurchaseViewer','Purchase Bill,view;',''),(9105,'WebTest SalesOnly','Sales Invoice,view;','')" | Out-Null
$insertUser = "insert into fl_user(fmasterid,fname,empid,pass,confirm_password,email,email_password,Mobile,Phone,Block_User,fcostcenter,Photo,Signatures,RoleId,fwarehouse) values(@id,@n,0,@p,@p,'','','','',0,0,0x,0x,@r,0)"
Db $insertUser @{ '@id' = 9104; '@n' = 'webtest_purchaseviewer'; '@p' = $pwBuyer; '@r' = 9104 } | Out-Null
Db $insertUser @{ '@id' = 9105; '@n' = 'webtest_salesonly'; '@p' = $pwNone; '@r' = 9105 } | Out-Null

try {
    UseJar 'none'; $r = Login 'webtest_salesonly' $pwNone
    Check 'no Purchase menu without Purchase Bill,view' ($r.Content -notmatch '/PurchaseBill"')
    Check 'register refused without the right' ((Get '/PurchaseBill').StatusCode -eq 403)

    UseJar 'buyer'; $r = Login 'webtest_purchaseviewer' $pwBuyer
    Check 'Purchase menu with Purchase Bill link' ($r.Content -match 'href="/PurchaseBill"')
    $year = [int](Scalar "select ffyear from fl_companydetails where fmasterid=1")
    $expected = [int](Scalar "select count(*) from fl_data where fvchindex=1 and ffinid=$year and ffirstrowflag=0 and fsuspendflg<>2")
    $reg = Get '/PurchaseBill'
    $count = ([regex]::Matches($reg.Content, 'href="/PurchaseBill/Details/\d+"')).Count
    Check "register lists every purchase bill of the current year ($expected), Supplier column, no New for view-only" ($count -eq $expected -and $reg.Content -match '<th>Supplier</th>' -and $reg.Content -notmatch '/PurchaseBill/Create') "listed $count"

    $all = Db "select h.hid, d.fvoucherno, f.fscreenvalue16 net from fl_header h join fl_data d on d.fhid=h.hid and d.ffirstrowflag=0 and d.fsuspendflg<>2 left join fl_screenfooter f on f.fscreenid=h.hid where h.vind=1"
    $bad = @()
    foreach ($v in $all.Rows) {
        $p = Get "/PurchaseBill/Details/$($v.hid)"
        $ok = $p.StatusCode -eq 200 -and $p.Content -match 'Supplier</dt>' -and $p.Content -match '>Freight<' -and $p.Content -notmatch 'does not equal the line totals' -and $p.Content -match "Net Amount</th><td class=`"text-end fw-bold`">$([regex]::Escape((Money $v.net)))<"
        if (-not $ok) { $bad += "hid=$($v.hid) status=$($p.StatusCode)" }
    }
    Check "all $($all.Rows.Count) purchase bills render (supplier, Freight column, stored net, consistent totals)" ($bad.Count -eq 0) ($bad -join ', ')
    $sale = Scalar "select top 1 hid from fl_header where vind=3000"
    Check 'a sales invoice is not served as a purchase bill' ((Get "/PurchaseBill/Details/$sale").StatusCode -eq 404)
}
finally {
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col" } }
    Check 'voucher tables untouched, test users removed' $same
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
