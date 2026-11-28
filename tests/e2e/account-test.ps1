$ErrorActionPreference = 'Stop'
$base = 'https://localhost:7228'
$pass = 0; $fail = 0
function Check($name, $cond, $resp = $null) {
    if ($cond) { $script:pass++; "PASS  $name"; return }
    $script:fail++; "FAIL  $name"
    if ($resp) {
        $pattern = '(?s)class="(?:text-danger field-validation-error|alert alert-danger validation-summary-errors)"[^>]*>(.*?)</(?:span|div)>'
        foreach ($m in [regex]::Matches($resp.Content, $pattern)) { "        error: " + (($m.Groups[1].Value -replace '<[^>]+>', ' ' -replace '\s+', ' ').Trim()) }
        "        status: $($resp.StatusCode) $($resp.Path)"
    }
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
# multipart: $files = @{ Image1 = 'C:\path;type=image/png' }
function PostMultipart($path, $form, $files = @{}) {
    $a = @("$base$path")
    foreach ($k in $form.Keys) { $a += @('-F', "$k=$($form[$k])") }
    foreach ($k in $files.Keys) { $a += @('-F', "$k=@$($files[$k])") }
    Http $a
}
function Db($sql, $params = @{}) {
    $cs = if ($env:MANISHEE_TEST_DB) { $env:MANISHEE_TEST_DB } else { 'Server=.;Database=Manishee00002;Integrated Security=True' }
    $cn = New-Object System.Data.SqlClient.SqlConnection $cs; $cn.Open()
    $c = $cn.CreateCommand(); $c.CommandText = $sql
    foreach ($k in $params.Keys) { [void]$c.Parameters.AddWithValue($k, $params[$k]) }
    $a = New-Object System.Data.SqlClient.SqlDataAdapter($c); $t = New-Object System.Data.DataTable; [void]$a.Fill($t); $cn.Close(); ,$t
}
function Scalar($sql) { (Db $sql).Rows[0][0] }
function Row($sql) { (Db $sql).Rows[0] }
function Login($user, $pw) { for ($try = 1; $try -le 3; $try++) { $r = Get '/Account/Login'; $res = Post '/Account/Login' @{ Company = 'Manishee00002'; UserName = $user; Password = $pw; __RequestVerificationToken = (Token $r.Content) }; if ($res.StatusCode -ne 429) { return $res }; Write-Host "      (login rate limit hit, waiting 61s)"; Start-Sleep -Seconds 61 }; $res }
function NewPw { -join ((48..57) + (65..90) + (97..122) | Get-Random -Count 16 | ForEach-Object { [char]$_ }) }
function FormToken($path) { Token (Get $path).Content }

# Minimal Ship To record: a Customer-type account with everything the account rules require
$lk = Row "select (select top 1 Id from flview_citymastersearch where Id<>0 order by Name) city, (select top 1 Id from flview_statemastersearch where Id<>0 order by Name) state, (select top 1 Id from flview_countrymastersearch where Id<>0 order by Name) country, (select top 1 Id from flview_paymentterms where Id<>0 order by Name) term, (select top 1 mid from flview_accountmaster where GrpChk=0 and mid<>0 order by mid) cust, (select top 1 mid from flview_costcentermaster where GrpChk=0 and mid<>0 order by mid) cc, (select top 1 mid from flview_shiptomaster where GrpChk=0 and mid<>0 order by mid) st"
function RecordForm($parent, $name, $extra = @{}) {
    $f = [ordered]@{ 'Input.ParentId' = $parent; 'Input.IsGroup' = 'false'; 'Input.Name' = $name; 'Input.Code' = ''; 'Input.CountryCode' = '+91'; 'Input.Mobile' = '9800000001';
        'Input.Email' = 'st@example.com'; 'Input.Gstin' = '33abcde1234f1z5'; 'Input.Pan' = 'abcde1234f';
        'Input.AccountTypeId' = '7'; 'Input.TaxpayerId' = '1'; 'Input.BusinessTypeId' = '1';
        'Input.CreditLimit' = '5000'; 'Input.CreditDays' = '30'; 'Input.PaymentTermsId' = $lk.term; 'Input.CustomerId' = $lk.cust; 'Input.CostCenterId' = $lk.cc; 'Input.ShipToId' = $lk.st;
        'Input.CityId' = $lk.city; 'Input.StateId' = $lk.state; 'Input.CountryId' = $lk.country; 'Input.IsActive' = 'true';
        'Input.Custom[0]' = '' }  # the company's own slot-1 date field, posted like the browser does
    foreach ($k in $extra.Keys) { $f[$k] = $extra[$k] }
    $f
}

# --- test images
Add-Type -AssemblyName System.Drawing
$png = Join-Path $PSScriptRoot 'cc-test.png'; $jpg = Join-Path $PSScriptRoot 'cc-test.jpg'; $txt = Join-Path $PSScriptRoot 'cc-test.txt'; $big = Join-Path $PSScriptRoot 'cc-big.jpg'
$bmp = New-Object System.Drawing.Bitmap 8, 8; $bmp.SetPixel(1, 1, [System.Drawing.Color]::Red); $bmp.Save($png, [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Save($jpg, [System.Drawing.Imaging.ImageFormat]::Jpeg); $bmp.Dispose()
Set-Content $txt 'not an image' -Encoding ascii
$bigBytes = New-Object byte[] (2 * 1024 * 1024 + 10); $bigBytes[0] = 0xFF; $bigBytes[1] = 0xD8; [IO.File]::WriteAllBytes($big, $bigBytes)

$fakeFbid = 900000006
$snapshotSql = @"
select (select count(*) from fl_customermaster) m, (select checksum_agg(binary_checksum(*)) from fl_customermaster) mc,
 (select count(*) from fl_customerheader) h, (select checksum_agg(binary_checksum(*)) from fl_customerheader) hc,
 (select count(*) from fl_customermastercustom) c, (select checksum_agg(binary_checksum(*)) from fl_customermastercustom) cc,
 (select count(*) from fl_customermasterAttach) a, (select checksum_agg(binary_checksum(fattid, hashbytes('SHA2_256', cast(fimage1 as varbinary(max))), hashbytes('SHA2_256', cast(fimage5 as varbinary(max))))) from fl_customermasterAttach) ac,
 (select checksum_agg(binary_checksum(*)) from fl_customermastersettings) sc, (select count(*) from fl_customcombobox) cb,
 (select count(*) from fl_data) d, (select checksum_agg(binary_checksum(*)) from fl_data) dc
"@
$before = Db $snapshotSql
$settingsBackup = Db "select * into #keep from fl_customermastersettings; select fTitle, fmobileView, fpanView, fCodeView, fcustom2Text, fcustom2dtype, fcustom2View, fcustom3Text, fcustom3dtype, fcustom3View, fcustom4Text, fcustom4dtype, fcustom4View, fcustom5Text, fcustom5dtype, fcustom5View, fimage1Text, fimage1View, fimage2Text, fimage2View from fl_customermastersettings where fmasterid=0"
$sb = $settingsBackup.Rows[0]
$restoreSettings = "update fl_customermastersettings set fTitle=@t, fmobileView=@mv, fpanView=@pv, fCodeView=@cv, fcustom2Text=@c1, fcustom2dtype=@d1, fcustom2View=@v1, fcustom3Text=@c2, fcustom3dtype=@d2, fcustom3View=@v2, fcustom4Text=@c3, fcustom4dtype=@d3, fcustom4View=@v3, fcustom5Text=@c4, fcustom5dtype=@d4, fcustom5View=@v4, fimage1Text=@i1, fimage1View=@iv1, fimage2Text=@i2, fimage2View=@iv2 where fmasterid=0"
$restoreParams = @{ '@t' = $sb.fTitle; '@mv' = $sb.fmobileView; '@pv' = $sb.fpanView; '@cv' = $sb.fCodeView; '@c1' = $sb.fcustom2Text; '@d1' = $sb.fcustom2dtype; '@v1' = $sb.fcustom2View; '@c2' = $sb.fcustom3Text; '@d2' = $sb.fcustom3dtype; '@v2' = $sb.fcustom3View; '@c3' = $sb.fcustom4Text; '@d3' = $sb.fcustom4dtype; '@v3' = $sb.fcustom4View; '@c4' = $sb.fcustom5Text; '@d4' = $sb.fcustom5dtype; '@v4' = $sb.fcustom5View; '@i1' = $sb.fimage1Text; '@iv1' = $sb.fimage1View; '@i2' = $sb.fimage2Text; '@iv2' = $sb.fimage2View }

$cleanup = @"
delete from fl_data where fbid = $fakeFbid;
declare @ids table (id int); insert @ids select fmasterid from fl_customermaster where fname like 'WebTest%';
delete from fl_customermaster where fmasterid in (select id from @ids);
delete from fl_customermastercustom where fcustomid in (select id from @ids);
delete from fl_customerheader where fheaderid in (select id from @ids);
delete from fl_customermasterAttach where fattid in (select id from @ids);
;WITH s AS (SELECT fseqid, ROW_NUMBER() OVER (ORDER BY fseqid) AS rn FROM fl_customermaster WHERE fseqid >= 0 AND fmasterid <> 0) UPDATE s SET fseqid = rn;
delete from fl_customcombobox where fname like 'WebTest%';
delete from fl_logindetails where fuserid between 9061 and 9062;
delete from fl_user where fmasterid between 9061 and 9062;
delete from fl_role where froleid between 9061 and 9062;
"@
Db $cleanup | Out-Null
$pwFull = NewPw; $pwAdd = NewPw
Db "insert into fl_role(froleid,frolename,Rights,restricts) values(9061,'WebTest AC Full','Account Master,add;Account Master,edit;Account Master,delete;Account Master,addgrp;Account Master,delgrp;',''),(9062,'WebTest AC Add','Account Master,add;','')" | Out-Null
$insertUser = "insert into fl_user(fmasterid,fname,empid,pass,confirm_password,email,email_password,Mobile,Phone,Block_User,fcostcenter,Photo,Signatures,RoleId,fwarehouse) values(@id,@n,0,@p,@p,'','','','',0,0,0x,0x,@r,0)"
Db $insertUser @{ '@id' = 9061; '@n' = 'webtest_acfull'; '@p' = $pwFull; '@r' = 9061 } | Out-Null
Db $insertUser @{ '@id' = 9062; '@n' = 'webtest_acadd'; '@p' = $pwAdd; '@r' = 9062 } | Out-Null
$ph = 'E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855'
$phHash = '4D3BCA384AC6AF446FA6A0CD920F6DA7E380ABB7B01B96AC47A6EE8F35F6D14E'

try {
    UseJar 'ccfull'; Login 'webtest_acfull' $pwFull | Out-Null

    # ---------------- A. browse + groups + records (customization off)
    $r = Get '/AccountMaster'
    Check 'tree shows root group and existing record' ($r.Content -match 'CONTROL ACCOUNT' -and $r.Content -match 'Profit / Loss')
    $rootSeq = Scalar "select fseqid from fl_customermaster where fmasterid=1"
    $oldSeq2 = Scalar "select fseqid from fl_customermaster where fmasterid=2"
    $t = FormToken '/AccountMaster/Create?parent=1&group=true'
    $r = Post '/AccountMaster/Create' @{ 'Input.ParentId' = '1'; 'Input.IsGroup' = 'true'; 'Input.AccountTypeId' = '7'; 'Input.Name' = 'WebTest Group'; 'Input.Code' = 'WTG'; 'Input.IsActive' = 'true'; __RequestVerificationToken = $t }
    $g = Row "select m.*, h.fstatus, h.fuser hu from fl_customermaster m join fl_customerheader h on h.fheaderid=m.fmasterid where m.fname='WebTest Group'"
    Check 'group created: fIsGrp=1, parent 1, fGtype = parent account type, header user' ($r.Content -match 'Saved Successfully' -and $g.fIsGrp -eq 1 -and $g.fgrpid -eq 1 -and $g.fGtype -eq 3 -and $g.fAccounType -eq 7 -and $g.hu -eq 9061) $r
    $gid = $g.fmasterid
    Check 'sequence: group placed after its parent, later rows shifted' ($g.fseqid -eq $rootSeq + 1 -and (Scalar "select fseqid from fl_customermaster where fmasterid=2") -eq $oldSeq2 + 1)
    Check 'side rows created (custom + attach with desktop placeholder)' ((Scalar "select count(*) from fl_customermastercustom where fcustomid=$gid") -eq 1 -and (Scalar "select convert(varchar(64), hashbytes('SHA2_256', cast(fimage3 as varbinary(max))), 2) from fl_customermasterAttach where fattid=$gid") -eq $phHash)

    $t = FormToken "/AccountMaster/Create?parent=$gid"
    $f = RecordForm $gid 'WebTest AC' @{ 'Input.Code' = 'WTC1'; __RequestVerificationToken = $t }
    $r = Post '/AccountMaster/Create' $f
    $rec = Row "select * from fl_customermaster where fname='WebTest AC'"
    Check 'record created under group; GSTIN/PAN upper-cased; budget stored' ($r.Content -match 'Saved Successfully' -and $rec.fgrpid -eq $gid -and $rec.fIsGrp -eq 0 -and $rec.fGSTIN -eq '33ABCDE1234F1Z5' -and $rec.fpan -eq 'ABCDE1234F')
    $rid = $rec.fmasterid
    Check 'record placed right after its group' ($rec.fseqid -eq $g.fseqid + 1)
    $r = Get "/AccountMaster?group=$gid"
    Check 'group page lists the record, breadcrumb shows path' ($r.Content -match 'WebTest AC' -and $r.Content -match 'breadcrumb-item')

    $t = FormToken "/AccountMaster/Create?parent=$gid"
    Check 'duplicate name' ((Post '/AccountMaster/Create' (RecordForm $gid 'WebTest AC' @{ __RequestVerificationToken = $t })).Content -match 'Duplicate Name Found')
    $t = FormToken "/AccountMaster/Create?parent=$gid"
    Check 'duplicate code' ((Post '/AccountMaster/Create' (RecordForm $gid 'WebTest AC2' @{ 'Input.Code' = 'WTC1'; __RequestVerificationToken = $t })).Content -match 'Duplicate Code Found')
    $t = FormToken "/AccountMaster/Create?parent=$gid"
    Check 'parent must be a group (record id rejected)' ((Post '/AccountMaster/Create' (RecordForm $rid 'WebTest AC3' @{ __RequestVerificationToken = $t })).Content -match 'Select Group')

    # Edit keeps columns the form does not show (desktop resets several to 0 / now)
    Db "update fl_customermaster set fcreditlimit=777, freffername='Keep Me', fdob='1990-01-01' where fmasterid=$rid; update fl_customermastercustom set fcustom2='keep custom' where fcustomid=$rid" | Out-Null
    $t = FormToken "/AccountMaster/Edit/$rid"
    $r = Post "/AccountMaster/Edit/$rid" (RecordForm $gid 'WebTest AC Renamed' @{ 'Input.Code' = 'WTC1'; 'Input.Extra' = '99'; __RequestVerificationToken = $t })
    $rec = Row "select m.*, c.fcustom2 from fl_customermaster m join fl_customermastercustom c on c.fcustomid=m.fmasterid where m.fmasterid=$rid"
    Check 'edit saved; hidden columns + custom values (customization off) preserved' ($r.Content -match 'Updated Successfully' -and $rec.fname -eq 'WebTest AC Renamed' -and $rec.freffername -eq 'Keep Me' -and $rec.fdob.Year -eq 1990 -and $rec.fcustom2 -eq 'keep custom') $r

    $t = FormToken "/AccountMaster/Edit/$gid"
    $r = Post "/AccountMaster/Edit/$gid" @{ 'Input.ParentId' = $rid; 'Input.IsGroup' = 'false'; 'Input.Name' = 'WebTest Group'; 'Input.IsActive' = 'true'; __RequestVerificationToken = $t }
    Check 'group cannot move under its own child / into a record' ($r.Content -match 'Select Group' -and (Scalar "select fgrpid from fl_customermaster where fmasterid=$gid") -eq 1)
    Check 'empty attachment slot serves 404' ((Get "/AccountMaster/Image/$rid`?slot=1").StatusCode -eq 404)

    # ---------------- B. customization on: custom fields, field modes, attachments
    Db "insert fl_customcombobox(fmasterid,fseqid,fname,fview,fcolumnindex,fmasterindex,fother1,fother2,fother3) values (900001,1,'WebTest North','','4','1','','',''),(900002,2,'WebTest South','','4','1','','','')" | Out-Null
    Db "update fl_customermastersettings set fTitle='WebTest AC Title', fmobileView='Mandatory', fpanView='Hidden', fCodeView='ReadOnly', fcustom2Text='Region', fcustom2dtype='Text', fcustom2View='Mandatory', fcustom3Text='Rating', fcustom3dtype='Number', fcustom3View='Normal', fcustom4Text='Zone', fcustom4dtype='Combobox', fcustom4View='Normal', fcustom5Text='Start', fcustom5dtype='Date', fcustom5View='Normal', fimage1Text='Photo', fimage1View='Normal', fimage2Text='Doc', fimage2View='Mandatory' where fmasterid=0" | Out-Null
    $r = Get "/AccountMaster/Edit/$rid"
    Check 'form: Custom + Attachments tabs, PAN hidden, Code read-only, settings title on list' ($r.Content -match 'tab-custom' -and $r.Content -match 'tab-attach' -and $r.Content -notmatch 'name="Input.Pan"' -and $r.Content -match 'name="Input.Code"[^>]*readonly' -and (Get '/AccountMaster').Content -match 'WebTest AC Title')
    Check 'custom combobox lists configured options' ($r.Content -match 'WebTest North' -and $r.Content -match 'WebTest South')

    function EditForm($extra) { $t = FormToken "/AccountMaster/Edit/$rid"; $f = RecordForm $gid 'WebTest AC Renamed' @{ 'Input.Code' = 'HACKED'; 'Input.Pan' = 'HACKEDPAN1'; 'Input.Custom[1]' = 'North'; 'Input.Custom[2]' = '5'; 'Input.Custom[3]' = '900001'; 'Input.Custom[4]' = '2026-10-02'; __RequestVerificationToken = $t }; foreach ($k in $extra.Keys) { $f[$k] = $extra[$k] }; $f }
    $r = PostMultipart "/AccountMaster/Edit/$rid" (EditForm @{ 'Input.Custom[1]' = '' }) @{ Image2 = "$jpg;type=image/jpeg" }
    Check 'mandatory custom text -> Enter Region' ($r.Content -match 'Enter Region')
    $r = PostMultipart "/AccountMaster/Edit/$rid" (EditForm @{ 'Input.Mobile' = '' }) @{ Image2 = "$jpg;type=image/jpeg" }
    Check 'mandatory main field (setting) -> Enter Mobile' ($r.Content -match 'Enter Mobile')
    $r = PostMultipart "/AccountMaster/Edit/$rid" (EditForm @{ 'Input.Custom[2]' = 'abc' }) @{ Image2 = "$jpg;type=image/jpeg" }
    Check 'number custom field rejects text' ($r.Content -match 'Enter a valid Rating' -or $r.Content -match 'not valid')
    $r = PostMultipart "/AccountMaster/Edit/$rid" (EditForm @{ 'Input.Custom[3]' = '424242' }) @{ Image2 = "$jpg;type=image/jpeg" }
    Check 'combobox rejects unknown option' ($r.Content -match 'Select Zone')
    $r = PostMultipart "/AccountMaster/Edit/$rid" (EditForm @{})
    Check 'mandatory attachment -> Doc Attachment Mandatory' ($r.Content -match 'Doc Attachment Mandatory')
    $r = PostMultipart "/AccountMaster/Edit/$rid" (EditForm @{}) @{ Image2 = "$txt;type=image/jpeg" }
    Check 'non-image upload rejected' ($r.Content -match 'only JPG, PNG, GIF or BMP')
    $r = PostMultipart "/AccountMaster/Edit/$rid" (EditForm @{}) @{ Image2 = "$big;type=image/jpeg" }
    Check 'image over 2 MB rejected' ($r.Content -match '2 MB or smaller')
    Check 'nothing saved by the failed attempts' ((Scalar "select fcustom2 from fl_customermastercustom where fcustomid=$rid") -eq 'keep custom')

    $r = PostMultipart "/AccountMaster/Edit/$rid" (EditForm @{}) @{ Image1 = "$png;type=image/png"; Image2 = "$jpg;type=image/jpeg" }
    $rec = Row "select m.fcode, m.fpan, m.fmobile, c.fcustom2, c.fcustom3, c.fcustom4, c.fcustom5, c.fcustom6 from fl_customermaster m join fl_customermastercustom c on c.fcustomid=m.fmasterid where m.fmasterid=$rid"
    Check 'valid save: custom values stored in desktop formats' ($r.Content -match 'Updated Successfully' -and $rec.fcustom2 -eq 'North' -and $rec.fcustom3 -eq '5' -and $rec.fcustom4 -eq '900001' -and $rec.fcustom5 -eq '2026-10-2') $r
    Check 'read-only Code and hidden PAN ignored posted values' ($rec.fcode -eq 'WTC1' -and $rec.fpan -eq 'ABCDE1234F')
    $pngBytes = [IO.File]::ReadAllBytes($png)
    $stored = (Db "select cast(fimage1 as varbinary(max)) i from fl_customermasterAttach where fattid=$rid").Rows[0].i
    Check 'uploaded image stored byte-for-byte' ([Convert]::ToBase64String($stored) -eq [Convert]::ToBase64String($pngBytes))
    $img = & curl.exe -sk -b $script:jar -o NUL -w "%{http_code} %{content_type} %{size_download}" "$base/AccountMaster/Image/$rid`?slot=1"
    Check 'image endpoint serves it as PNG' ($img -eq "200 image/png $($pngBytes.Length)")
    $r = Get "/AccountMaster/Edit/$rid"
    Check 'edit form shows stored custom values (date as yyyy-MM-dd)' ($r.Content -match 'value="2026-10-02"' -and $r.Content -match '<option selected="selected" value="900001">|<option value="900001" selected')
    $r = PostMultipart "/AccountMaster/Edit/$rid" (EditForm @{ RemoveImage1 = 'true' })
    Check 'remove image writes the desktop placeholder back' ($r.Content -match 'Updated Successfully' -and (Scalar "select convert(varchar(64), hashbytes('SHA2_256', cast(fimage1 as varbinary(max))), 2) from fl_customermasterAttach where fattid=$rid") -eq $phHash -and (Scalar "select datalength(fimage2) from fl_customermasterAttach where fattid=$rid") -eq (Get-Item $jpg).Length)

    # Current desktop builds write a re-encoded placeholder (1686 bytes); copy one from a voucher attachment row.
    $newPh = "6C2CE7835BE5979DA04104675347D886F5A1E79E2766EB081CF17F82850B61DF"
    if ((Scalar "select count(*) from fl_attachheader where convert(varchar(64), hashbytes('SHA2_256', cast(fimage1 as varbinary(max))), 2) = '$newPh'") -gt 0) {
        Db "update fl_customermasterAttach set fimage1 = (select top 1 fimage1 from fl_attachheader where convert(varchar(64), hashbytes('SHA2_256', cast(fimage1 as varbinary(max))), 2) = '$newPh') where fattid=$rid" | Out-Null
        Check 'newer desktop placeholder is treated as no image' ((Get "/AccountMaster/Image/$rid`?slot=1").StatusCode -eq 404 -and (Get "/AccountMaster/Edit/$rid").Content -notmatch "/AccountMaster/Image/$rid\?slot=1")
    }
    else { Check 'newer desktop placeholder: no sample in this database (skipped)' $true }

    # ---------------- B2. account rules (Ship To / Account Master)
    $editPage = (Get "/AccountMaster/Edit/$rid").Content
    Check 'form posts every custom slot (hidden inputs for undefined ones) so list binding never breaks' ($editPage -match 'type="hidden" name="Input\.Custom\[9\]"' -and $editPage -match 'name="Input\.Custom\[0\]" type="date"')
    function TryCreate($extra) { $t = FormToken "/AccountMaster/Create?parent=$gid"; $f = RecordForm $gid 'WebTest AC Rule' $extra; $f['Input.Custom[1]'] = 'North'; $f['__RequestVerificationToken'] = $t; PostMultipart '/AccountMaster/Create' $f @{ Image2 = "$jpg;type=image/jpeg" } }
    Check 'account type required' ((TryCreate @{ 'Input.AccountTypeId' = '0' }).Content -match 'Select Account Type')
    Check 'taxpayer required' ((TryCreate @{ 'Input.TaxpayerId' = '0' }).Content -match 'Select Taxpayer')
    Check 'business type required' ((TryCreate @{ 'Input.BusinessTypeId' = '0' }).Content -match 'Select Business Type')
    Check 'customer without GSTIN -> Enter GSTIN' ((TryCreate @{ 'Input.Gstin' = '' }).Content -match 'Enter GSTIN')
    Check 'GSTIN not 15 chars -> Invalid GSTIN' ((TryCreate @{ 'Input.Gstin' = '33ABCDE1234F1Z' }).Content -match 'Invalid GSTIN')
    $r = TryCreate @{ 'Input.TaxpayerId' = '10'; 'Input.Gstin' = ''; 'Input.Pan' = '' }
    Check 'UIN holder without PAN -> Enter PAN' ($r.Content -match 'Enter PAN') $r
    Check 'customer without city -> Select City' ((TryCreate @{ 'Input.CityId' = '0' }).Content -match 'Select City')
    Check 'mobile without country code -> pair error' ((TryCreate @{ 'Input.CountryCode' = '' }).Content -match 'CountryCode Or Mobile No Must be Enter')
    Check 'phone without extn -> pair error' ((TryCreate @{ 'Input.Phone' = '2345678' }).Content -match 'Extn Or Phone No Must be Enter')
    $r = TryCreate @{ 'Input.AccountTypeId' = '4'; 'Input.PaymentTermsId' = '99999999' }
    Check 'bank account outside a bank group -> no Bank group check (stops at the later payment-terms rule)' ($r.Content -notmatch 'Select Bank Account Group' -and $r.Content -match 'Select Payment Terms') $r
        Check 'forged cost center id -> Select Cost Center' ((TryCreate @{ 'Input.CostCenterId' = '99999999' }).Content -match 'Select Cost Center')
    Check 'expense account under a balance-sheet group -> Group Type Mismatch' ((TryCreate @{ 'Input.AccountTypeId' = '14' }).Content -match 'Group Type Mismatch Cannot be Added')
    Check 'invalid email -> Invalid Email' ((TryCreate @{ 'Input.Email' = 'not-an-email' }).Content -match 'Invalid Email')
    function Selected($html, $id) { [regex]::Match([regex]::Match($html, "(?s)<select id=`"$id`".*?</select>").Value, '<option value="(\d+)" selected="selected"').Groups[1].Value }
    $nd = (Get '/AccountMaster/Create?parent=18').Content
    $debtorType = Scalar "select fAccounType from fl_customermaster where fmasterid=18"
    Check "new account under Sundry Debtors: its account type ($debtorType), Normal Tax Payer, B2B" ((Selected $nd 'Input_AccountTypeId') -eq "$debtorType" -and (Selected $nd 'Input_TaxpayerId') -eq '1' -and (Selected $nd 'Input_BusinessTypeId') -eq '1')
    $bar = [regex]::Match($nd, '(?s)<div class="voucher-titlebar.*?</div>\s*</div>').Value
    Check 'Save / Cancel in the title bar (submitting the form), none at the bottom' ($bar -match '<button type="submit" form="tree-form" class="btn btn-primary">Save</button>' -and $bar -match '>Cancel</a>' -and [regex]::Match($nd, '(?s)<form id="tree-form".*?</form>').Value -notmatch 'type="submit"' -and $nd -match '<form id="tree-form"')
    $creditorType = Scalar "select fAccounType from fl_customermaster where fmasterid=9"
    Check "new account under Sundry Creditors: its account type ($creditorType)" ((Selected (Get '/AccountMaster/Create?parent=9').Content 'Input_AccountTypeId') -eq "$creditorType")
    Check 'new group: the parent group''s account type' ((Selected (Get '/AccountMaster/Create?parent=24&group=true').Content 'Input_AccountTypeId') -eq "$(Scalar "select fAccounType from fl_customermaster where fmasterid=24")")
    Check 'new account form carries each group''s type for the group box (and the taxpayer -> business rule)' ($nd -match "id=`"group-account-types`">\{[^<]*`"18`":$debtorType" -and $nd -match 'Input_TaxpayerId')
    $debtors = Scalar "select count(*) from fl_customermaster where fgrpid=18"
    $r = Get '/AccountMaster?group=18'
    $pages = [Math]::Ceiling($debtors / 20)
    Check "Sundry Debtors ($debtors accounts) is paged 20 at a time" ($r.Content -match "1-20 of $debtors" -and $r.Content -match "Page 1 of $pages" -and ([regex]::Matches($r.Content, '<tr class=')).Count -eq 20)
    Check 'Previous disabled on page 1, Next goes to page 2 with the same rows per page' ($r.Content -match 'page-item disabled">\s*<a class="page-link"[^>]*>Previous' -and $r.Content -match 'href="/AccountMaster\?group=18&amp;field=Name&amp;size=20&amp;page=2">Next')
    $p2 = (Get '/AccountMaster?group=18&size=20&page=2').Content
    Check 'page 2: rows 21-40, Previous back to page 1' ($p2 -match "21-40 of $debtors" -and $p2 -match 'size=20&amp;page=1">Previous')
    Check "First / Last: disabled First on page 1, Last goes to page $pages" ($r.Content -match 'page-item disabled">\s*<a class="page-link"[^>]*page=1">First' -and $r.Content -match "size=20&amp;page=$pages`">Last" -and $p2 -match 'page-item ">\s*<a class="page-link"[^>]*page=1">First')
    $pl = (Get "/AccountMaster?group=18&size=20&page=$pages").Content
    $lastFirst = ($pages - 1) * 20 + 1
    Check "last page: rows $lastFirst-$debtors, Next and Last disabled" ($pl -match "$lastFirst-$debtors of $debtors" -and $pl -match 'page-item disabled">\s*<a class="page-link"[^>]*>Next' -and $pl -match 'page-item disabled">\s*<a class="page-link"[^>]*>Last')
    Check 'rows per page offered: 20 / 50 / 100' ($r.Content -match 'id="page-size"' -and $r.Content -match '<option value="20" selected="selected">20</option>' -and $r.Content -match '<option value="50">50</option>' -and $r.Content -match '<option value="100">100</option>')
    $r100 = (Get '/AccountMaster?group=18&size=100').Content
    $last = [Math]::Ceiling($debtors / 100)
    Check '100 rows per page: 1-100, and Next keeps size=100' ($r100 -match "1-100 of $debtors" -and ([regex]::Matches($r100, '<tr class=')).Count -eq 100 -and $r100 -match 'size=100&amp;page=2">Next')
    Check 'last page reachable' ((Get "/AccountMaster?group=18&size=100&page=$last").Content -match "Page $last of $last")
    Check 'a page past the end shows the last page' ((Get "/AccountMaster?group=18&size=100&page=9999").Content -match "Page $last of $last")
    Check 'an unknown rows-per-page value falls back to 20' ((Get '/AccountMaster?group=18&size=7').Content -match "1-20 of $debtors")
    Check 'nothing saved by rule failures' ((Scalar "select count(*) from fl_customermaster where fname='WebTest AC Rule'") -eq 0)
    $r = TryCreate @{ 'Input.Gstin' = 'hold' }
    $st = Row "select * from fl_customermaster where fname='WebTest AC Rule'"
    Check 'GSTIN "Hold" accepted; account fields stored' ($r.Content -match 'Saved Successfully' -and $st.fGSTIN -eq 'HOLD' -and $st.fAccounType -eq 7 -and $st.ftypeoftexpayer -eq 1 -and $st.fbusinesstype -eq 1 -and $st.fcreditlimit -eq 5000 -and $st.fcreditdays -eq 30 -and $st.fPayTerms -eq $lk.term -and $st.fcostcenter -eq $lk.cc -and $st.fshipto -eq $lk.st) $r
    # Employee-type (10) is not a party: no GSTIN/location needed and settings-Mandatory custom/attachments are not enforced (desktop gating)
    $t = FormToken "/AccountMaster/Create?parent=$gid"
    $f = RecordForm $gid 'WebTest AC Employee' @{ 'Input.AccountTypeId' = '10'; 'Input.Gstin' = ''; 'Input.CityId' = '0'; 'Input.StateId' = '0'; 'Input.CountryId' = '0'; __RequestVerificationToken = $t }
    $r = PostMultipart '/AccountMaster/Create' $f
    Check 'non-party type saves without GSTIN, city, mandatory custom field or attachment' ($r.Content -match 'Saved Successfully') $r
    $t = FormToken '/AccountMaster/Create?parent=1&group=true'
    Check 'group needs an account type' ((Post '/AccountMaster/Create' @{ 'Input.ParentId' = '1'; 'Input.IsGroup' = 'true'; 'Input.Name' = 'WebTest Group3'; 'Input.IsActive' = 'true'; __RequestVerificationToken = $t }).Content -match 'Select Account Type')

    # ---------------- C. delete rules
    $t = FormToken "/AccountMaster/Delete/$gid"
    $r = Post '/AccountMaster/Delete/1' @{ __RequestVerificationToken = $t }
    Check 'root / default group cannot be deleted' ($r.Content -match 'Default Account Cannot be Delete' -and (Scalar "select count(*) from fl_customermaster where fmasterid=1") -eq 1)
    Db "select top 1 * into #t from fl_data order by fbid; update #t set fbid = $fakeFbid, fdebitacc = $rid; insert into fl_data select * from #t" | Out-Null
    $t = FormToken "/AccountMaster/Delete/$rid"
    $r = Post "/AccountMaster/Delete/$rid" @{ __RequestVerificationToken = $t }
    Check 'record used in transactions: refused, nothing removed (transaction rolled back)' ($r.Content -match 'transactions tagged in' -and (Scalar "select count(*) from fl_customermaster where fmasterid=$rid") -eq 1 -and (Scalar "select count(*) from fl_customermastercustom where fcustomid=$rid") -eq 1)
    Db "delete from fl_data where fbid = $fakeFbid" | Out-Null
    $r = Get "/AccountMaster/Delete/$gid"
    Check 'group delete confirmation shows subtree size' ($r.Content -match 'everything in it \(4 items\)')
    $t = Token $r.Content
    $r = Post "/AccountMaster/Delete/$gid" @{ __RequestVerificationToken = $t }
    Check 'group delete removes group + children + side rows' ($r.Content -match 'Deleted Successfully' -and (Scalar "select count(*) from fl_customermaster where fmasterid in ($gid,$rid)") -eq 0 -and (Scalar "select count(*) from fl_customermasterAttach where fattid in ($gid,$rid)") -eq 0)
    Check 'sequence renumbered without gaps' ((Scalar "select count(*) from fl_customermaster where fmasterid<>0") -eq (Scalar "select max(fseqid) from fl_customermaster where fmasterid<>0"))

    # ---------------- D. rights: "Account Master,add" only
    UseJar 'ccadd'; Login 'webtest_acadd' $pwAdd | Out-Null
    $r = Get '/AccountMaster'
    Check 'add-only: New Account shown, no New Group / Edit / Delete' ($r.Content -match 'New Account' -and $r.Content -notmatch 'New Group' -and $r.Content -notmatch '/AccountMaster/Edit/')
    $t = FormToken '/AccountMaster/Create?parent=1&group=true'
    $r = Post '/AccountMaster/Create' @{ 'Input.ParentId' = '1'; 'Input.IsGroup' = 'true'; 'Input.AccountTypeId' = '7'; 'Input.Name' = 'WebTest Group2'; 'Input.IsActive' = 'true'; __RequestVerificationToken = $t }
    Check 'add-only: creating a group refused server-side' ($r.Content -match 'rights to add a group' -and (Scalar "select count(*) from fl_customermaster where fname='WebTest Group2'") -eq 0)
    $t = FormToken '/AccountMaster/Create?parent=1'
    $r = PostMultipart '/AccountMaster/Create' (RecordForm 1 'WebTest AC4' @{ 'Input.Custom[1]' = 'East'; __RequestVerificationToken = $t }) @{ Image2 = "$jpg;type=image/jpeg" }
    Check 'add-only: can add a record' ($r.Content -match 'Saved Successfully')
    $cc4 = Scalar "select fmasterid from fl_customermaster where fname='WebTest AC4'"
    $t = FormToken "/AccountMaster/Delete/$cc4"
    Check 'add-only: delete refused server-side' ((Post "/AccountMaster/Delete/$cc4" @{ __RequestVerificationToken = $t }).Content -match 'rights to delete this Name' -and (Scalar "select count(*) from fl_customermaster where fmasterid=$cc4") -eq 1)
}
finally {
    Db $restoreSettings $restoreParams | Out-Null
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'cost center tables, settings, combobox and fl_data identical after cleanup' $same
    Remove-Item (Join-Path $PSScriptRoot 'jar-*.txt'), $png, $jpg, $txt, $big -ErrorAction SilentlyContinue
}
"`n$pass passed, $fail failed"
