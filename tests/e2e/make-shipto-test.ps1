$src = [IO.File]::ReadAllText((Join-Path $PSScriptRoot 'costcenter-test.ps1'), [Text.Encoding]::UTF8)

$recordForm = @'
# Minimal Ship To record: a Customer-type account with everything the account rules require
$lk = Row "select (select top 1 Id from flview_citymastersearch where Id<>0 order by Name) city, (select top 1 Id from flview_statemastersearch where Id<>0 order by Name) state, (select top 1 Id from flview_countrymastersearch where Id<>0 order by Name) country, (select top 1 Id from flview_paymentterms where Id<>0 order by Name) term, (select top 1 mid from flview_accountmaster where GrpChk=0 and mid<>0 order by mid) cust"
function RecordForm($parent, $name, $extra = @{}) {
    $f = [ordered]@{ 'Input.ParentId' = $parent; 'Input.IsGroup' = 'false'; 'Input.Name' = $name; 'Input.Code' = ''; 'Input.CountryCode' = '+91'; 'Input.Mobile' = '9800000001';
        'Input.Email' = 'st@example.com'; 'Input.Gstin' = '33abcde1234f1z5'; 'Input.Pan' = 'abcde1234f';
        'Input.AccountTypeId' = '7'; 'Input.TaxpayerId' = '1'; 'Input.BusinessTypeId' = '1';
        'Input.CreditLimit' = '5000'; 'Input.CreditDays' = '30'; 'Input.PaymentTermsId' = $lk.term; 'Input.CustomerId' = $lk.cust;
        'Input.CityId' = $lk.city; 'Input.StateId' = $lk.state; 'Input.CountryId' = $lk.country; 'Input.IsActive' = 'true';
        'Input.Custom[SLOT0]' = '' }  # the company's own slot-1 date field, posted like the browser does
    foreach ($k in $extra.Keys) { $f[$k] = $extra[$k] }
    $f
}
'@

$accountBlock = @'
    # ---------------- B2. account rules (Ship To / Account Master)
    $editPage = (Get "/ShipTo/Edit/$rid").Content
    Check 'form posts every custom slot (hidden inputs for undefined ones) so list binding never breaks' ($editPage -match 'type="hidden" name="Input\.Custom\[9\]"' -and $editPage -match 'name="Input\.Custom\[0\]" type="date"')
    function TryCreate($extra) { $t = FormToken "/ShipTo/Create?parent=$gid"; $f = RecordForm $gid 'WebTest ST Rule' $extra; $f['Input.Custom[0]'] = 'North'; $f['__RequestVerificationToken'] = $t; PostMultipart '/ShipTo/Create' $f @{ Image2 = "$jpg;type=image/jpeg" } }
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
    Check 'bank account outside a bank group -> Select Bank Account Group' ((TryCreate @{ 'Input.AccountTypeId' = '4' }).Content -match 'Select Bank Account Group')
    Check 'forged customer id -> Select Customer' ((TryCreate @{ 'Input.CustomerId' = '99999999' }).Content -match 'Select Customer')
    Check 'nothing saved by rule failures' ((Scalar "select count(*) from fl_shiptomaster where fname='WebTest ST Rule'") -eq 0)
    $r = TryCreate @{ 'Input.Gstin' = 'hold' }
    $st = Row "select * from fl_shiptomaster where fname='WebTest ST Rule'"
    Check 'GSTIN "Hold" accepted; account fields stored' ($r.Content -match 'Saved Successfully' -and $st.fGSTIN -eq 'HOLD' -and $st.fAccounType -eq 7 -and $st.ftypeoftexpayer -eq 1 -and $st.fbusinesstype -eq 1 -and $st.fcreditlimit -eq 5000 -and $st.fcreditdays -eq 30 -and $st.fPayTerms -eq $lk.term -and $st.fcustid -eq $lk.cust) $r
    # Employee-type (10) is not a party: no GSTIN/location needed and settings-Mandatory custom/attachments are not enforced (desktop gating)
    $t = FormToken "/ShipTo/Create?parent=$gid"
    $f = RecordForm $gid 'WebTest ST Employee' @{ 'Input.AccountTypeId' = '10'; 'Input.Gstin' = ''; 'Input.CityId' = '0'; 'Input.StateId' = '0'; 'Input.CountryId' = '0'; __RequestVerificationToken = $t }
    $r = PostMultipart '/ShipTo/Create' $f
    Check 'non-party type saves without GSTIN, city, mandatory custom field or attachment' ($r.Content -match 'Saved Successfully') $r
    $t = FormToken '/ShipTo/Create?parent=1&group=true'
    Check 'group needs an account type' ((Post '/ShipTo/Create' @{ 'Input.ParentId' = '1'; 'Input.IsGroup' = 'true'; 'Input.Name' = 'WebTest Group3'; 'Input.IsActive' = 'true'; __RequestVerificationToken = $t }).Content -match 'Select Account Type')

    # ---------------- C. delete rules
