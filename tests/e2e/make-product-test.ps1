# Generates product-test.ps1 from costcenter-test.ps1: the shared tree-master checks against
# fl_productmaster, plus product rules, unit conversion and rate side tables.
$src = [IO.File]::ReadAllText((Join-Path $PSScriptRoot 'costcenter-test.ps1'), [Text.Encoding]::UTF8)

$lookups = @'
$pk = Row "select (select top 1 Id from flview_productypesearch where Id<>0 order by Id) ptype, (select top 1 Id from flview_productcategorysearch where Id<>0 order by Id) cat, (select top 1 Id from flview_productvaluationmethodsearch where Id<>0 order by Id) val, (select top 1 Id from flview_productpricebook where Id<>0 order by Id) book, (select top 1 Id from flview_unitsmaster where Id<>0 order by Id) unit, (select top 1 Id from flview_unitsmaster where Id<>0 order by Id desc) unit2, (select top 1 Id from flview_taxmaster where Id<>0 order by Id) tax"
$rateDay = (Get-Date).AddDays(-1).ToString('yyyy-MM-dd')
# Minimal record form with every main field
'@

$productBlock = @'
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
'@

$pairs = [ordered]@{
    "# Minimal record form with every main field" = $lookups
    "'Input.CityId' = '0'; 'Input.StateId' = '0'; 'Input.CountryId' = '0'; 'Input.IsActive' = 'true' }" = "'Input.CityId' = '0'; 'Input.StateId' = '0'; 'Input.CountryId' = '0'; 'Input.IsActive' = 'true'; 'Input.PrintName' = 'WebTest print'; 'Input.Product.ProductTypeId' = `$pk.ptype; 'Input.Product.CategoryId' = `$pk.cat; 'Input.Product.ValuationMethodId' = `$pk.val; 'Input.Product.PriceBookId' = `$pk.book; 'Input.Product.RateDate' = `$rateDay; 'Input.Product.BaseUnitId' = `$pk.unit; 'Input.Product.SellingRates[0]' = '100'; 'Input.Product.BuyingRates[0]' = '80' }"
    "    # ---------------- C. delete rules" = $productBlock
    "select fTitle, fmobileView" = "select fTitle, fset3, fmobileView"
    "set fTitle=@t," = "set fTitle=@t, fset3=@f3,"
    "'@t' = `$sb.fTitle;" = "'@t' = `$sb.fTitle; '@f3' = `$sb.fset3;"
    "-match 'All Costcenter Master' -and `$r.Content -match '<td>\s*1\s*</td>'" = "-match 'All Products' -and `$r.Content -match 'COOLANT PUMP'"
    "`$g.fGtype -eq 3" = "`$g.fGtype -eq 2"
    "record created under group; GSTIN/PAN upper-cased; budget stored" = "record created under group with product type"
    "-and `$rec.fGSTIN -eq '33ABCDE1234F1Z5' -and `$rec.fpan -eq 'ABCDE1234F' -and `$rec.fbudget -eq 1234.5" = "-and `$rec.fprintname -eq 'WebTest print' -and `$rec.fAccounType -eq `$pk.ptype -and `$rec.fpricebookid -eq 0"
    "fcreditlimit=777, freffername='Keep Me', fdob='1990-01-01'" = "fsafe1=7, fIndication='Keep Me', fIsReturnAllow=1"
    "-and `$rec.fbudget -eq 99 -and `$rec.fcreditlimit -eq 777 -and `$rec.freffername -eq 'Keep Me' -and `$rec.fdob.Year -eq 1990" = "-and `$rec.fsafe1 -eq 7 -and `$rec.fIndication -eq 'Keep Me' -and `$rec.fIsReturnAllow -eq 1"
    "'Input.Mobile' = ''" = "'Input.PrintName' = ''"
    "mandatory main field (setting) -> Enter Mobile' (`$r.Content -match 'Enter Mobile')" = "mandatory main field (setting) -> Enter Print Description' (`$r.Content -match 'Enter Print Description')"
    "m.fpan, m.fmobile, " = ""
    "read-only Code and hidden PAN ignored posted values' (`$rec.fcode -eq 'WTC1' -and `$rec.fpan -eq 'ABCDE1234F')" = "read-only Code ignored posted value' (`$rec.fcode -eq 'WTC1')"
    "fmobileView" = "fprintnameView"
    "fl_costcentermastersettings" = "fl_productmastersettings"
    "fl_costcentermastercustom" = "fl_productmastercustom"
    "fl_costcentermasterAttach" = "fl_productmasterAttach"
    "fl_costcenterheader" = "fl_productheader"
    "fl_costcentermaster" = "fl_productmaster"
    "/CostCenter" = "/ProductMaster"
    "Costcenter Master" = "Product Master"
    "New Cost Center" = "New Product"
    "fcostcenter = `$rid" = "fprodid = `$rid"
    "9031" = "9071"
    "9032" = "9072"
    "webtest_cc" = "webtest_pr"
    "WebTest CC" = "WebTest PR"
    "900000003" = "900000007"
}
foreach ($k in $pairs.Keys) {
    if (-not $src.Contains($k)) { throw "pattern not found: $($k.Substring(0, [Math]::Min(70, $k.Length)))" }
    $src = $src.Replace($k, $pairs[$k])
}
# Cleanup must also remove leftover side-table rows of WebTest products.
$cleanupAttach = "delete from fl_productmasterAttach where fattid in (select id from @ids);"
if (-not $src.Contains($cleanupAttach)) { throw 'cleanup pattern missing' }
$src = $src.Replace($cleanupAttach, "$cleanupAttach`r`ndelete from fl_ratemaster where fprodid in (select id from @ids);`r`ndelete from fl_unitconversion where fproductid in (select id from @ids);")
# Side tables must be part of the before/after identity check.
$src = $src.Replace("(select count(*) from fl_data) d,", "(select count(*) from fl_ratemaster) rm, (select checksum_agg(binary_checksum(*)) from fl_ratemaster) rmc, (select count(*) from fl_unitconversion) uc, (select checksum_agg(binary_checksum(*)) from fl_unitconversion) ucc, (select count(*) from fl_data) d,")
[IO.File]::WriteAllText((Join-Path $PSScriptRoot 'product-test.ps1'), $src, (New-Object Text.UTF8Encoding $true))
"generated product-test.ps1"
