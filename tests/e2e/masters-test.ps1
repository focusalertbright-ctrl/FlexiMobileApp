$ErrorActionPreference = 'Stop'
$base = 'https://localhost:7228'
$pass = 0; $fail = 0
function Check($name, $cond) { if ($cond) { $script:pass++; "PASS  $name" } else { $script:fail++; "FAIL  $name" } }
function Token($html) { if ($html -match 'name="__RequestVerificationToken" type="hidden" value="([^"]+)"') { $Matches[1] } else { throw 'no antiforgery token' } }
function UseJar($name) { $script:jar = Join-Path $PSScriptRoot "jar-$name.txt" }
function Http([string[]]$curlArgs) {
    $out = (& curl.exe -sk -L -c $script:jar -b $script:jar -w "`n@@%{http_code} %{url_effective}" @curlArgs) -join "`n"
    $i = $out.LastIndexOf('@@'); $meta = $out.Substring($i + 2).Split(' ')
    [pscustomobject]@{ Content = $out.Substring(0, $i); StatusCode = [int]$meta[0]; Path = ([Uri]$meta[1]).AbsolutePath }
}
function Get($path) { Http @("$base$path") }
function Post($path, $form) { $a = @("$base$path"); foreach ($k in $form.Keys) { $a += @('--data-urlencode', "$k=$($form[$k])") }; Http $a }
# GET the form for its anti-forgery token, then POST it.
function Submit($formPath, $form, $postPath = $formPath) { $f = Get $formPath; $form['__RequestVerificationToken'] = (Token $f.Content); Post $postPath $form }
function Db($sql, $params = @{}) {
    $cn = New-Object System.Data.SqlClient.SqlConnection 'Server=.;Database=Manishee00002;Integrated Security=True'; $cn.Open()
    $c = $cn.CreateCommand(); $c.CommandText = $sql
    foreach ($k in $params.Keys) { [void]$c.Parameters.AddWithValue($k, $params[$k]) }
    $a = New-Object System.Data.SqlClient.SqlDataAdapter($c); $t = New-Object System.Data.DataTable; [void]$a.Fill($t); $cn.Close(); ,$t
}
function Scalar($sql) { (Db $sql).Rows[0][0] }
function Login($user, $pw) { for ($try = 1; $try -le 3; $try++) { $r = Get '/Account/Login'; $res = Post '/Account/Login' @{ Company = 'Manishee00002'; UserName = $user; Password = $pw; __RequestVerificationToken = (Token $r.Content) }; if ($res.StatusCode -ne 429) { return $res }; Write-Host "      (login rate limit hit, waiting 61s)"; Start-Sleep -Seconds 61 }; $res }
function NewPw { -join ((48..57) + (65..90) + (97..122) | Get-Random -Count 16 | ForEach-Object { [char]$_ }) }

$fakeFbid = 900000001
$cleanup = @"
delete from fl_data where fbid = $fakeFbid;
delete from fl_city where fname like 'WebTest%';
delete from fl_paymentterms where fname like 'WebTest%';
delete from fl_unitsmaster where fname like 'WebTest%';
delete from fl_bankmaster where fname like 'WebTest%';
delete from fl_logindetails where fuserid between 9001 and 9002;
delete from fl_user where fmasterid between 9001 and 9002;
delete from fl_role where froleid between 9001 and 9002;
"@
$before = Db "select (select count(*) from fl_city) c, (select count(*) from fl_paymentterms) p, (select count(*) from fl_unitsmaster) u, (select count(*) from fl_data) d, (select checksum_agg(binary_checksum(*)) from fl_city) cc, (select checksum_agg(binary_checksum(*)) from fl_paymentterms) pc, (select checksum_agg(binary_checksum(*)) from fl_unitsmaster) uc"
Db $cleanup | Out-Null

