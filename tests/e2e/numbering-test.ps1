# Document numbers come from the financial year's FinancialYear Setting only (desktop NextGetVno, lflag 0):
# fvno = starting number, fprefix = prefix; next = highest number of that type/year with the prefix + 1.
# The web's suggestion is compared with the desktop's own SQL for every voucher type, then settings are changed
# temporarily (and restored) to show the number follows them.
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

# The desktop's next number, with its own SQL (ICommonFunctions.NextGetVno lflag 0 / GetPrefixMaxno / GetNextCode).
function DesktopNext([int]$vind, [int]$year) {
    $s = Db "select fvno, fprefix from fl_financialyearsetting where fvind = $vind and ffinid = $year"
    if ($s.Rows.Count -eq 0 -or "$($s.Rows[0].fvno)".Trim() -eq '') { return '' }
    $prefix = "$($s.Rows[0].fprefix)"
    if ($prefix -eq '') { $gp = "%[^0-9a-zA-Z `$@`$.`$-`$''''`$,]"; $like = 'not like' } else { $gp = $prefix.Replace("'", "''"); $like = 'like' }
    $max = Db "select Top 1 Max(fl_header.vno) as vno from fl_header inner join fl_data on fl_header.hid = fl_data.fhid where fl_data.fvchindex=$vind and fl_data.ffinid=$year and fl_header.vno $like '$gp%' group by fl_header.vno ORDER BY LEFT(fl_header.vno ,CASE PATINDEX('%[0-9]%',fl_header.vno) WHEN 0 THEN LEN(fl_header.vno) ELSE PATINDEX('%[0-9]%',fl_header.vno)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(fl_header.vno, CASE PATINDEX('%[0-9]%',fl_header.vno) WHEN 0 THEN LEN(fl_header.vno) ELSE PATINDEX('%[0-9]%',fl_header.vno) END,LEN(fl_header.vno)),50)desc"
    if ($max.Rows.Count -eq 0) { return "$($s.Rows[0].fvno)".Trim().ToUpperInvariant() }
    $vno = "$($max.Rows[0].vno)".ToUpperInvariant()
    if ($vno -match '^(.*?)(\d+)$') { $d = $Matches[2]; return $Matches[1] + ([long]$d + 1).ToString("D$($d.Length)") }
    return $vno + '1'
}
function Suggested($controller) {
    $r = Get "/$controller/Create"
    if ($r.Content -match 'name="Input\.Number"[^>]*value="([^"]*)"' -or $r.Content -match 'value="([^"]*)"[^>]*name="Input\.Number"') { [System.Net.WebUtility]::HtmlDecode($Matches[1]) } elseif ($r.Content -match '<input id="Input_Number" name="Input\.Number"(?![^>]*value=)') { '' } else { "<no field, status $($r.StatusCode)>" }
}

$types = @(
    @{ Vind = 3000; Controller = 'SalesInvoice'; Item = 'Sales Invoice' },
    @{ Vind = 1; Controller = 'PurchaseBill'; Item = 'Purchase Bill' },
    @{ Vind = 101; Controller = 'SalesReturn'; Item = 'Sales Return' },
    @{ Vind = 3101; Controller = 'PurchaseReturn'; Item = 'Purchase Return' },
    @{ Vind = 701; Controller = 'Receipt'; Item = 'Receipt' },
    @{ Vind = 3701; Controller = 'Payment'; Item = 'Payment' })
$year = [int](Scalar "select ffyear from fl_companydetails where fmasterid = 1")
$snapshotSql = @"
select (select checksum_agg(binary_checksum(*)) from fl_financialyearsetting where ffinid = $year and fvind in (3000, 3101)) fs,
(select count(*) from fl_user) u, (select count(*) from fl_role) r, (select count(*) from fl_header) h, (select count(*) from fl_data) d
"@
$cleanup = @"
delete from fl_logindetails where fuserid = 9141;
delete from fl_user where fmasterid = 9141;
delete from fl_role where froleid = 9141;
"@
Db $cleanup | Out-Null
$before = (Db $snapshotSql).Rows[0]
$saved = Db "select fmasterid, fvno, fprefix from fl_financialyearsetting where ffinid = $year and fvind in (3000, 3101)"

