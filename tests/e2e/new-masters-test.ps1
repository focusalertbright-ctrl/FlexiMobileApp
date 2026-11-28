$ErrorActionPreference = 'Stop'
$base = 'https://localhost:7228'
$pass = 0; $fail = 0
function Check($name, $cond) { if ($cond) { $script:pass++; "PASS  $name" } else { $script:fail++; "FAIL  $name" } }
function Token($html) { if ($html -match 'name="__RequestVerificationToken" type="hidden" value="([^"]+)"') { $Matches[1] } else { throw 'no antiforgery token' } }
function UseJar($name) { $script:jar = Join-Path $PSScriptRoot "jar-$name.txt"; Remove-Item $script:jar -ErrorAction SilentlyContinue }
function Http([string[]]$curlArgs) {
    $out = (& curl.exe -sk -L -c $script:jar -b $script:jar -w "`n@@%{http_code} %{url_effective}" @curlArgs) -join "`n"
    $i = $out.LastIndexOf('@@'); $meta = $out.Substring($i + 2).Split(' ')
    [pscustomobject]@{ Content = $out.Substring(0, $i); StatusCode = [int]$meta[0]; Path = ([Uri]$meta[1]).AbsolutePath }
}
function Get($path) { Http @("$base$path") }
function Post($path, $form) { $a = @("$base$path"); foreach ($k in $form.Keys) { $a += @('--data-urlencode', "$k=$($form[$k])") }; Http $a }
function Submit($formPath, $form, $postPath = $formPath) { $f = Get $formPath; $form['__RequestVerificationToken'] = (Token $f.Content); Post $postPath $form }
function Db($sql, $params = @{}) {
    $cn = New-Object System.Data.SqlClient.SqlConnection 'Server=.;Database=Manishee00002;Integrated Security=True'; $cn.Open()
    $c = $cn.CreateCommand(); $c.CommandText = $sql
    foreach ($k in $params.Keys) { [void]$c.Parameters.AddWithValue($k, $params[$k]) }
    $a = New-Object System.Data.SqlClient.SqlDataAdapter($c); $t = New-Object System.Data.DataTable; [void]$a.Fill($t); $cn.Close(); ,$t
}
function Scalar($sql) { (Db $sql).Rows[0][0] }
function Row($sql) { (Db $sql).Rows[0] }
function Login($user, $pw) { for ($try = 1; $try -le 3; $try++) { $r = Get '/Account/Login'; $res = Post '/Account/Login' @{ Company = 'Manishee00002'; UserName = $user; Password = $pw; __RequestVerificationToken = (Token $r.Content) }; if ($res.StatusCode -ne 429) { return $res }; Write-Host "      (login rate limit hit, waiting 61s)"; Start-Sleep -Seconds 61 }; $res }
function NewPw { -join ((48..57) + (65..90) + (97..122) | Get-Random -Count 16 | ForEach-Object { [char]$_ }) }

$fakeFbid = 900000002
$cleanup = @"
delete from fl_data where fbid = $fakeFbid;
delete from fl_sales where fname like 'WebTest%';
delete from fl_area where fname like 'WebTest%';
delete from fl_currency where currName like 'WebTest%';
delete from fl_taxmaster where fname like 'WebTest%';
delete from fl_logindetails where fuserid between 9011 and 9012;
delete from fl_user where fmasterid between 9011 and 9012;
delete from fl_role where froleid between 9011 and 9012;
"@
$snapshotSql = "select (select count(*) from fl_area) a, (select count(*) from fl_currency) c, (select count(*) from fl_sales) s, (select count(*) from fl_taxmaster) t, (select count(*) from fl_data) d, (select checksum_agg(binary_checksum(currid,currName,currCode,currSymbol,change,fAccDecimal,fconvrate)) from fl_currency) cc, (select checksum_agg(binary_checksum(*)) from fl_taxmaster) tc, (select checksum_agg(binary_checksum(*)) from fl_data) dc"
$before = Db $snapshotSql
Db $cleanup | Out-Null

$pwFull = NewPw; $pwLimited = NewPw
$all = ('Area Master','Currency Master','Sales Man Master','Tax Master' | ForEach-Object { "$_,add;$_,edit;$_,delete;" }) -join ''
Db "insert into fl_role(froleid,frolename,Rights,restricts) values(9011,'WebTest Full',@all,''),(9012,'WebTest TaxAdd','Tax Master,add;','')" @{ '@all' = $all } | Out-Null
$insertUser = "insert into fl_user(fmasterid,fname,empid,pass,confirm_password,email,email_password,Mobile,Phone,Block_User,fcostcenter,Photo,Signatures,RoleId,fwarehouse) values(@id,@n,0,@p,@p,'','','','',0,0,0x,0x,@r,0)"
Db $insertUser @{ '@id' = 9011; '@n' = 'webtest_full'; '@p' = $pwFull; '@r' = 9011 } | Out-Null
Db $insertUser @{ '@id' = 9012; '@n' = 'webtest_limited'; '@p' = $pwLimited; '@r' = 9012 } | Out-Null

