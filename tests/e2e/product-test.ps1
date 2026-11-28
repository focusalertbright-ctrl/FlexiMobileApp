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

$pk = Row "select (select top 1 Id from flview_productypesearch where Id<>0 order by Id) ptype, (select top 1 Id from flview_productcategorysearch where Id<>0 order by Id) cat, (select top 1 Id from flview_productvaluationmethodsearch where Id<>0 order by Id) val, (select top 1 Id from flview_productpricebook where Id<>0 order by Id) book, (select top 1 Id from flview_unitsmaster where Id<>0 order by Id) unit, (select top 1 Id from flview_unitsmaster where Id<>0 order by Id desc) unit2, (select top 1 Id from flview_taxmaster where Id<>0 order by Id) tax"
$rateDay = (Get-Date).AddDays(-1).ToString('yyyy-MM-dd')
# Minimal record form with every main field
function RecordForm($parent, $name, $extra = @{}) {
    $f = [ordered]@{ 'Input.ParentId' = $parent; 'Input.IsGroup' = 'false'; 'Input.Name' = $name; 'Input.Code' = ''; 'Input.Mobile' = '9800000001';
        'Input.Email' = 'cc@example.com'; 'Input.Gstin' = '33abcde1234f1z5'; 'Input.Pan' = 'abcde1234f'; 'Input.Extra' = '1234.5';
        'Input.CityId' = '0'; 'Input.StateId' = '0'; 'Input.CountryId' = '0'; 'Input.IsActive' = 'true'; 'Input.PrintName' = 'WebTest print'; 'Input.Product.ProductTypeId' = $pk.ptype; 'Input.Product.CategoryId' = $pk.cat; 'Input.Product.ValuationMethodId' = $pk.val; 'Input.Product.PriceBookId' = $pk.book; 'Input.Product.RateDate' = $rateDay; 'Input.Product.BaseUnitId' = $pk.unit; 'Input.Product.SellingRates[0]' = '100'; 'Input.Product.BuyingRates[0]' = '80' }
    foreach ($k in $extra.Keys) { $f[$k] = $extra[$k] }
    $f
}