'@

$pairs = [ordered]@{
    "# Minimal record form with every main field`r`nfunction RecordForm(`$parent, `$name, `$extra = @{}) {`r`n    `$f = [ordered]@{ 'Input.ParentId' = `$parent; 'Input.IsGroup' = 'false'; 'Input.Name' = `$name; 'Input.Code' = ''; 'Input.Mobile' = '9800000001';`r`n        'Input.Email' = 'cc@example.com'; 'Input.Gstin' = '33abcde1234f1z5'; 'Input.Pan' = 'abcde1234f'; 'Input.Extra' = '1234.5';`r`n        'Input.CityId' = '0'; 'Input.StateId' = '0'; 'Input.CountryId' = '0'; 'Input.IsActive' = 'true' }`r`n    foreach (`$k in `$extra.Keys) { `$f[`$k] = `$extra[`$k] }`r`n    `$f`r`n}" = "__RECORDFORM__"
    "    # ---------------- C. delete rules" = "__ACCOUNTBLOCK__"
    "-match '<td>\s*1\s*</td>'" = "-match '<td>\s*Testing\s*</td>'"
    " -and `$rec.fbudget -eq 1234.5" = ""
    " -and `$rec.fbudget -eq 99" = ""
    " -and `$rec.fcreditlimit -eq 777" = ""
    "'Input.IsGroup' = 'true';" = "'Input.IsGroup' = 'true'; 'Input.AccountTypeId' = '7';"
    "All Costcenter Master" = "All"
    "-eq 1 -and `$g.fGtype -eq 3 -and" = "-eq 1 -and `$g.fGtype -eq -1 -and `$g.fAccounType -eq 7 -and"
    "fl_costcentermastersettings" = "fl_shipTomastersettings"
    "fl_costcentermastercustom" = "fl_shiptomastercustom"
    "fl_costcentermasterAttach" = "fl_shiptomasterAttach"
    "fl_costcenterheader" = "fl_shiptoheader"
    "fl_costcentermaster" = "fl_shiptomaster"
    "/CostCenter" = "/ShipTo"
    "Costcenter Master" = "Shipto Master"
    "New Cost Center" = "New Ship To"
    "fcostcenter = `$rid" = "fshipto = `$rid"
    "9031" = "9051"
    "9032" = "9052"
    "webtest_cc" = "webtest_st"
    "WebTest CC" = "WebTest ST"
    "900000003" = "900000005"
}
foreach ($k in $pairs.Keys) {
    $needle = $k
    if (-not $src.Contains($needle)) { $needle = $k.Replace("`r`n", "`n") }
    if (-not $src.Contains($needle)) { throw "pattern not found: $($k.Substring(0, [Math]::Min(60, $k.Length)))" }
    $src = $src.Replace($needle, $pairs[$k])
}
$src = $src.Replace("__RECORDFORM__", $recordForm).Replace("__ACCOUNTBLOCK__", $accountBlock)

# Ship To's custom slot 1 is a real `date` column configured as "Masked Date" in this company:
# run the custom-field tests on slots 2-5 instead (descending so names don't collide).
foreach ($n in 5, 4, 3, 2, 1) { $src = $src.Replace("fcustom$n", "fcustom$($n + 1)") }
foreach ($n in 3, 2, 1, 0) { $src = $src.Replace("Input.Custom[$n]", "Input.Custom[$($n + 1)]") }
if (-not $src.Contains("'','3','1'")) { throw 'combobox column index pattern missing' }
$src = $src.Replace("'','3','1'", "'','4','1'")
$src = $src.Replace('everything in it \(2 items\)', 'everything in it \(4 items\)')
$src = $src.Replace('Input.Custom[SLOT0]', 'Input.Custom[0]')
[IO.File]::WriteAllText((Join-Path $PSScriptRoot 'shipto-test.ps1'), $src, (New-Object Text.UTF8Encoding $true))
"generated shipto-test.ps1"
