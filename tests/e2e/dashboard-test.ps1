# Home dashboard: login lands on Home/Index; users with fl_userdashboard.fdashboard = 1 get the desktop dashboard
# (charts, voucher statistics, reminders), others a welcome page; only the Administrator may change chart types.
$ErrorActionPreference = 'Stop'
$base = 'https://localhost:7228'
$pass = 0; $fail = 0
function Check($name, $cond, $detail = $null) {
    if ($cond) { $script:pass++; "ok   $name" } else { $script:fail++; "FAIL $name $(if ($detail) { "- $detail" })" }
}
function Token($html) { if ($html -match 'name="__RequestVerificationToken" type="hidden" value="([^"]+)"') { $Matches[1] } else { throw 'no antiforgery token' } }
function UseJar($name) { $script:jar = Join-Path $PSScriptRoot "jar-$name.txt"; Remove-Item $script:jar -ErrorAction SilentlyContinue }
function Http([string[]]$curlArgs) {
    $out = & curl.exe -s -k -b $script:jar -c $script:jar -w "`n%{http_code}|%{redirect_url}" @curlArgs
    $text = ($out -join "`n"); $i = $text.LastIndexOf("`n"); $meta = $text.Substring($i + 1).Split('|')
    [pscustomobject]@{ Content = $text.Substring(0, $i); StatusCode = [int]$meta[0]; Location = $meta[1] }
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

$snapshotSql = @"
select (select count(*) from fl_user) u, (select checksum_agg(binary_checksum(fmasterid, fname, RoleId)) from fl_user) uc,
(select count(*) from fl_role) r, (select checksum_agg(binary_checksum(*)) from fl_role) rc,
(select count(*) from fl_userdashboard) ud, (select checksum_agg(binary_checksum(*)) from fl_userdashboard) udc,
(select checksum_agg(binary_checksum(*)) from fl_chartsettings) cs
"@
$cleanup = @"
delete from fl_userdashboard where fuserid between 9131 and 9132;
delete from fl_logindetails where fuserid between 9131 and 9132;
delete from fl_user where fmasterid between 9131 and 9132;
delete from fl_role where froleid between 9131 and 9132;
"@
Db $cleanup | Out-Null
$before = (Db $snapshotSql).Rows[0]
$insertUser = "insert into fl_user(fmasterid,fname,empid,pass,confirm_password,email,email_password,Mobile,Phone,Block_User,fcostcenter,Photo,Signatures,RoleId,fwarehouse) values(@id,@n,0,@p,@p,'','','','',0,0,0x,0x,@r,0)"
function NewUser([int]$id, [string]$name, [string]$rights) {
    $p = NewPw
    Db "insert into fl_role(froleid,frolename,Rights,restricts) values(@id, @n, @r, '')" @{ '@id' = $id; '@n' = "WebTest $name"; '@r' = $rights } | Out-Null
    Db $insertUser @{ '@id' = $id; '@n' = "webtest_$($name.ToLowerInvariant())"; '@p' = $p; '@r' = $id } | Out-Null
    $p
}

try {
    $pwDash = NewUser 9131 'Dash' 'Sales Invoice,view;'
    Db "insert into fl_userdashboard(fuserid, fdashboard, fuserallow) values(9131, 1, 0)" | Out-Null
    $pwPlain = NewUser 9132 'NoDash' 'Sales Invoice,view;'

    UseJar 'dash'
    $login = Login 'webtest_dash' $pwDash
    Check 'login redirects to Home' ($login.StatusCode -eq 302 -and $login.Location -match '/(Home(/Index)?)?$') "$($login.StatusCode) $($login.Location)"
    $page = Get '/'
    Check 'dashboard renders' ($page.StatusCode -eq 200 -and $page.Content -match '<h1[^>]*>Dashboard</h1>') $page.StatusCode
    Check 'brand links to Home' ($page.Content -match 'class="navbar-brand"[^>]*href="/"')
    Check 'voucher statistics card' ($page.Content -match 'Voucher statistics')
    Check 'reminders card' ($page.Content -match 'Reminders')
    $sales = [int](Scalar "select count(*) from fl_data where fvchindex = 3000 and fsuspendflg = 0 and ffirstrowflag = 0 and ffinid = (select ffyear from fl_companydetails where fmasterid = 1)")
    if ($sales -gt 0) {
        Check 'statistics list Sales Invoice with approved count' ($page.Content -match "(?s)SalesInvoice[^>]*>[^<]*</a>\s*</td>\s*<td[^>]*>$sales</td>") "expected $sales"
    }
    $months = [int](Scalar "select count(distinct year(fdate) * 100 + month(fdate)) from fl_data where fvchindex in (3000, 1) and fsuspendflg = 0 and ffirstrowflag = 0 and ffinid = (select ffyear from fl_companydetails where fmasterid = 1)")
    if ($months -gt 0) {
        Check 'charts and Chart.js loaded' ($page.Content -match 'id="chart-sales"' -and $page.Content -match 'id="chart-salpur"' -and $page.Content -match 'chart\.umd\.min\.js')
        if ($page.Content -match '(?s)<script id="dashboard-data" type="application/json">(.*?)</script>') {
            $d = $Matches[1] | ConvertFrom-Json
            Check 'chart data has one label per month' (@($d.labels).Count -eq $months) "$(@($d.labels).Count) vs $months"
            Check 'chart types from fl_chartsettings' ($d.salesType -eq (Scalar "select rtrim(fcharttype) from fl_chartsettings where ftype = 1") -and $d.salesPurchaseType -eq (Scalar "select rtrim(fcharttype) from fl_chartsettings where ftype = 2"))
            $expected = [double](Scalar "select isnull(sum(f.fscreenvalue16), 0) from fl_data d join fl_screenfooter f on f.fscreenid = d.fhid where d.fvchindex = 3000 and d.fsuspendflg = 0 and d.ffirstrowflag = 0 and d.ffinid = (select ffyear from fl_companydetails where fmasterid = 1)")
            $sum = (@($d.sales) | Measure-Object -Sum).Sum
            Check 'sales total counts each invoice once' ([math]::Abs($sum - $expected) -lt 0.05) "$sum vs $expected"
        } else { Check 'chart data present' $false }
    }
    # Company logo in the header (Form1.pic_logo <- fl_companydetails.flogo).
    $logoLen = [int](Scalar "select isnull(datalength(flogo), 0) from fl_companydetails where fmasterid = 1")
    Check 'header shows company logo' ($page.Content -match 'class="manishee-logo[^"]*"' -and $page.Content -match 'src="/Home/Logo\?c=Manishee00002"')
    $logoFile = Join-Path $PSScriptRoot 'logo-download.bin'
    $hdr = & curl.exe -s -k -b $script:jar -o $logoFile -D - "$base/Home/Logo?c=Manishee00002"
    $status = [int](($hdr | Select-Object -First 1) -split ' ')[1]
    if ($logoLen -gt 0) {
        $bytes = [IO.File]::ReadAllBytes($logoFile)
        $dbHash = Scalar "select convert(varchar(64), hashbytes('SHA2_256', cast(flogo as varbinary(max))), 2) from fl_companydetails where fmasterid = 1"
        $webHash = -join ([Security.Cryptography.SHA256]::Create().ComputeHash($bytes) | ForEach-Object { $_.ToString('X2') })
        Check 'logo bytes match fl_companydetails.flogo' ($status -eq 200 -and $webHash -eq $dbHash) "status $status, $($bytes.Length) of $logoLen bytes"
        Check 'logo served as an image, cached privately' (($hdr -match '^Content-Type: image/') -and ($hdr -match '^Cache-Control: private'))
        $etag = ($hdr | Where-Object { $_ -match '^ETag:' }) -replace '^ETag:\s*', ''
        # Windows PowerShell 5.1 drops bare quotes in native arguments, so the ETag's quotes are escaped.
        $again = & curl.exe -s -k -b $script:jar -o NUL -w '%{http_code}' -H ("If-None-Match: " + ($etag.Trim() -replace '"', '\"')) "$base/Home/Logo?c=Manishee00002"
        Check 'logo revalidates with 304' ($etag -and $again -eq '304') "etag '$etag' -> $again"
    } else {
        Check 'no logo -> 404 (header hides it)' ($status -eq 404) $status
    }
    Remove-Item $logoFile -ErrorAction SilentlyContinue
    $anon = & curl.exe -s -k -o NUL -w '%{http_code}|%{redirect_url}' "$base/Home/Logo?c=Manishee00002"
    Check 'logo needs sign-in' ($anon -match '^302\|.*/Account/Login') $anon

    Check 'chart type selector hidden for non-admin' ($page.Content -notmatch 'name="chartType"')
    $tok = Token $page.Content
    $post = Post '/Home/ChartType' @{ chart = 1; chartType = 'Pie'; __RequestVerificationToken = $tok }
    Check 'non-admin chart type change refused' ($post.StatusCode -in 302, 403 -and $post.Location -notmatch '/Home') "$($post.StatusCode) $($post.Location)"
    Check 'chart settings unchanged' ((Db "select checksum_agg(binary_checksum(*)) c from fl_chartsettings").Rows[0].c -eq $before.cs)

    UseJar 'nodash'
    $login = Login 'webtest_nodash' $pwPlain
    Check 'login (no dashboard) redirects to Home' ($login.StatusCode -eq 302 -and $login.Location -match '/(Home(/Index)?)?$') "$($login.StatusCode) $($login.Location)"
    $page = Get '/'
    Check 'welcome page without dashboard' ($page.StatusCode -eq 200 -and $page.Content -match 'Welcome to Manishee' -and $page.Content -notmatch 'Voucher statistics')
}
finally {
    Db $cleanup | Out-Null
    $after = (Db $snapshotSql).Rows[0]
    $changed = @($before.Table.Columns | Where-Object { "$($before[$_.ColumnName])" -ne "$($after[$_.ColumnName])" } | ForEach-Object { $_.ColumnName })
    Check 'database restored (checksums)' ($changed.Count -eq 0) "changed: $($changed -join ', ')"
    Remove-Item (Join-Path $PSScriptRoot 'jar-dash.txt'), (Join-Path $PSScriptRoot 'jar-nodash.txt') -ErrorAction SilentlyContinue
}
"`n$pass passed, $fail failed"