try {
    UseJar 'full'
    Check 'full user signs in; menu lists the new masters' ((Login 'webtest_full' $pwFull).Content -match 'Sales Man Master' -and $true)

    # ---------------- Area
    Check 'Area list (empty table)' ((Get '/Area').Content -match 'No records yet')
    $r = Submit '/Area/Create' @{ Name = 'WebTest Area'; Pin = ' '; IsActive = 'true' }
    Check 'Area: blank pin -> Enter Pin' ($r.Content -match 'Enter Pin')
    $r = Submit '/Area/Create' @{ Name = 'WebTest Area'; Code = 'WTA'; PrintName = 'WT Area'; Address = "Line1`nLine2"; Pin = '600001'; IsActive = 'true' }
    $area = Row "select * from fl_area where fname='WebTest Area'"
    Check 'Area: create saved (user 9011, active)' ($r.Content -match 'Saved Successfully' -and $area.fpin -eq '600001' -and $area.fuser -eq 9011 -and $area.fstatus -eq 1)
    $aid = $area.fmasterid
    Check 'Area: duplicate code' ((Submit '/Area/Create' @{ Name = 'WebTest Area2'; Code = 'WTA'; Pin = '1'; IsActive = 'true' }).Content -match 'Duplicate Code Found')
    Db "update fl_area set fcreationdt='2020-01-02', fcreationtime='2020-01-02T03:04:05', fseqid=55 where fmasterid=$aid" | Out-Null
    $r = Submit "/Area/Edit/$aid" @{ Name = 'WebTest Area'; Code = 'WTA'; PrintName = 'WT Area'; Address = 'x'; Pin = '600002'; IsActive = 'true' }
    $area = Row "select * from fl_area where fmasterid=$aid"
    Check 'Area: edit keeps creation date/time and fseqid (desktop overwrites them)' ($r.Content -match 'Updated Successfully' -and $area.fpin -eq '600002' -and $area.fcreationdt.ToString('yyyy-MM-dd') -eq '2020-01-02' -and $area.fcreationtime.ToString('HH:mm:ss') -eq '03:04:05' -and $area.fseqid -eq 55)

    # ---------------- Sales Man (uses the test area)
    $stateId = Scalar "select top 1 Id from flview_statemastersearch where Id<>0 order by Name"
    $cityId = Scalar "select top 1 Id from flview_citymastersearch where Id<>0 order by Name"
    $r = Submit '/Salesman/Create' @{ Name = 'WebTest Salesman'; Mobile = '9876543210'; AreaId = '999999' }
    Check 'Salesman: forged area id rejected' ($r.Content -match 'Select Area')
    $r = Submit '/Salesman/Create' @{ Name = 'WebTest Salesman'; Mobile = '9876543210'; Email = 'a@b.c'; AreaId = $aid; CityId = $cityId; StateId = $stateId; CountryId = 1 }
    $sm = Row "select * from fl_sales where fname='WebTest Salesman'"
    Check 'Salesman: saves WITHOUT a code (desktop silently never saves)' ($r.Content -match 'Saved Successfully' -and $sm.fcode -eq '' -and $sm.farea -eq $aid -and $sm.fcity -eq $cityId)
    Check 'Salesman: dob/anniversary default to today' ($sm.fdob.Date -eq (Get-Date).Date)
    $sid = $sm.fmasterid
    Check 'Salesman: list shows mobile, no status column' (((Get '/Salesman').Content -match '<td>9876543210</td>') -and ((Get '/Salesman').Content -notmatch '<th>Status</th>'))
    Db "update fl_sales set fdob='1990-05-05', fannivarsary='2015-06-06' where fmasterid=$sid" | Out-Null
    $r = Submit "/Salesman/Edit/$sid" @{ Name = 'WebTest Salesman'; Code = 'WTS'; Mobile = '9000000000'; AreaId = $aid; CityId = 0; StateId = 0; CountryId = 0 }
    $sm = Row "select * from fl_sales where fmasterid=$sid"
    Check 'Salesman: edit keeps dob/anniversary (desktop resets to today)' ($r.Content -match 'Updated Successfully' -and $sm.fdob.ToString('yyyy-MM-dd') -eq '1990-05-05' -and $sm.fannivarsary.ToString('yyyy-MM-dd') -eq '2015-06-06' -and $sm.fmobile -eq '9000000000' -and $sm.fcity -eq 0)
    $r = Submit "/Salesman/Delete/$sid" @{}
    Check 'Salesman: delete' ($r.Content -match 'Deleted Successfully' -and (Scalar "select count(*) from fl_sales where fmasterid=$sid") -eq 0)
    $r = Submit "/Area/Delete/$aid" @{}
    Check 'Area: delete' ($r.Content -match 'Deleted Successfully' -and (Scalar "select count(*) from fl_area where fmasterid=$aid") -eq 0)

    # ---------------- Currency
    $r = Get '/Currency'
    Check 'Currency list shows INR, no status column' ($r.Content -match '<td>INR</td>' -and $r.Content -notmatch '<th>Status</th>')
    $r = Submit '/Currency/Create' @{ Name = 'INR'; AccDecimal = '2'; ConversionRate = '1' }
    Check 'Currency: duplicate name (SP uses @currid parameter)' ($r.Content -match 'Duplicate Name Found')
    $r = Submit '/Currency/Create' @{ Name = 'WebTest Currency'; ConversionRate = '1' }
    Check 'Currency: blank AccDecimal -> Enter AccDecimal' ($r.Content -match 'Enter AccDecimal')
    $r = Submit '/Currency/Create' @{ Name = 'WebTest Currency'; AccDecimal = '2'; ConversionRate = '0' }
    Check 'Currency: zero conversion rate rejected' ($r.Content -match 'greater than 0')
    $r = Submit '/Currency/Create' @{ Name = 'WebTest Currency'; Code = 'WTX'; Symbol = 'W$'; Change = 'Cent'; AccDecimal = '2'; ConversionRate = '83.25' }
    $cur = Row "select currid, currCode, change, fAccDecimal, fconvrate, datalength(currImage) img from fl_currency where currName='WebTest Currency'"
    Check 'Currency: create saved (rate 83.25, empty image like desktop)' ($r.Content -match 'Saved Successfully' -and $cur.fconvrate -eq 83.25 -and $cur.change -eq 'Cent' -and $cur.img -eq 0)
    $xid = $cur.currid
    Check 'Currency: duplicate code' ((Submit '/Currency/Create' @{ Name = 'WebTest Currency2'; Code = 'WTX'; AccDecimal = '2'; ConversionRate = '1' }).Content -match 'Duplicate Code Found')
    Db "update fl_currency set currImage = 0x89504E47 where currid=$xid" | Out-Null
    $r = Submit "/Currency/Edit/$xid" @{ Name = 'WebTest Currency'; Code = 'WTX'; Symbol = 'W$'; Change = 'Cent'; AccDecimal = '3'; ConversionRate = '84' }
    $cur = Row "select fAccDecimal, fconvrate, datalength(currImage) img from fl_currency where currid=$xid"
    Check 'Currency: edit saved, stored image kept' ($r.Content -match 'Updated Successfully' -and $cur.fAccDecimal -eq 3 -and $cur.fconvrate -eq 84 -and $cur.img -eq 4)
    $r = Submit "/Currency/Delete/$xid" @{}
    Check 'Currency: delete' ($r.Content -match 'Deleted Successfully' -and (Scalar "select count(*) from fl_currency where currid=$xid") -eq 0)

    # ---------------- Tax
    $r = Get '/Tax'
    Check 'Tax list shows seeded GST rows with type and rates' ($r.Content -match '<td>GST 18%</td>' -and $r.Content -match 'Taxable &#xB7; 9 / 9 / 18')
    $r = Submit '/Tax/Create' @{ Name = 'WebTest GST'; PrintName = 'WT'; TaxType = '0'; Cgst = '0'; Sgst = '9'; Igst = '18'; IsActive = 'true' }
    Check 'Tax: Taxable without CGST -> Please enter cgst' ($r.Content -match 'Please enter cgst')
    $r = Submit '/Tax/Create' @{ Name = 'WebTest GST'; PrintName = 'WT'; TaxType = '4'; Cgst = '9'; Sgst = '9'; Igst = '0'; IsActive = 'true' }
    Check 'Tax: RCM without IGST -> Please enter igst' ($r.Content -match 'Please enter igst')
    $r = Submit '/Tax/Create' @{ Name = 'WebTest GST'; PrintName = ''; TaxType = '0'; Cgst = '9'; Sgst = '9'; Igst = '18'; IsActive = 'true' }
    Check 'Tax: blank print description' ($r.Content -match 'Enter Print Description')
    $r = Submit '/Tax/Create' @{ Name = 'WebTest GST'; PrintName = 'WT'; TaxType = '7'; IsActive = 'true' }
    Check 'Tax: forged tax type rejected' ($r.Content -match 'Select Tax Type')
    $r = Submit '/Tax/Create' @{ Name = 'WebTest GST'; PrintName = 'WT'; TaxType = '0'; Cgst = '-9'; Sgst = '9'; Igst = '18'; IsActive = 'true' }
    Check 'Tax: negative rate rejected' ($r.Content -match 'between 0 and 100')
    $r = Submit '/Tax/Create' @{ Name = 'GST 18%'; PrintName = 'x'; TaxType = '2'; IsActive = 'true' }
    Check 'Tax: duplicate of seeded name' ($r.Content -match 'Duplicate Name Found')
    $r = Submit '/Tax/Create' @{ Name = 'WebTest Exempt'; PrintName = 'Exempt'; TaxType = '2'; IsActive = 'true' }
    $tx = Row "select * from fl_taxmaster where fname='WebTest Exempt'"
    Check 'Tax: Exempted with zero rates saves; hidden fields as desktop (voucher -1)' ($r.Content -match 'Saved Successfully' -and $tx.ftaxtype -eq 2 -and $tx.ftaxvoucher -eq -1 -and $tx.ftamilname -eq '' -and $tx.ftax10 -eq 0 -and $tx.fseqid -eq $tx.fmasterid)
    $r = Submit '/Tax/Create' @{ Name = 'WebTest GST'; Code = 'WTG'; PrintName = 'WebTest GST 2.5'; TaxType = '0'; Cgst = '1.25'; Sgst = '1.25'; Igst = '2.5'; Cess = '0.5'; IsActive = 'true' }
    $tx = Row "select * from fl_taxmaster where fname='WebTest GST'"
    Check 'Tax: Taxable 1.25/1.25/2.5 + cess saved' ($r.Content -match 'Saved Successfully' -and $tx.fCGST -eq 1.25 -and $tx.fIGST -eq 2.5 -and $tx.fCESS -eq 0.5)
    $tid = $tx.fmasterid
    Db "update fl_taxmaster set ftamilname='Tamil', ftax3=1.5, ftaxvoucher=2 where fmasterid=$tid" | Out-Null
    $r = Submit "/Tax/Edit/$tid" @{ Name = 'WebTest GST'; Code = 'WTG'; PrintName = 'WebTest GST 2.5'; TaxType = '0'; Cgst = '2.5'; Sgst = '2.5'; Igst = '5'; Cess = '0'; IsActive = 'false' }
    $tx = Row "select * from fl_taxmaster where fmasterid=$tid"
    Check 'Tax: edit saved; hidden Tamil name / tax3 / voucher preserved' ($r.Content -match 'Updated Successfully' -and $tx.fIGST -eq 5 -and $tx.fstatus -eq 0 -and $tx.ftamilname -eq 'Tamil' -and $tx.ftax3 -eq 1.5 -and $tx.ftaxvoucher -eq 2)
    Db "select top 1 * into #t from fl_data order by fbid; update #t set fbid = $fakeFbid, ftax = $tid; insert into fl_data select * from #t" | Out-Null
    $r = Submit "/Tax/Delete/$tid" @{}
    Check 'Tax: delete of tax used in transactions refused' ($r.Content -match 'used in transactions and cannot be deleted' -and (Scalar "select count(*) from fl_taxmaster where fmasterid=$tid") -eq 1)
    Db "delete from fl_data where fbid = $fakeFbid" | Out-Null
    Check 'Tax: delete once unused' ((Submit "/Tax/Delete/$tid" @{}).Content -match 'Deleted Successfully')

    # ---------------- Rights: only "Tax Master,add"
    UseJar 'limited'
    Login 'webtest_limited' $pwLimited | Out-Null
    $r = Get '/Tax'
    Check 'Limited: Tax shows New but no Edit/Delete' ($r.Content -match '>New</a>' -and $r.Content -notmatch '/Tax/Edit/')
    $r = Submit '/Area/Create' @{ Name = 'WebTest Area3'; Pin = '1'; IsActive = 'true' }
    Check 'Limited: Area create refused server-side' ($r.Content -match 'have rights to save this Name' -and (Scalar "select count(*) from fl_area where fname='WebTest Area3'") -eq 0)
    $exemptId = Scalar "select fmasterid from fl_taxmaster where fname='WebTest Exempt'"
    $r = Submit "/Tax/Edit/$exemptId" @{ Name = 'WebTest Exempt'; PrintName = 'Hacked'; TaxType = '2'; IsActive = 'true' }
    Check 'Limited: Tax edit refused server-side' ($r.Content -match 'have rights to edit this Name' -and (Scalar "select fprintname from fl_taxmaster where fmasterid=$exemptId") -eq 'Exempt')
}
finally {
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in 'a','c','s','t','d','cc','tc','dc') { if ($before.Rows[0][$col] -ne $after.Rows[0][$col]) { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'seed data identical after cleanup (counts + checksums incl. fl_data)' $same
    Remove-Item (Join-Path $PSScriptRoot 'jar-*.txt') -ErrorAction SilentlyContinue
}
"`n$pass passed, $fail failed"