# --- test images
Add-Type -AssemblyName System.Drawing
$png = Join-Path $PSScriptRoot 'cc-test.png'; $jpg = Join-Path $PSScriptRoot 'cc-test.jpg'; $txt = Join-Path $PSScriptRoot 'cc-test.txt'; $big = Join-Path $PSScriptRoot 'cc-big.jpg'
$bmp = New-Object System.Drawing.Bitmap 8, 8; $bmp.SetPixel(1, 1, [System.Drawing.Color]::Red); $bmp.Save($png, [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Save($jpg, [System.Drawing.Imaging.ImageFormat]::Jpeg); $bmp.Dispose()
Set-Content $txt 'not an image' -Encoding ascii
$bigBytes = New-Object byte[] (2 * 1024 * 1024 + 10); $bigBytes[0] = 0xFF; $bigBytes[1] = 0xD8; [IO.File]::WriteAllBytes($big, $bigBytes)

$fakeFbid = 900000007
$snapshotSql = @"
select (select count(*) from fl_productmaster) m, (select checksum_agg(binary_checksum(*)) from fl_productmaster) mc,
 (select count(*) from fl_productheader) h, (select checksum_agg(binary_checksum(*)) from fl_productheader) hc,
 (select count(*) from fl_productmastercustom) c, (select checksum_agg(binary_checksum(*)) from fl_productmastercustom) cc,
 (select count(*) from fl_productmasterAttach) a, (select checksum_agg(binary_checksum(fattid, hashbytes('SHA2_256', cast(fimage1 as varbinary(max))), hashbytes('SHA2_256', cast(fimage5 as varbinary(max))))) from fl_productmasterAttach) ac,
 (select checksum_agg(binary_checksum(*)) from fl_productmastersettings) sc, (select count(*) from fl_customcombobox) cb,
 (select count(*) from fl_ratemaster) rm, (select checksum_agg(binary_checksum(*)) from fl_ratemaster) rmc, (select count(*) from fl_unitconversion) uc, (select checksum_agg(binary_checksum(*)) from fl_unitconversion) ucc, (select count(*) from fl_data) d, (select checksum_agg(binary_checksum(*)) from fl_data) dc
"@
$before = Db $snapshotSql
$settingsBackup = Db "select * into #keep from fl_productmastersettings; select fTitle, fset3, fprintnameView, fpanView, fCodeView, fcustom1Text, fcustom1dtype, fcustom1View, fcustom2Text, fcustom2dtype, fcustom2View, fcustom3Text, fcustom3dtype, fcustom3View, fcustom4Text, fcustom4dtype, fcustom4View, fimage1Text, fimage1View, fimage2Text, fimage2View from fl_productmastersettings where fmasterid=0"
$sb = $settingsBackup.Rows[0]
$restoreSettings = "update fl_productmastersettings set fTitle=@t, fset3=@f3, fprintnameView=@mv, fpanView=@pv, fCodeView=@cv, fcustom1Text=@c1, fcustom1dtype=@d1, fcustom1View=@v1, fcustom2Text=@c2, fcustom2dtype=@d2, fcustom2View=@v2, fcustom3Text=@c3, fcustom3dtype=@d3, fcustom3View=@v3, fcustom4Text=@c4, fcustom4dtype=@d4, fcustom4View=@v4, fimage1Text=@i1, fimage1View=@iv1, fimage2Text=@i2, fimage2View=@iv2 where fmasterid=0"
$restoreParams = @{ '@t' = $sb.fTitle; '@f3' = $sb.fset3; '@mv' = $sb.fprintnameView; '@pv' = $sb.fpanView; '@cv' = $sb.fCodeView; '@c1' = $sb.fcustom1Text; '@d1' = $sb.fcustom1dtype; '@v1' = $sb.fcustom1View; '@c2' = $sb.fcustom2Text; '@d2' = $sb.fcustom2dtype; '@v2' = $sb.fcustom2View; '@c3' = $sb.fcustom3Text; '@d3' = $sb.fcustom3dtype; '@v3' = $sb.fcustom3View; '@c4' = $sb.fcustom4Text; '@d4' = $sb.fcustom4dtype; '@v4' = $sb.fcustom4View; '@i1' = $sb.fimage1Text; '@iv1' = $sb.fimage1View; '@i2' = $sb.fimage2Text; '@iv2' = $sb.fimage2View }

$cleanup = @"
delete from fl_data where fbid = $fakeFbid;
declare @ids table (id int); insert @ids select fmasterid from fl_productmaster where fname like 'WebTest%';
delete from fl_productmaster where fmasterid in (select id from @ids);
delete from fl_productmastercustom where fcustomid in (select id from @ids);
delete from fl_productheader where fheaderid in (select id from @ids);
delete from fl_productmasterAttach where fattid in (select id from @ids);
delete from fl_ratemaster where fprodid in (select id from @ids);
delete from fl_unitconversion where fproductid in (select id from @ids);
;WITH s AS (SELECT fseqid, ROW_NUMBER() OVER (ORDER BY fseqid) AS rn FROM fl_productmaster WHERE fseqid >= 0 AND fmasterid <> 0) UPDATE s SET fseqid = rn;
delete from fl_customcombobox where fname like 'WebTest%';
delete from fl_logindetails where fuserid between 9071 and 9072;
delete from fl_user where fmasterid between 9071 and 9072;
delete from fl_role where froleid between 9071 and 9072;
"@
Db $cleanup | Out-Null
$pwFull = NewPw; $pwAdd = NewPw
Db "insert into fl_role(froleid,frolename,Rights,restricts) values(9071,'WebTest PR Full','Product Master,add;Product Master,edit;Product Master,delete;Product Master,addgrp;Product Master,delgrp;',''),(9072,'WebTest PR Add','Product Master,add;','')" | Out-Null
$insertUser = "insert into fl_user(fmasterid,fname,empid,pass,confirm_password,email,email_password,Mobile,Phone,Block_User,fcostcenter,Photo,Signatures,RoleId,fwarehouse) values(@id,@n,0,@p,@p,'','','','',0,0,0x,0x,@r,0)"
Db $insertUser @{ '@id' = 9071; '@n' = 'webtest_prfull'; '@p' = $pwFull; '@r' = 9071 } | Out-Null
Db $insertUser @{ '@id' = 9072; '@n' = 'webtest_pradd'; '@p' = $pwAdd; '@r' = 9072 } | Out-Null
$ph = 'E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855'
$phHash = '4D3BCA384AC6AF446FA6A0CD920F6DA7E380ABB7B01B96AC47A6EE8F35F6D14E'

try {
    UseJar 'ccfull'; Login 'webtest_prfull' $pwFull | Out-Null

    # ---------------- A. browse + groups + records (customization off)
    $r = Get '/ProductMaster'
    Check 'tree shows root group and existing record' ($r.Content -match 'All Products' -and $r.Content -match 'COOLANT PUMP')
    $rootSeq = Scalar "select fseqid from fl_productmaster where fmasterid=1"
    $oldSeq2 = Scalar "select fseqid from fl_productmaster where fmasterid=2"
    $t = FormToken '/ProductMaster/Create?parent=1&group=true'
    $r = Post '/ProductMaster/Create' @{ 'Input.ParentId' = '1'; 'Input.IsGroup' = 'true'; 'Input.Name' = 'WebTest Group'; 'Input.Code' = 'WTG'; 'Input.IsActive' = 'true'; __RequestVerificationToken = $t }
    $g = Row "select m.*, h.fstatus, h.fuser hu from fl_productmaster m join fl_productheader h on h.fheaderid=m.fmasterid where m.fname='WebTest Group'"
    Check 'group created: fIsGrp=1, parent 1, fGtype = parent account type, header user' ($r.Content -match 'Saved Successfully' -and $g.fIsGrp -eq 1 -and $g.fgrpid -eq 1 -and $g.fGtype -eq 2 -and $g.hu -eq 9071) $r
    $gid = $g.fmasterid
    Check 'sequence: group placed after its parent, later rows shifted' ($g.fseqid -eq $rootSeq + 1 -and (Scalar "select fseqid from fl_productmaster where fmasterid=2") -eq $oldSeq2 + 1)
    Check 'side rows created (custom + attach with desktop placeholder)' ((Scalar "select count(*) from fl_productmastercustom where fcustomid=$gid") -eq 1 -and (Scalar "select convert(varchar(64), hashbytes('SHA2_256', cast(fimage3 as varbinary(max))), 2) from fl_productmasterAttach where fattid=$gid") -eq $phHash)

    $t = FormToken "/ProductMaster/Create?parent=$gid"
    $f = RecordForm $gid 'WebTest PR' @{ 'Input.Code' = 'WTC1'; __RequestVerificationToken = $t }
    $r = Post '/ProductMaster/Create' $f
    $rec = Row "select * from fl_productmaster where fname='WebTest PR'"
    Check 'record created under group with product type' ($r.Content -match 'Saved Successfully' -and $rec.fgrpid -eq $gid -and $rec.fIsGrp -eq 0 -and $rec.fprintname -eq 'WebTest print' -and $rec.fAccounType -eq $pk.ptype -and $rec.fpricebookid -eq 0)
    $rid = $rec.fmasterid
    Check 'record placed right after its group' ($rec.fseqid -eq $g.fseqid + 1)
    $r = Get "/ProductMaster?group=$gid"
    Check 'group page lists the record, breadcrumb shows path' ($r.Content -match 'WebTest PR' -and $r.Content -match 'breadcrumb-item')

    $t = FormToken "/ProductMaster/Create?parent=$gid"
    Check 'duplicate name' ((Post '/ProductMaster/Create' (RecordForm $gid 'WebTest PR' @{ __RequestVerificationToken = $t })).Content -match 'Duplicate Name Found')
    $t = FormToken "/ProductMaster/Create?parent=$gid"
    Check 'duplicate code' ((Post '/ProductMaster/Create' (RecordForm $gid 'WebTest PR2' @{ 'Input.Code' = 'WTC1'; __RequestVerificationToken = $t })).Content -match 'Duplicate Code Found')
    $t = FormToken "/ProductMaster/Create?parent=$gid"
    Check 'parent must be a group (record id rejected)' ((Post '/ProductMaster/Create' (RecordForm $rid 'WebTest PR3' @{ __RequestVerificationToken = $t })).Content -match 'Select Group')

    # Edit keeps columns the form does not show (desktop resets several to 0 / now)
    Db "update fl_productmaster set fsafe1=7, fIndication='Keep Me', fIsReturnAllow=1 where fmasterid=$rid; update fl_productmastercustom set fcustom1='keep custom' where fcustomid=$rid" | Out-Null
    $t = FormToken "/ProductMaster/Edit/$rid"
    $r = Post "/ProductMaster/Edit/$rid" (RecordForm $gid 'WebTest PR Renamed' @{ 'Input.Code' = 'WTC1'; 'Input.Extra' = '99'; __RequestVerificationToken = $t })
    $rec = Row "select m.*, c.fcustom1 from fl_productmaster m join fl_productmastercustom c on c.fcustomid=m.fmasterid where m.fmasterid=$rid"
    Check 'edit saved; hidden columns + custom values (customization off) preserved' ($r.Content -match 'Updated Successfully' -and $rec.fname -eq 'WebTest PR Renamed' -and $rec.fsafe1 -eq 7 -and $rec.fIndication -eq 'Keep Me' -and $rec.fIsReturnAllow -eq 1 -and $rec.fcustom1 -eq 'keep custom') $r

    $t = FormToken "/ProductMaster/Edit/$gid"
    $r = Post "/ProductMaster/Edit/$gid" @{ 'Input.ParentId' = $rid; 'Input.IsGroup' = 'false'; 'Input.Name' = 'WebTest Group'; 'Input.IsActive' = 'true'; __RequestVerificationToken = $t }
    Check 'group cannot move under its own child / into a record' ($r.Content -match 'Select Group' -and (Scalar "select fgrpid from fl_productmaster where fmasterid=$gid") -eq 1)
    Check 'empty attachment slot serves 404' ((Get "/ProductMaster/Image/$rid`?slot=1").StatusCode -eq 404)

    # ---------------- B. customization on: custom fields, field modes, attachments
    Db "insert fl_customcombobox(fmasterid,fseqid,fname,fview,fcolumnindex,fmasterindex,fother1,fother2,fother3) values (900001,1,'WebTest North','','3','1','','',''),(900002,2,'WebTest South','','3','1','','','')" | Out-Null
    Db "update fl_productmastersettings set fTitle='WebTest PR Title', fprintnameView='Mandatory', fpanView='Hidden', fCodeView='ReadOnly', fcustom1Text='Region', fcustom1dtype='Text', fcustom1View='Mandatory', fcustom2Text='Rating', fcustom2dtype='Number', fcustom2View='Normal', fcustom3Text='Zone', fcustom3dtype='Combobox', fcustom3View='Normal', fcustom4Text='Start', fcustom4dtype='Date', fcustom4View='Normal', fimage1Text='Photo', fimage1View='Normal', fimage2Text='Doc', fimage2View='Mandatory' where fmasterid=0" | Out-Null
    $r = Get "/ProductMaster/Edit/$rid"
    Check 'form: Custom + Attachments tabs, PAN hidden, Code read-only, settings title on list' ($r.Content -match 'tab-custom' -and $r.Content -match 'tab-attach' -and $r.Content -notmatch 'name="Input.Pan"' -and $r.Content -match 'name="Input.Code"[^>]*readonly' -and (Get '/ProductMaster').Content -match 'WebTest PR Title')
    Check 'custom combobox lists configured options' ($r.Content -match 'WebTest North' -and $r.Content -match 'WebTest South')

    function EditForm($extra) { $t = FormToken "/ProductMaster/Edit/$rid"; $f = RecordForm $gid 'WebTest PR Renamed' @{ 'Input.Code' = 'HACKED'; 'Input.Pan' = 'HACKEDPAN1'; 'Input.Custom[0]' = 'North'; 'Input.Custom[1]' = '5'; 'Input.Custom[2]' = '900001'; 'Input.Custom[3]' = '2026-10-02'; __RequestVerificationToken = $t }; foreach ($k in $extra.Keys) { $f[$k] = $extra[$k] }; $f }
    $r = PostMultipart "/ProductMaster/Edit/$rid" (EditForm @{ 'Input.Custom[0]' = '' }) @{ Image2 = "$jpg;type=image/jpeg" }
    Check 'mandatory custom text -> Enter Region' ($r.Content -match 'Enter Region')
    $r = PostMultipart "/ProductMaster/Edit/$rid" (EditForm @{ 'Input.PrintName' = '' }) @{ Image2 = "$jpg;type=image/jpeg" }
    Check 'mandatory main field (setting) -> Enter Print Description' ($r.Content -match 'Enter Print Description')
    $r = PostMultipart "/ProductMaster/Edit/$rid" (EditForm @{ 'Input.Custom[1]' = 'abc' }) @{ Image2 = "$jpg;type=image/jpeg" }
    Check 'number custom field rejects text' ($r.Content -match 'Enter a valid Rating' -or $r.Content -match 'not valid')
    $r = PostMultipart "/ProductMaster/Edit/$rid" (EditForm @{ 'Input.Custom[2]' = '424242' }) @{ Image2 = "$jpg;type=image/jpeg" }
    Check 'combobox rejects unknown option' ($r.Content -match 'Select Zone')
    $r = PostMultipart "/ProductMaster/Edit/$rid" (EditForm @{})
    Check 'mandatory attachment -> Doc Attachment Mandatory' ($r.Content -match 'Doc Attachment Mandatory')
    $r = PostMultipart "/ProductMaster/Edit/$rid" (EditForm @{}) @{ Image2 = "$txt;type=image/jpeg" }
    Check 'non-image upload rejected' ($r.Content -match 'only JPG, PNG, GIF or BMP')
    $r = PostMultipart "/ProductMaster/Edit/$rid" (EditForm @{}) @{ Image2 = "$big;type=image/jpeg" }
    Check 'image over 2 MB rejected' ($r.Content -match '2 MB or smaller')
    Check 'nothing saved by the failed attempts' ((Scalar "select fcustom1 from fl_productmastercustom where fcustomid=$rid") -eq 'keep custom')

    $r = PostMultipart "/ProductMaster/Edit/$rid" (EditForm @{}) @{ Image1 = "$png;type=image/png"; Image2 = "$jpg;type=image/jpeg" }
    $rec = Row "select m.fcode, c.fcustom1, c.fcustom2, c.fcustom3, c.fcustom4, c.fcustom5 from fl_productmaster m join fl_productmastercustom c on c.fcustomid=m.fmasterid where m.fmasterid=$rid"
    Check 'valid save: custom values stored in desktop formats' ($r.Content -match 'Updated Successfully' -and $rec.fcustom1 -eq 'North' -and $rec.fcustom2 -eq '5' -and $rec.fcustom3 -eq '900001' -and $rec.fcustom4 -eq '2026-10-2') $r
    Check 'read-only Code ignored posted value' ($rec.fcode -eq 'WTC1')
    $pngBytes = [IO.File]::ReadAllBytes($png)
    $stored = (Db "select cast(fimage1 as varbinary(max)) i from fl_productmasterAttach where fattid=$rid").Rows[0].i
    Check 'uploaded image stored byte-for-byte' ([Convert]::ToBase64String($stored) -eq [Convert]::ToBase64String($pngBytes))
    $img = & curl.exe -sk -b $script:jar -o NUL -w "%{http_code} %{content_type} %{size_download}" "$base/ProductMaster/Image/$rid`?slot=1"
    Check 'image endpoint serves it as PNG' ($img -eq "200 image/png $($pngBytes.Length)")
    $r = Get "/ProductMaster/Edit/$rid"
    Check 'edit form shows stored custom values (date as yyyy-MM-dd)' ($r.Content -match 'value="2026-10-02"' -and $r.Content -match '<option selected="selected" value="900001">|<option value="900001" selected')
    $r = PostMultipart "/ProductMaster/Edit/$rid" (EditForm @{ RemoveImage1 = 'true' })
    Check 'remove image writes the desktop placeholder back' ($r.Content -match 'Updated Successfully' -and (Scalar "select convert(varchar(64), hashbytes('SHA2_256', cast(fimage1 as varbinary(max))), 2) from fl_productmasterAttach where fattid=$rid") -eq $phHash -and (Scalar "select datalength(fimage2) from fl_productmasterAttach where fattid=$rid") -eq (Get-Item $jpg).Length)

    # Current desktop builds write a re-encoded placeholder (1686 bytes); copy one from a voucher attachment row.
    $newPh = "6C2CE7835BE5979DA04104675347D886F5A1E79E2766EB081CF17F82850B61DF"
    if ((Scalar "select count(*) from fl_attachheader where convert(varchar(64), hashbytes('SHA2_256', cast(fimage1 as varbinary(max))), 2) = '$newPh'") -gt 0) {
        Db "update fl_productmasterAttach set fimage1 = (select top 1 fimage1 from fl_attachheader where convert(varchar(64), hashbytes('SHA2_256', cast(fimage1 as varbinary(max))), 2) = '$newPh') where fattid=$rid" | Out-Null
        Check 'newer desktop placeholder is treated as no image' ((Get "/ProductMaster/Image/$rid`?slot=1").StatusCode -eq 404 -and (Get "/ProductMaster/Edit/$rid").Content -notmatch "/ProductMaster/Image/$rid\?slot=1")
    }
    else { Check 'newer desktop placeholder: no sample in this database (skipped)' $true }

    # ---------------- B2. product rules, unit conversion and rates
    function TryProduct($extra, $name = 'WebTest PR Rule') { $t = FormToken "/ProductMaster/Create?parent=$gid"; $f = RecordForm $gid $name $extra; $f['Input.Custom[0]'] = 'North'; $f['__RequestVerificationToken'] = $t; PostMultipart '/ProductMaster/Create' $f @{ Image2 = "$jpg;type=image/jpeg" } }
    Check 'product type required' ((TryProduct @{ 'Input.Product.ProductTypeId' = '0' }).Content -match 'Select Product Type')
    Check 'category required' ((TryProduct @{ 'Input.Product.CategoryId' = '0' }).Content -match 'Select Product Category')
    Check 'valuation method required' ((TryProduct @{ 'Input.Product.ValuationMethodId' = '0' }).Content -match 'Select Valuation Method')
    Check 'price book required' ((TryProduct @{ 'Input.Product.PriceBookId' = '0' }).Content -match 'Select PriceBook')
    Check 'effect-from date required' ((TryProduct @{ 'Input.Product.RateDate' = '' }).Content -match 'Enter Effect From Date')
    Check 'base unit required' ((TryProduct @{ 'Input.Product.BaseUnitId' = '0' }).Content -match 'Select Base Unit')
    Check 'conversion unit without value rejected' ((TryProduct @{ 'Input.Product.ConversionUnitIds[0]' = $pk.unit2 }).Content -match 'Enter Conversion Unit Value1')
    Check 'conversion value without unit rejected' ((TryProduct @{ 'Input.Product.ConversionValues[0]' = '12' }).Content -match 'Select Conversion Unit1 For Conversion Unit Value1')
    Check 'negative rate rejected' ((TryProduct @{ 'Input.Product.SellingRates[0]' = '-5' }).Content -match 'Selling rates cannot be negative')
    Db "update fl_productmastersettings set fset3='1' where fmasterid=0" | Out-Null
    Check 'barcode required when fset3 = 1' ((TryProduct @{}).Content -match 'Enter barcode')
    Check 'two equal barcodes rejected' ((TryProduct @{ 'Input.Product.Barcode' = 'WTBAR9'; 'Input.Product.Barcode2' = 'WTBAR9' }).Content -match 'Duplicate barcode1 Found')
    Check 'nothing saved by rule failures' ((Scalar "select count(*) from fl_productmaster where fname like 'WebTest PR Rule%'") -eq 0)

    $r = TryProduct @{ 'Input.Product.Barcode' = 'WTBAR1'; 'Input.Product.Barcode2' = 'WTBAR2'; 'Input.Product.PurchaseUnitId' = $pk.unit2; 'Input.Product.SaleUnitId' = $pk.unit;
        'Input.Product.ConversionUnitIds[0]' = $pk.unit2; 'Input.Product.ConversionValues[0]' = '12';
        'Input.Product.SellingRates[1]' = '90'; 'Input.Product.SellingRates[2]' = '85'; 'Input.Product.SalesTaxId' = $pk.tax; 'Input.Product.PurchaseTaxId' = $pk.tax;
        'Input.Product.HsnCode' = '1234'; 'Input.Product.RateType' = '2' } 'WebTest PR Full'
    $pr = Row "select * from fl_productmaster where fname='WebTest PR Full'"
    Check 'product saved with its fields (price book kept off the product row)' ($r.Content -match 'Saved Successfully' -and $pr.fAccounType -eq $pk.ptype -and $pr.fproductcategory -eq $pk.cat -and $pr.fbarcode -eq 'WTBAR1' -and $pr.fbarcode2 -eq 'WTBAR2' -and $pr.fHSNCode -eq '1234' -and $pr.fratetype -eq 2 -and $pr.ftax -eq $pk.tax -and $pr.fpricebookid -eq 0) $r
    $prodId = $pr.fmasterid
    $u = Row "select * from fl_unitconversion where fproductid=$prodId"
    Check 'fl_unitconversion row written (base/purchase/sale + conversion unit1 x12, 2 decimals)' ($u.funit1 -eq $pk.unit -and $u.funit2 -eq $pk.unit2 -and $u.funit3 -eq $pk.unit -and $u.funit4 -eq $pk.unit2 -and $u.funit4rate -eq 12 -and $u.funit4decimal -eq 2)
    $rates = Db "select faccounttype, frate, frate1, frate2, fsalestax, fpurchasetax, convert(varchar(10), fdate, 23) d, fpricebookid, faccountid, fcostcenterid from fl_ratemaster where fprodid=$prodId order by faccounttype"
    Check 'selling + buying rate rows written for the price book and date' ($rates.Rows.Count -eq 2 -and $rates.Rows[0].frate -eq 100 -and $rates.Rows[0].frate1 -eq 90 -and $rates.Rows[0].frate2 -eq 85 -and $rates.Rows[1].frate -eq 80 -and $rates.Rows[0].d -eq $rateDay -and $rates.Rows[0].fpricebookid -eq $pk.book -and $rates.Rows[0].fsalestax -eq $pk.tax -and $rates.Rows[0].faccountid -eq 0)
    Check 'duplicate barcode rejected' ((TryProduct @{ 'Input.Product.Barcode' = 'WTBAR1' } 'WebTest PR Rule2').Content -match 'Duplicate barcode Found')

    $edit = (Get "/ProductMaster/Edit/$prodId").Content
    Check 'edit form shows units and the rates in force (desktop shows none)' ($edit -match 'name="Input.Product.SellingRates\[0\]" type="number" value="100"' -and $edit -match 'name="Input.Product.ConversionValues\[0\]" type="number" value="12"')
    # Save without touching rates (form defaults: today's date, the rates in force) -> no rate rows written
    $t = Token $edit
    $f = RecordForm $gid 'WebTest PR Full Renamed' @{ 'Input.Product.Barcode' = 'WTBAR1'; 'Input.Product.Barcode2' = 'WTBAR2'; 'Input.Product.PurchaseUnitId' = $pk.unit2; 'Input.Product.SaleUnitId' = $pk.unit;
        'Input.Product.ConversionUnitIds[0]' = $pk.unit2; 'Input.Product.ConversionValues[0]' = '12'; 'Input.Product.SellingRates[1]' = '90'; 'Input.Product.SellingRates[2]' = '85';
        'Input.Product.SalesTaxId' = $pk.tax; 'Input.Product.PurchaseTaxId' = $pk.tax; 'Input.Product.RateDate' = (Get-Date).ToString('yyyy-MM-dd'); 'Input.Custom[0]' = 'North'; __RequestVerificationToken = $t }
    $r = PostMultipart "/ProductMaster/Edit/$prodId" $f
    Check 'edit with unchanged rates writes no rate rows (desktop re-wrote them every save)' ($r.Content -match 'Updated Successfully' -and (Scalar "select count(*) from fl_ratemaster where fprodid=$prodId") -eq 2) $r
    $t = FormToken "/ProductMaster/Edit/$prodId"
    $f['__RequestVerificationToken'] = $t; $f['Input.Product.SellingRates[0]'] = '110'
    $r = PostMultipart "/ProductMaster/Edit/$prodId" $f
    $today = (Get-Date).ToString('yyyy-MM-dd')
    Check 'changed selling rate adds a row effective today; buying untouched; old rate kept' ($r.Content -match 'Updated Successfully' -and (Scalar "select count(*) from fl_ratemaster where fprodid=$prodId") -eq 3 -and (Scalar "select frate from fl_ratemaster where fprodid=$prodId and faccounttype=1 and fdate='$today'") -eq 110 -and (Scalar "select count(*) from fl_ratemaster where fprodid=$prodId and faccounttype=1 and fdate='$rateDay' and frate=100") -eq 1)

    $t = FormToken "/ProductMaster/Delete/$prodId"
    $r = Post "/ProductMaster/Delete/$prodId" @{ __RequestVerificationToken = $t }
    Check 'deleting a product removes its rate and unit-conversion rows' ($r.Content -match 'Deleted Successfully' -and (Scalar "select count(*) from fl_ratemaster where fprodid=$prodId") -eq 0 -and (Scalar "select count(*) from fl_unitconversion where fproductid=$prodId") -eq 0)
    Db "update fl_productmastersettings set fset3=@v where fmasterid=0" @{ '@v' = $sb.fset3 } | Out-Null

    # ---------------- C. delete rules
    $t = FormToken "/ProductMaster/Delete/$gid"
    $r = Post '/ProductMaster/Delete/1' @{ __RequestVerificationToken = $t }
    Check 'root / default group cannot be deleted' ($r.Content -match 'Default Account Cannot be Delete' -and (Scalar "select count(*) from fl_productmaster where fmasterid=1") -eq 1)
    Db "select top 1 * into #t from fl_data order by fbid; update #t set fbid = $fakeFbid, fprodid = $rid; insert into fl_data select * from #t" | Out-Null
    $t = FormToken "/ProductMaster/Delete/$rid"
    $r = Post "/ProductMaster/Delete/$rid" @{ __RequestVerificationToken = $t }
    Check 'record used in transactions: refused, nothing removed (transaction rolled back)' ($r.Content -match 'transactions tagged in' -and (Scalar "select count(*) from fl_productmaster where fmasterid=$rid") -eq 1 -and (Scalar "select count(*) from fl_productmastercustom where fcustomid=$rid") -eq 1)
    Db "delete from fl_data where fbid = $fakeFbid" | Out-Null
    $r = Get "/ProductMaster/Delete/$gid"
    Check 'group delete confirmation shows subtree size' ($r.Content -match 'everything in it \(2 items\)')
    $t = Token $r.Content
    $r = Post "/ProductMaster/Delete/$gid" @{ __RequestVerificationToken = $t }
    Check 'group delete removes group + children + side rows' ($r.Content -match 'Deleted Successfully' -and (Scalar "select count(*) from fl_productmaster where fmasterid in ($gid,$rid)") -eq 0 -and (Scalar "select count(*) from fl_productmasterAttach where fattid in ($gid,$rid)") -eq 0)
    Check 'sequence renumbered without gaps' ((Scalar "select count(*) from fl_productmaster where fmasterid<>0") -eq (Scalar "select max(fseqid) from fl_productmaster where fmasterid<>0"))

    # ---------------- D. rights: "Product Master,add" only
    UseJar 'ccadd'; Login 'webtest_pradd' $pwAdd | Out-Null
    $r = Get '/ProductMaster'
    Check 'add-only: New Product shown, no New Group / Edit / Delete' ($r.Content -match 'New Product' -and $r.Content -notmatch 'New Group' -and $r.Content -notmatch '/ProductMaster/Edit/')
    $t = FormToken '/ProductMaster/Create?parent=1&group=true'
    $r = Post '/ProductMaster/Create' @{ 'Input.ParentId' = '1'; 'Input.IsGroup' = 'true'; 'Input.Name' = 'WebTest Group2'; 'Input.IsActive' = 'true'; __RequestVerificationToken = $t }
    Check 'add-only: creating a group refused server-side' ($r.Content -match 'rights to add a group' -and (Scalar "select count(*) from fl_productmaster where fname='WebTest Group2'") -eq 0)
    $t = FormToken '/ProductMaster/Create?parent=1'
    $r = PostMultipart '/ProductMaster/Create' (RecordForm 1 'WebTest PR4' @{ 'Input.Custom[0]' = 'East'; __RequestVerificationToken = $t }) @{ Image2 = "$jpg;type=image/jpeg" }
    Check 'add-only: can add a record' ($r.Content -match 'Saved Successfully')
    $cc4 = Scalar "select fmasterid from fl_productmaster where fname='WebTest PR4'"
    $t = FormToken "/ProductMaster/Delete/$cc4"
    Check 'add-only: delete refused server-side' ((Post "/ProductMaster/Delete/$cc4" @{ __RequestVerificationToken = $t }).Content -match 'rights to delete this Name' -and (Scalar "select count(*) from fl_productmaster where fmasterid=$cc4") -eq 1)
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