try {
    $pw = NewPw
    $rights = ($types | ForEach-Object { "$($_.Item),view;$($_.Item),add;" }) -join ''
    Db "insert into fl_role(froleid,frolename,Rights,restricts) values(9141, 'WebTest Numbering', @r, '')" @{ '@r' = $rights } | Out-Null
    Db "insert into fl_user(fmasterid,fname,empid,pass,confirm_password,email,email_password,Mobile,Phone,Block_User,fcostcenter,Photo,Signatures,RoleId,fwarehouse) values(9141,'webtest_numbering',0,@p,@p,'','','','',0,0,0x,0x,9141,0)" @{ '@p' = $pw } | Out-Null
    UseJar 'numbering'
    $login = Login 'webtest_numbering' $pw
    Check 'login' ($login.StatusCode -eq 302) $login.StatusCode

    foreach ($t in $types) {
        $want = DesktopNext $t.Vind $year
        $got = Suggested $t.Controller
        Check "$($t.Item): suggested number = desktop ($want)" ($got -eq $want) "web '$got'"
    }

    # The number follows the setting: switch Sales Invoice to the ST/ series (prefix 'ST/').
    Db "update fl_financialyearsetting set fvno = 'ST/1', fprefix = 'ST/' where fvind = 3000 and ffinid = $year" | Out-Null
    $want = DesktopNext 3000 $year
    Check "setting changed to ST/ series -> $want" ((Suggested 'SalesInvoice') -eq $want -and $want -like 'ST/*') "web '$(Suggested 'SalesInvoice')'"
    # A prefix with no vouchers yet starts at the starting number.
    Db "update fl_financialyearsetting set fvno = 'zz/26/001', fprefix = 'ZZ/26/' where fvind = 3000 and ffinid = $year" | Out-Null
    Check 'new series starts at the starting number (upper-cased)' ((Suggested 'SalesInvoice') -eq 'ZZ/26/001') "web '$(Suggested 'SalesInvoice')'"
    # No starting number for the year: no number suggested, and saving without one is refused.
    Db "update fl_financialyearsetting set fvno = '' where fvind = 3101 and ffinid = $year" | Out-Null
    $page = Get '/PurchaseReturn/Create'
    Check 'no starting number -> number left empty' ((Suggested 'PurchaseReturn') -eq '' -and $page.Content -match 'placeholder="Enter number"') "web '$(Suggested 'PurchaseReturn')'"
    foreach ($s in $saved.Rows) { Db "update fl_financialyearsetting set fvno = @v, fprefix = @p where fmasterid = @id" @{ '@v' = $s.fvno; '@p' = $s.fprefix; '@id' = $s.fmasterid } | Out-Null }

    # ---- no document number, no save
    $page = Get '/SalesInvoice/Create'
    $res = Post '/SalesInvoice/Create' @{ 'Input.Number' = ''; 'Input.SuggestedNumber' = (Suggested 'SalesInvoice'); 'Input.Date' = (Get-Date -Format 'yyyy-MM-dd'); __RequestVerificationToken = (Token $page.Content) }
    Check 'blank document number refused' ($res.StatusCode -eq 200 -and $res.Content -match 'Enter the [^<:]+\.' ) "status $($res.StatusCode)"
    Check '... and nothing saved' ([int](Scalar "select count(*) from fl_header where fuserid = 9141") -eq 0)

    # ---- financial year is the key: switch in the header, numbering / register follow, kept across sign-ins
    $other = Db "select top 1 fmasterid, fname from fl_finacialyear where fmasterid not in (0, $year) order by fstdate desc"
    if ($other.Rows.Count -gt 0) {
        $y2 = [int]$other.Rows[0].fmasterid; $y2Name = "$($other.Rows[0].fname)"
        $page = Get '/'
        Check 'header has the financial year picker' ($page.Content -match 'action="/Home/FinancialYear"' -and $page.Content.Contains([System.Net.WebUtility]::HtmlEncode($y2Name)))
        $sw = Post '/Home/FinancialYear' @{ id = $y2; returnUrl = '/SalesInvoice/Create'; __RequestVerificationToken = (Token $page.Content) }
        Check "switch to $y2Name returns to the page" ($sw.StatusCode -eq 302 -and $sw.Location -match '/SalesInvoice/Create$') "$($sw.StatusCode) $($sw.Location)"
        $want = DesktopNext 3000 $y2
        Check "Sales Invoice number from $y2Name setting ($(if ($want) { $want } else { 'none' }))" ((Suggested 'SalesInvoice') -eq $want) "web '$(Suggested 'SalesInvoice')'"
        $yEnd = ([datetime](Scalar "select fenddt from fl_finacialyear where fmasterid = $y2")).ToString('yyyy-MM-dd')
        Check "new voucher dated inside $y2Name ($yEnd)" ((Get '/SalesInvoice/Create').Content -match "name=`"Input\.Date`"[^>]*value=`"$yEnd`"|value=`"$yEnd`"[^>]*name=`"Input\.Date`"")
        $want = DesktopNext 1 $y2
        Check "Purchase Bill number from $y2Name setting ($(if ($want) { $want } else { 'none: left empty' }))" ((Suggested 'PurchaseBill') -eq $want) "web '$(Suggested 'PurchaseBill')'"
        $reg = Get '/SalesInvoice'
        Check 'register shows the selected year' ($reg.Content.Contains([System.Net.WebUtility]::HtmlEncode($y2Name)) -and $reg.Content -notmatch 'name="year"')
        $out = Post '/Account/Logout' @{ __RequestVerificationToken = (Token $reg.Content) }
        $login = Login 'webtest_numbering' $pw
        $page = Get '/'
        Check 'selected year kept after signing in again' ($page.Content -match ('FY\s*' + [regex]::Escape([System.Net.WebUtility]::HtmlEncode($y2Name))))
        $sw = Post '/Home/FinancialYear' @{ id = $year; returnUrl = '/'; __RequestVerificationToken = (Token $page.Content) }
        $want = DesktopNext 3000 $year
        Check "switch back: Sales Invoice number $want" ((Suggested 'SalesInvoice') -eq $want) "web '$(Suggested 'SalesInvoice')'"
        $bad = Post '/Home/FinancialYear' @{ id = 999999; returnUrl = '/'; __RequestVerificationToken = (Token (Get '/').Content) }
        Check 'unknown year refused' ($bad.StatusCode -eq 400) $bad.StatusCode
    }
}
finally {
    foreach ($s in $saved.Rows) { Db "update fl_financialyearsetting set fvno = @v, fprefix = @p where fmasterid = @id" @{ '@v' = $s.fvno; '@p' = $s.fprefix; '@id' = $s.fmasterid } | Out-Null }
    Db $cleanup | Out-Null
    $after = (Db $snapshotSql).Rows[0]
    $changed = @($before.Table.Columns | Where-Object { "$($before[$_.ColumnName])" -ne "$($after[$_.ColumnName])" } | ForEach-Object { $_.ColumnName })
    Check 'database restored (checksums)' ($changed.Count -eq 0) "changed: $($changed -join ', ')"
    Remove-Item (Join-Path $PSScriptRoot 'jar-numbering.txt') -ErrorAction SilentlyContinue
}
"`n$pass passed, $fail failed"
