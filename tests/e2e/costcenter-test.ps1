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
    $cn = New-Object System.Data.SqlClient.SqlConnection 'Server=.;Database=Manishee00002;Integrated Security=True'; $cn.Open()
    $c = $cn.CreateCommand(); $c.CommandText = $sql
    foreach ($k in $params.Keys) { [void]$c.Parameters.AddWithValue($k, $params[$k]) }
    $a = New-Object System.Data.SqlClient.SqlDataAdapter($c); $t = New-Object System.Data.DataTable; [void]$a.Fill($t); $cn.Close(); ,$t
}
function Scalar($sql) { (Db $sql).Rows[0][0] }
function Row($sql) { (Db $sql).Rows[0] }
function Login($user, $pw) { for ($try = 1; $try -le 3; $try++) { $r = Get '/Account/Login'; $res = Post '/Account/Login' @{ Company = 'Manishee00002'; UserName = $user; Password = $pw; __RequestVerificationToken = (Token $r.Content) }; if ($res.StatusCode -ne 429) { return $res }; Write-Host "      (login rate limit hit, waiting 61s)"; Start-Sleep -Seconds 61 }; $res }
function NewPw { -join ((48..57) + (65..90) + (97..122) | Get-Random -Count 16 | ForEach-Object { [char]$_ }) }
function FormToken($path) { Token (Get $path).Content }

# Minimal record form with every main field
function RecordForm($parent, $name, $extra = @{}) {
    $f = [ordered]@{ 'Input.ParentId' = $parent; 'Input.IsGroup' = 'false'; 'Input.Name' = $name; 'Input.Code' = ''; 'Input.Mobile' = '9800000001';
        'Input.Email' = 'cc@example.com'; 'Input.Gstin' = '33abcde1234f1z5'; 'Input.Pan' = 'abcde1234f'; 'Input.Extra' = '1234.5';
        'Input.CityId' = '0'; 'Input.StateId' = '0'; 'Input.CountryId' = '0'; 'Input.IsActive' = 'true' }
    foreach ($k in $extra.Keys) { $f[$k] = $extra[$k] }
    $f
}