$pwFull = NewPw; $pwLimited = NewPw
$all = 'Bank Master,add;Bank Master,edit;Bank Master,delete;City Master,add;City Master,edit;City Master,delete;Payment Terms,add;Payment Terms,edit;Payment Terms,delete;Unit Master,add;Unit Master,edit;Unit Master,delete;'
Db "insert into fl_role(froleid,frolename,Rights,restricts) values(9001,'WebTest Full',@all,''),(9002,'WebTest CityAdd','City Master,add;','')" @{ '@all' = $all } | Out-Null
$insertUser = "insert into fl_user(fmasterid,fname,empid,pass,confirm_password,email,email_password,Mobile,Phone,Block_User,fcostcenter,Photo,Signatures,RoleId,fwarehouse) values(@id,@n,0,@p,@p,'','','','',0,0,0x,0x,@r,0)"
Db $insertUser @{ '@id' = 9001; '@n' = 'webtest_full'; '@p' = $pwFull; '@r' = 9001 } | Out-Null
Db $insertUser @{ '@id' = 9002; '@n' = 'webtest_limited'; '@p' = $pwLimited; '@r' = 9002 } | Out-Null

try {
    UseJar 'full'; Remove-Item $script:jar -ErrorAction SilentlyContinue
    Check 'full user signs in' ((Login 'webtest_full' $pwFull).Content -match 'Masters')

    # ---------------- City
    $r = Get '/City'
    Check 'City list shows seeded cities' ($r.Content -match '<td>Agra</td>' -and $r.Content -match '188 record')
    $stateId = Scalar "select top 1 Id from flview_statemastersearch where Id<>0 order by Name"
    $r = Get '/City/Create'
    Check 'City form: state/country dropdowns, country 1 preselected, Active ticked' ($r.Content -match 'name="StateId"' -and $r.Content -match '<option selected="selected" value="1">' -and $r.Content -match 'checked="checked"')
    $r = Submit '/City/Create' @{ Name = '  '; StateId = $stateId; CountryId = 1; IsActive = 'true' }
    Check 'City: blank name -> Enter City Name' ($r.Content -match 'Enter City Name')
    $r = Submit '/City/Create' @{ Name = 'WebTest City'; StateId = 0; CountryId = 1; IsActive = 'true' }
    Check 'City: no state -> Select State' ($r.Content -match 'Select State')
    $r = Submit '/City/Create' @{ Name = 'WebTest City'; StateId = 999999; CountryId = 1; IsActive = 'true' }
    Check 'City: forged state id rejected' ($r.Content -match 'Select State' -and (Scalar "select count(*) from fl_city where fname like 'WebTest%'") -eq 0)
    $r = Submit '/City/Create' @{ Name = 'WebTest City'; Code = '1'; StateId = $stateId; CountryId = 1; IsActive = 'true' }
    Check 'City: code of existing city -> Duplicate Code' ($r.Content -match 'Duplicate Code Found')
    $r = Submit '/City/Create' @{ Name = 'Agra'; StateId = $stateId; CountryId = 1; IsActive = 'true' }
    Check 'City: existing name -> Duplicate Name' ($r.Content -match 'Duplicate Name Found')
    $r = Submit '/City/Create' @{ Name = ' WebTest City '; Code = 'WTC1'; StateId = $stateId; CountryId = 1; IsActive = 'true' }
    Check 'City: create saved' ($r.Content -match 'Saved Successfully')
    $city = (Db "select * from fl_city where fname='WebTest City'").Rows
    Check 'City: DB row trimmed, active, user 9001, seq assigned' ($city.Count -eq 1 -and $city[0].fstatus -eq 1 -and $city[0].fuser -eq 9001 -and $city[0].fseqid -gt 0 -and $city[0].fstate -eq $stateId)
    $cid = $city[0].fmasterid; $seq = $city[0].fseqid
    # Unchecked checkbox posts only the hidden "false"
    $r = Submit "/City/Edit/$cid" @{ Name = 'WebTest City'; Code = 'WTC1'; StateId = $stateId; CountryId = 1; IsActive = 'false' }
    Check 'City: edit to inactive saved' ($r.Content -match 'Updated Successfully')
    $city = (Db "select * from fl_city where fmasterid=$cid").Rows
    Check 'City: fstatus 0 and fseqid preserved (desktop resets it to 0)' ($city[0].fstatus -eq 0 -and $city[0].fseqid -eq $seq)
    $r = Get '/City?field=Code&q=WTC'
    Check 'City: inactive city still listed (desktop hides it), code search works' ($r.Content -match '<td>WebTest City</td>' -and $r.Content -match 'Inactive' -and $r.Content -match '1 record')
    Check 'City: name search excludes non-matching' ((Get '/City?q=WebTest').Content -match '1 record')
    $r = Submit "/City/Delete/$cid" @{}
    Check 'City: delete' ($r.Content -match 'Deleted Successfully' -and (Scalar "select count(*) from fl_city where fmasterid=$cid") -eq 0)

    # ---------------- Payment Terms
    Check 'Payment Terms list shows seeded rows' ((Get '/PaymentTerms').Content -match '<td>15 Days</td>')
    $r = Submit '/PaymentTerms/Create' @{ Name = 'WebTest Term'; IsActive = 'true' }
    Check 'Terms: blank credit days -> Enter Credit Days' ($r.Content -match 'Enter Credit Days')
    $r = Submit '/PaymentTerms/Create' @{ Name = 'WebTest Term'; CreditDays = '-1'; IsActive = 'true' }
    Check 'Terms: negative credit days rejected' ($r.Content -match 'between 0 and 9999')
    $r = Submit '/PaymentTerms/Create' @{ Name = 'WebTest Term'; CreditDays = 'abc'; IsActive = 'true' }
    Check 'Terms: non-numeric credit days rejected, nothing saved' ($r.Content -match 'not valid' -and (Scalar "select count(*) from fl_paymentterms where fname like 'WebTest%'") -eq 0)
    $r = Submit '/PaymentTerms/Create' @{ Name = 'WebTest Term'; Code = 'WTT'; CreditDays = '45'; IsActive = 'true' }
    Check 'Terms: create saved' ($r.Content -match 'Saved Successfully')
    $term = (Db "select * from fl_paymentterms where fname='WebTest Term'").Rows
    Check 'Terms: DB credit days 45, discount/termtype 0' ($term[0].fcreditdays -eq 45 -and $term[0].fdiscount -eq 0 -and $term[0].ftermtype -eq 0)
    $tid = $term[0].fmasterid
    Db "update fl_paymentterms set fseqid = 77 where fmasterid = $tid" | Out-Null
    $r = Submit "/PaymentTerms/Edit/$tid" @{ Name = 'WebTest Term'; Code = 'WTT'; CreditDays = '60'; IsActive = 'true' }
    $term = (Db "select * from fl_paymentterms where fmasterid=$tid").Rows
    Check 'Terms: edit saved, fseqid preserved' ($r.Content -match 'Updated Successfully' -and $term[0].fcreditdays -eq 60 -and $term[0].fseqid -eq 77)
    # A transaction row referencing the term (copy of a real row, own fbid) -> delete must be refused
    Db "select top 1 * into #t from fl_data order by fbid; update #t set fbid = $fakeFbid, fpaymentterms = $tid; insert into fl_data select * from #t" | Out-Null
    $r = Submit "/PaymentTerms/Delete/$tid" @{}
    Check 'Terms: delete of term used in transactions refused with reason' ($r.Content -match 'used in transactions and cannot be deleted' -and (Scalar "select count(*) from fl_paymentterms where fmasterid=$tid") -eq 1)
    Db "delete from fl_data where fbid = $fakeFbid" | Out-Null
    $r = Submit "/PaymentTerms/Delete/$tid" @{}
    Check 'Terms: delete once unused' ($r.Content -match 'Deleted Successfully' -and (Scalar "select count(*) from fl_paymentterms where fmasterid=$tid") -eq 0)

    # ---------------- Units
    Check 'Units list shows seeded rows (incl. inactive)' ((Get '/Units').Content -match '<td>Bag</td>')
    $r = Submit '/Units/Create' @{ Name = 'WebTest Unit'; DecimalPoints = '7'; IsActive = 'true' }
    Check 'Units: decimal points 7 rejected' ($r.Content -match 'from 0 to 6')
    $r = Submit '/Units/Create' @{ Name = 'WebTest Unit'; Code = 'Bag'; DecimalPoints = '3'; IsActive = 'true' }
    Check 'Units: existing code -> Duplicate Code' ($r.Content -match 'Duplicate Code Found')
    $r = Submit '/Units/Create' @{ Name = 'WebTest Unit'; Code = 'WTU'; DecimalPoints = '3'; IsActive = 'true' }
    $unit = (Db "select * from fl_unitsmaster where fname='WebTest Unit'").Rows
    Check 'Units: create saved, dp 3, fseqid = id (SP rule)' ($r.Content -match 'Saved Successfully' -and $unit[0].fdecimalpoints -eq 3 -and $unit[0].fseqid -eq $unit[0].fmasterid)
    $uid = $unit[0].fmasterid
    $r = Submit "/Units/Edit/$uid" @{ Name = 'WebTest Unit'; Code = 'WTU'; DecimalPoints = '2'; IsActive = 'true' }
    $unit = (Db "select * from fl_unitsmaster where fmasterid=$uid").Rows
    Check 'Units: edit saved, fseqid preserved' ($r.Content -match 'Updated Successfully' -and $unit[0].fdecimalpoints -eq 2 -and $unit[0].fseqid -eq $uid)
    Check 'Units: edit of missing id is 404' ((Get '/Units/Edit/99999999').StatusCode -eq 404)
    $r = Submit "/Units/Delete/$uid" @{}
    Check 'Units: delete' ($r.Content -match 'Deleted Successfully')

    # ---------------- Bank Master regression (shared helpers + shared delete page)
    $r = Submit '/BankMaster/Create' @{ Name = 'WebTest Bank'; IfscCode = 'TEST0000001'; BankName = 'B'; BankBranch = 'Main' }
    $bid = Scalar "select fmasterid from fl_bankmaster where fname='WebTest Bank'"
    Check 'Bank: create still works' ($r.Content -match 'Saved Successfully')
    Check 'Bank: duplicate still caught' ((Submit '/BankMaster/Create' @{ Name = 'WebTest Bank'; IfscCode = 'X'; BankName = 'X'; BankBranch = 'X' }).Content -match 'Duplicate Name Found')
    Check 'Bank: shared delete page' ((Get "/BankMaster/Delete/$bid").Content -match 'Are you sure you want to delete Bank Master <strong>WebTest Bank')
    Check 'Bank: delete' ((Submit "/BankMaster/Delete/$bid" @{}).Content -match 'Deleted Successfully')

    # ---------------- Rights (user with only "City Master,add")
    $tid2 = $null
    Submit '/PaymentTerms/Create' @{ Name = 'WebTest Term2'; CreditDays = '5'; IsActive = 'true' } | Out-Null
    $tid2 = Scalar "select fmasterid from fl_paymentterms where fname='WebTest Term2'"
    UseJar 'limited'; Remove-Item $script:jar -ErrorAction SilentlyContinue
    Login 'webtest_limited' $pwLimited | Out-Null
    $r = Get '/City'
    Check 'Limited: City shows New but no Edit/Delete' ($r.Content -match '>New</a>' -and $r.Content -notmatch '/City/Edit/')
    $r = Get '/PaymentTerms'
    Check 'Limited: Payment Terms shows no New/Edit/Delete' ($r.Content -notmatch '>New</a>' -and $r.Content -notmatch '/PaymentTerms/Edit/')
    $r = Submit '/PaymentTerms/Create' @{ Name = 'WebTest Term3'; CreditDays = '5'; IsActive = 'true' }
    Check 'Limited: create payment term refused server-side' ($r.Content -match 'have rights to save this Name' -and (Scalar "select count(*) from fl_paymentterms where fname='WebTest Term3'") -eq 0)
    $r = Submit "/PaymentTerms/Delete/$tid2" @{}
    Check 'Limited: delete payment term refused server-side' ($r.Content -match 'have rights to delete this Name' -and (Scalar "select count(*) from fl_paymentterms where fmasterid=$tid2") -eq 1)
    $r = Submit '/City/Create' @{ Name = 'WebTest City2'; StateId = $stateId; CountryId = 1; IsActive = 'true' }
    Check 'Limited: can add a city' ($r.Content -match 'Saved Successfully')
}
finally {
    Db $cleanup | Out-Null
    $after = Db "select (select count(*) from fl_city) c, (select count(*) from fl_paymentterms) p, (select count(*) from fl_unitsmaster) u, (select count(*) from fl_data) d, (select checksum_agg(binary_checksum(*)) from fl_city) cc, (select checksum_agg(binary_checksum(*)) from fl_paymentterms) pc, (select checksum_agg(binary_checksum(*)) from fl_unitsmaster) uc"
    $same = $true; foreach ($col in 'c','p','u','d','cc','pc','uc') { if ($before.Rows[0][$col] -ne $after.Rows[0][$col]) { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'seed data byte-identical after cleanup (counts + checksums)' $same
    Remove-Item (Join-Path $PSScriptRoot 'jar-*.txt') -ErrorAction SilentlyContinue
}
"`n$pass passed, $fail failed"