# --- test images
Add-Type -AssemblyName System.Drawing
$png = Join-Path $PSScriptRoot 'cc-test.png'; $jpg = Join-Path $PSScriptRoot 'cc-test.jpg'; $txt = Join-Path $PSScriptRoot 'cc-test.txt'; $big = Join-Path $PSScriptRoot 'cc-big.jpg'
$bmp = New-Object System.Drawing.Bitmap 8, 8; $bmp.SetPixel(1, 1, [System.Drawing.Color]::Red); $bmp.Save($png, [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Save($jpg, [System.Drawing.Imaging.ImageFormat]::Jpeg); $bmp.Dispose()
Set-Content $txt 'not an image' -Encoding ascii
$bigBytes = New-Object byte[] (2 * 1024 * 1024 + 10); $bigBytes[0] = 0xFF; $bigBytes[1] = 0xD8; [IO.File]::WriteAllBytes($big, $bigBytes)

$fakeFbid = 900000003
$snapshotSql = @"
select (select count(*) from fl_costcentermaster) m, (select checksum_agg(binary_checksum(*)) from fl_costcentermaster) mc,
 (select count(*) from fl_costcenterheader) h, (select checksum_agg(binary_checksum(*)) from fl_costcenterheader) hc,
 (select count(*) from fl_costcentermastercustom) c, (select checksum_agg(binary_checksum(*)) from fl_costcentermastercustom) cc,
 (select count(*) from fl_costcentermasterAttach) a, (select checksum_agg(binary_checksum(fattid, hashbytes('SHA2_256', cast(fimage1 as varbinary(max))), hashbytes('SHA2_256', cast(fimage5 as varbinary(max))))) from fl_costcentermasterAttach) ac,
 (select checksum_agg(binary_checksum(*)) from fl_costcentermastersettings) sc, (select count(*) from fl_customcombobox) cb,
 (select count(*) from fl_data) d, (select checksum_agg(binary_checksum(*)) from fl_data) dc
"@
$before = Db $snapshotSql
$settingsBackup = Db "select * into #keep from fl_costcentermastersettings; select fTitle, fmobileView, fpanView, fCodeView, fcustom1Text, fcustom1dtype, fcustom1View, fcustom2Text, fcustom2dtype, fcustom2View, fcustom3Text, fcustom3dtype, fcustom3View, fcustom4Text, fcustom4dtype, fcustom4View, fimage1Text, fimage1View, fimage2Text, fimage2View from fl_costcentermastersettings where fmasterid=0"
$sb = $settingsBackup.Rows[0]
$restoreSettings = "update fl_costcentermastersettings set fTitle=@t, fmobileView=@mv, fpanView=@pv, fCodeView=@cv, fcustom1Text=@c1, fcustom1dtype=@d1, fcustom1View=@v1, fcustom2Text=@c2, fcustom2dtype=@d2, fcustom2View=@v2, fcustom3Text=@c3, fcustom3dtype=@d3, fcustom3View=@v3, fcustom4Text=@c4, fcustom4dtype=@d4, fcustom4View=@v4, fimage1Text=@i1, fimage1View=@iv1, fimage2Text=@i2, fimage2View=@iv2 where fmasterid=0"
$restoreParams = @{ '@t' = $sb.fTitle; '@mv' = $sb.fmobileView; '@pv' = $sb.fpanView; '@cv' = $sb.fCodeView; '@c1' = $sb.fcustom1Text; '@d1' = $sb.fcustom1dtype; '@v1' = $sb.fcustom1View; '@c2' = $sb.fcustom2Text; '@d2' = $sb.fcustom2dtype; '@v2' = $sb.fcustom2View; '@c3' = $sb.fcustom3Text; '@d3' = $sb.fcustom3dtype; '@v3' = $sb.fcustom3View; '@c4' = $sb.fcustom4Text; '@d4' = $sb.fcustom4dtype; '@v4' = $sb.fcustom4View; '@i1' = $sb.fimage1Text; '@iv1' = $sb.fimage1View; '@i2' = $sb.fimage2Text; '@iv2' = $sb.fimage2View }

$cleanup = @"
delete from fl_data where fbid = $fakeFbid;
declare @ids table (id int); insert @ids select fmasterid from fl_costcentermaster where fname like 'WebTest%';
delete from fl_costcentermaster where fmasterid in (select id from @ids);
delete from fl_costcentermastercustom where fcustomid in (select id from @ids);
delete from fl_costcenterheader where fheaderid in (select id from @ids);
delete from fl_costcentermasterAttach where fattid in (select id from @ids);
;WITH s AS (SELECT fseqid, ROW_NUMBER() OVER (ORDER BY fseqid) AS rn FROM fl_costcentermaster WHERE fseqid >= 0 AND fmasterid <> 0) UPDATE s SET fseqid = rn;
delete from fl_customcombobox where fname like 'WebTest%';
delete from fl_logindetails where fuserid between 9031 and 9032;
delete from fl_user where fmasterid between 9031 and 9032;
delete from fl_role where froleid between 9031 and 9032;
"@
Db $cleanup | Out-Null
$pwFull = NewPw; $pwAdd = NewPw
Db "insert into fl_role(froleid,frolename,Rights,restricts) values(9031,'WebTest CC Full','Costcenter Master,add;Costcenter Master,edit;Costcenter Master,delete;Costcenter Master,addgrp;Costcenter Master,delgrp;',''),(9032,'WebTest CC Add','Costcenter Master,add;','')" | Out-Null
$insertUser = "insert into fl_user(fmasterid,fname,empid,pass,confirm_password,email,email_password,Mobile,Phone,Block_User,fcostcenter,Photo,Signatures,RoleId,fwarehouse) values(@id,@n,0,@p,@p,'','','','',0,0,0x,0x,@r,0)"
Db $insertUser @{ '@id' = 9031; '@n' = 'webtest_ccfull'; '@p' = $pwFull; '@r' = 9031 } | Out-Null
Db $insertUser @{ '@id' = 9032; '@n' = 'webtest_ccadd'; '@p' = $pwAdd; '@r' = 9032 } | Out-Null
$ph = 'E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855'
$phHash = '4D3BCA384AC6AF446FA6A0CD920F6DA7E380ABB7B01B96AC47A6EE8F35F6D14E'

try {
    UseJar 'ccfull'; Login 'webtest_ccfull' $pwFull | Out-Null

    # ---------------- A. browse + groups + records (customization off)
    $r = Get '/CostCenter'
    Check 'tree shows root group and existing record' ($r.Content -match 'All Costcenter Master' -and $r.Content -match '<td>\s*1\s*</td>')
    $rootSeq = Scalar "select fseqid from fl_costcentermaster where fmasterid=1"
    $oldSeq2 = Scalar "select fseqid from fl_costcentermaster where fmasterid=2"
    $t = FormToken '/CostCenter/Create?parent=1&group=true'
    $r = Post '/CostCenter/Create' @{ 'Input.ParentId' = '1'; 'Input.IsGroup' = 'true'; 'Input.Name' = 'WebTest Group'; 'Input.Code' = 'WTG'; 'Input.IsActive' = 'true'; __RequestVerificationToken = $t }
    $g = Row "select m.*, h.fstatus, h.fuser hu from fl_costcentermaster m join fl_costcenterheader h on h.fheaderid=m.fmasterid where m.fname='WebTest Group'"
    Check 'group created: fIsGrp=1, parent 1, fGtype = parent account type, header user' ($r.Content -match 'Saved Successfully' -and $g.fIsGrp -eq 1 -and $g.fgrpid -eq 1 -and $g.fGtype -eq 3 -and $g.hu -eq 9031) $r
    $gid = $g.fmasterid
    Check 'sequence: group placed after its parent, later rows shifted' ($g.fseqid -eq $rootSeq + 1 -and (Scalar "select fseqid from fl_costcentermaster where fmasterid=2") -eq $oldSeq2 + 1)
    Check 'side rows created (custom + attach with desktop placeholder)' ((Scalar "select count(*) from fl_costcentermastercustom where fcustomid=$gid") -eq 1 -and (Scalar "select convert(varchar(64), hashbytes('SHA2_256', cast(fimage3 as varbinary(max))), 2) from fl_costcentermasterAttach where fattid=$gid") -eq $phHash)

    $t = FormToken "/CostCenter/Create?parent=$gid"
    $f = RecordForm $gid 'WebTest CC' @{ 'Input.Code' = 'WTC1'; __RequestVerificationToken = $t }
    $r = Post '/CostCenter/Create' $f
    $rec = Row "select * from fl_costcentermaster where fname='WebTest CC'"
    Check 'record created under group; GSTIN/PAN upper-cased; budget stored' ($r.Content -match 'Saved Successfully' -and $rec.fgrpid -eq $gid -and $rec.fIsGrp -eq 0 -and $rec.fGSTIN -eq '33ABCDE1234F1Z5' -and $rec.fpan -eq 'ABCDE1234F' -and $rec.fbudget -eq 1234.5)
    $rid = $rec.fmasterid
    Check 'record placed right after its group' ($rec.fseqid -eq $g.fseqid + 1)
    $r = Get "/CostCenter?group=$gid"
    Check 'group page lists the record, breadcrumb shows path' ($r.Content -match 'WebTest CC' -and $r.Content -match 'breadcrumb-item')

    $t = FormToken "/CostCenter/Create?parent=$gid"
    Check 'duplicate name' ((Post '/CostCenter/Create' (RecordForm $gid 'WebTest CC' @{ __RequestVerificationToken = $t })).Content -match 'Duplicate Name Found')
    $t = FormToken "/CostCenter/Create?parent=$gid"
    Check 'duplicate code' ((Post '/CostCenter/Create' (RecordForm $gid 'WebTest CC2' @{ 'Input.Code' = 'WTC1'; __RequestVerificationToken = $t })).Content -match 'Duplicate Code Found')
    $t = FormToken "/CostCenter/Create?parent=$gid"
    Check 'parent must be a group (record id rejected)' ((Post '/CostCenter/Create' (RecordForm $rid 'WebTest CC3' @{ __RequestVerificationToken = $t })).Content -match 'Select Group')

    # Edit keeps columns the form does not show (desktop resets several to 0 / now)
    Db "update fl_costcentermaster set fcreditlimit=777, freffername='Keep Me', fdob='1990-01-01' where fmasterid=$rid; update fl_costcentermastercustom set fcustom1='keep custom' where fcustomid=$rid" | Out-Null
    $t = FormToken "/CostCenter/Edit/$rid"
    $r = Post "/CostCenter/Edit/$rid" (RecordForm $gid 'WebTest CC Renamed' @{ 'Input.Code' = 'WTC1'; 'Input.Extra' = '99'; __RequestVerificationToken = $t })
    $rec = Row "select m.*, c.fcustom1 from fl_costcentermaster m join fl_costcentermastercustom c on c.fcustomid=m.fmasterid where m.fmasterid=$rid"
    Check 'edit saved; hidden columns + custom values (customization off) preserved' ($r.Content -match 'Updated Successfully' -and $rec.fname -eq 'WebTest CC Renamed' -and $rec.fbudget -eq 99 -and $rec.fcreditlimit -eq 777 -and $rec.freffername -eq 'Keep Me' -and $rec.fdob.Year -eq 1990 -and $rec.fcustom1 -eq 'keep custom') $r

    $t = FormToken "/CostCenter/Edit/$gid"
    $r = Post "/CostCenter/Edit/$gid" @{ 'Input.ParentId' = $rid; 'Input.IsGroup' = 'false'; 'Input.Name' = 'WebTest Group'; 'Input.IsActive' = 'true'; __RequestVerificationToken = $t }
    Check 'group cannot move under its own child / into a record' ($r.Content -match 'Select Group' -and (Scalar "select fgrpid from fl_costcentermaster where fmasterid=$gid") -eq 1)
    Check 'empty attachment slot serves 404' ((Get "/CostCenter/Image/$rid`?slot=1").StatusCode -eq 404)

    # ---------------- B. customization on: custom fields, field modes, attachments
    Db "insert fl_customcombobox(fmasterid,fseqid,fname,fview,fcolumnindex,fmasterindex,fother1,fother2,fother3) values (900001,1,'WebTest North','','3','1','','',''),(900002,2,'WebTest South','','3','1','','','')" | Out-Null
    Db "update fl_costcentermastersettings set fTitle='WebTest CC Title', fmobileView='Mandatory', fpanView='Hidden', fCodeView='ReadOnly', fcustom1Text='Region', fcustom1dtype='Text', fcustom1View='Mandatory', fcustom2Text='Rating', fcustom2dtype='Number', fcustom2View='Normal', fcustom3Text='Zone', fcustom3dtype='Combobox', fcustom3View='Normal', fcustom4Text='Start', fcustom4dtype='Date', fcustom4View='Normal', fimage1Text='Photo', fimage1View='Normal', fimage2Text='Doc', fimage2View='Mandatory' where fmasterid=0" | Out-Null
    $r = Get "/CostCenter/Edit/$rid"
    Check 'form: Custom + Attachments tabs, PAN hidden, Code read-only, settings title on list' ($r.Content -match 'tab-custom' -and $r.Content -match 'tab-attach' -and $r.Content -notmatch 'name="Input.Pan"' -and $r.Content -match 'name="Input.Code"[^>]*readonly' -and (Get '/CostCenter').Content -match 'WebTest CC Title')
    Check 'custom combobox lists configured options' ($r.Content -match 'WebTest North' -and $r.Content -match 'WebTest South')

    function EditForm($extra) { $t = FormToken "/CostCenter/Edit/$rid"; $f = RecordForm $gid 'WebTest CC Renamed' @{ 'Input.Code' = 'HACKED'; 'Input.Pan' = 'HACKEDPAN1'; 'Input.Custom[0]' = 'North'; 'Input.Custom[1]' = '5'; 'Input.Custom[2]' = '900001'; 'Input.Custom[3]' = '2026-10-02'; __RequestVerificationToken = $t }; foreach ($k in $extra.Keys) { $f[$k] = $extra[$k] }; $f }
    $r = PostMultipart "/CostCenter/Edit/$rid" (EditForm @{ 'Input.Custom[0]' = '' }) @{ Image2 = "$jpg;type=image/jpeg" }
    Check 'mandatory custom text -> Enter Region' ($r.Content -match 'Enter Region')
    $r = PostMultipart "/CostCenter/Edit/$rid" (EditForm @{ 'Input.Mobile' = '' }) @{ Image2 = "$jpg;type=image/jpeg" }
    Check 'mandatory main field (setting) -> Enter Mobile' ($r.Content -match 'Enter Mobile')
    $r = PostMultipart "/CostCenter/Edit/$rid" (EditForm @{ 'Input.Custom[1]' = 'abc' }) @{ Image2 = "$jpg;type=image/jpeg" }
    Check 'number custom field rejects text' ($r.Content -match 'Enter a valid Rating' -or $r.Content -match 'not valid')
    $r = PostMultipart "/CostCenter/Edit/$rid" (EditForm @{ 'Input.Custom[2]' = '424242' }) @{ Image2 = "$jpg;type=image/jpeg" }
    Check 'combobox rejects unknown option' ($r.Content -match 'Select Zone')
    $r = PostMultipart "/CostCenter/Edit/$rid" (EditForm @{})
    Check 'mandatory attachment -> Doc Attachment Mandatory' ($r.Content -match 'Doc Attachment Mandatory')
    $r = PostMultipart "/CostCenter/Edit/$rid" (EditForm @{}) @{ Image2 = "$txt;type=image/jpeg" }
    Check 'non-image upload rejected' ($r.Content -match 'only JPG, PNG, GIF or BMP')
    $r = PostMultipart "/CostCenter/Edit/$rid" (EditForm @{}) @{ Image2 = "$big;type=image/jpeg" }
    Check 'image over 2 MB rejected' ($r.Content -match '2 MB or smaller')
    Check 'nothing saved by the failed attempts' ((Scalar "select fcustom1 from fl_costcentermastercustom where fcustomid=$rid") -eq 'keep custom')

    $r = PostMultipart "/CostCenter/Edit/$rid" (EditForm @{}) @{ Image1 = "$png;type=image/png"; Image2 = "$jpg;type=image/jpeg" }
    $rec = Row "select m.fcode, m.fpan, m.fmobile, c.fcustom1, c.fcustom2, c.fcustom3, c.fcustom4, c.fcustom5 from fl_costcentermaster m join fl_costcentermastercustom c on c.fcustomid=m.fmasterid where m.fmasterid=$rid"
    Check 'valid save: custom values stored in desktop formats' ($r.Content -match 'Updated Successfully' -and $rec.fcustom1 -eq 'North' -and $rec.fcustom2 -eq '5' -and $rec.fcustom3 -eq '900001' -and $rec.fcustom4 -eq '2026-10-2') $r
    Check 'read-only Code and hidden PAN ignored posted values' ($rec.fcode -eq 'WTC1' -and $rec.fpan -eq 'ABCDE1234F')
    $pngBytes = [IO.File]::ReadAllBytes($png)
    $stored = (Db "select cast(fimage1 as varbinary(max)) i from fl_costcentermasterAttach where fattid=$rid").Rows[0].i
    Check 'uploaded image stored byte-for-byte' ([Convert]::ToBase64String($stored) -eq [Convert]::ToBase64String($pngBytes))
    $img = & curl.exe -sk -b $script:jar -o NUL -w "%{http_code} %{content_type} %{size_download}" "$base/CostCenter/Image/$rid`?slot=1"
    Check 'image endpoint serves it as PNG' ($img -eq "200 image/png $($pngBytes.Length)")
    $r = Get "/CostCenter/Edit/$rid"
    Check 'edit form shows stored custom values (date as yyyy-MM-dd)' ($r.Content -match 'value="2026-10-02"' -and $r.Content -match '<option selected="selected" value="900001">|<option value="900001" selected')
    $r = PostMultipart "/CostCenter/Edit/$rid" (EditForm @{ RemoveImage1 = 'true' })
    Check 'remove image writes the desktop placeholder back' ($r.Content -match 'Updated Successfully' -and (Scalar "select convert(varchar(64), hashbytes('SHA2_256', cast(fimage1 as varbinary(max))), 2) from fl_costcentermasterAttach where fattid=$rid") -eq $phHash -and (Scalar "select datalength(fimage2) from fl_costcentermasterAttach where fattid=$rid") -eq (Get-Item $jpg).Length)

    # Current desktop builds write a re-encoded placeholder (1686 bytes); copy one from a voucher attachment row.
    $newPh = "6C2CE7835BE5979DA04104675347D886F5A1E79E2766EB081CF17F82850B61DF"
    if ((Scalar "select count(*) from fl_attachheader where convert(varchar(64), hashbytes('SHA2_256', cast(fimage1 as varbinary(max))), 2) = '$newPh'") -gt 0) {
        Db "update fl_costcentermasterAttach set fimage1 = (select top 1 fimage1 from fl_attachheader where convert(varchar(64), hashbytes('SHA2_256', cast(fimage1 as varbinary(max))), 2) = '$newPh') where fattid=$rid" | Out-Null
        Check 'newer desktop placeholder is treated as no image' ((Get "/CostCenter/Image/$rid`?slot=1").StatusCode -eq 404 -and (Get "/CostCenter/Edit/$rid").Content -notmatch "/CostCenter/Image/$rid\?slot=1")
    }
    else { Check 'newer desktop placeholder: no sample in this database (skipped)' $true }

    # ---------------- C. delete rules
    $t = FormToken "/CostCenter/Delete/$gid"
    $r = Post '/CostCenter/Delete/1' @{ __RequestVerificationToken = $t }
    Check 'root / default group cannot be deleted' ($r.Content -match 'Default Account Cannot be Delete' -and (Scalar "select count(*) from fl_costcentermaster where fmasterid=1") -eq 1)
    Db "select top 1 * into #t from fl_data order by fbid; update #t set fbid = $fakeFbid, fcostcenter = $rid; insert into fl_data select * from #t" | Out-Null
    $t = FormToken "/CostCenter/Delete/$rid"
    $r = Post "/CostCenter/Delete/$rid" @{ __RequestVerificationToken = $t }
    Check 'record used in transactions: refused, nothing removed (transaction rolled back)' ($r.Content -match 'transactions tagged in' -and (Scalar "select count(*) from fl_costcentermaster where fmasterid=$rid") -eq 1 -and (Scalar "select count(*) from fl_costcentermastercustom where fcustomid=$rid") -eq 1)
    Db "delete from fl_data where fbid = $fakeFbid" | Out-Null
    $r = Get "/CostCenter/Delete/$gid"
    Check 'group delete confirmation shows subtree size' ($r.Content -match 'everything in it \(2 items\)')
    $t = Token $r.Content
    $r = Post "/CostCenter/Delete/$gid" @{ __RequestVerificationToken = $t }
    Check 'group delete removes group + children + side rows' ($r.Content -match 'Deleted Successfully' -and (Scalar "select count(*) from fl_costcentermaster where fmasterid in ($gid,$rid)") -eq 0 -and (Scalar "select count(*) from fl_costcentermasterAttach where fattid in ($gid,$rid)") -eq 0)
    Check 'sequence renumbered without gaps' ((Scalar "select count(*) from fl_costcentermaster where fmasterid<>0") -eq (Scalar "select max(fseqid) from fl_costcentermaster where fmasterid<>0"))

    # ---------------- D. rights: "Costcenter Master,add" only
    UseJar 'ccadd'; Login 'webtest_ccadd' $pwAdd | Out-Null
    $r = Get '/CostCenter'
    Check 'add-only: New Cost Center shown, no New Group / Edit / Delete' ($r.Content -match 'New Cost Center' -and $r.Content -notmatch 'New Group' -and $r.Content -notmatch '/CostCenter/Edit/')
    $t = FormToken '/CostCenter/Create?parent=1&group=true'
    $r = Post '/CostCenter/Create' @{ 'Input.ParentId' = '1'; 'Input.IsGroup' = 'true'; 'Input.Name' = 'WebTest Group2'; 'Input.IsActive' = 'true'; __RequestVerificationToken = $t }
    Check 'add-only: creating a group refused server-side' ($r.Content -match 'rights to add a group' -and (Scalar "select count(*) from fl_costcentermaster where fname='WebTest Group2'") -eq 0)
    $t = FormToken '/CostCenter/Create?parent=1'
    $r = PostMultipart '/CostCenter/Create' (RecordForm 1 'WebTest CC4' @{ 'Input.Custom[0]' = 'East'; __RequestVerificationToken = $t }) @{ Image2 = "$jpg;type=image/jpeg" }
    Check 'add-only: can add a record' ($r.Content -match 'Saved Successfully')
    $cc4 = Scalar "select fmasterid from fl_costcentermaster where fname='WebTest CC4'"
    $t = FormToken "/CostCenter/Delete/$cc4"
    Check 'add-only: delete refused server-side' ((Post "/CostCenter/Delete/$cc4" @{ __RequestVerificationToken = $t }).Content -match 'rights to delete this Name' -and (Scalar "select count(*) from fl_costcentermaster where fmasterid=$cc4") -eq 1)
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
