# Serial number tracking (Inventory Settings "Enable Serial No"; frm_Serialnotrack / Iserialnotrack): a purchase bill
# brings serials in (fl_snotracking fstype 0), a sales invoice issues them (fstype 1, copying the stock-in row), and the
# desktop's rules hold - serials required, one per unit, no duplicates, only serials in stock can go out, and a bill whose
# serials were issued can be neither deleted, suspended nor edited without them. The bill is built from the desktop's
# purchase bill 1 and the invoice from sales invoice 2 (both one line of Appleeeee). Everything is removed afterwards and
# the setting restored.
$lib = Join-Path $PSScriptRoot 'lib\voucher-parity.ps1'
$asSale = @{ Vind = 3000; Route = '/SalesInvoice'; Users = 9121..9121 }
$asBill = @{ Vind = 1; Route = '/PurchaseBill'; Users = 9121..9121 }
$V = $asSale.Clone(); . $lib
$saleCleanup = $cleanup; $saleSnapshot = $snapshotSql
$V = $asBill.Clone(); . $lib
$billCleanup = $cleanup; $billSnapshot = $snapshotSql
# (The suite helpers are re-read for the other voucher type - its custom fields and attachment views - keeping the counts:
#   $p = $pass; $f = $fail; $V = ...; . $lib; $pass = $p; $fail = $f)

$serialCleanup = "delete from fl_snotracking where fserialno like 'WTSN-%'"
$bill1 = [int](Scalar "select hid from fl_header where vind = 1 and vno = '1'")
$sale2 = [int](Scalar "select hid from fl_header where vind = 3000 and vno = '2'")
$setting = [int](Scalar "select top 1 isnull(fenableserialno, 0) from fl_inventorysettings")
$beforeBill = Db $billSnapshot; $beforeSale = Db $saleSnapshot
$serialsBefore = [int](Scalar "select count(*) from fl_snotracking")
Db $billCleanup | Out-Null; Db $saleCleanup | Out-Null; Db $serialCleanup | Out-Null
Db "update fl_inventorysettings set fenableserialno = 1" | Out-Null
$pw = NewUser 9121 'SerialClerk' 'Purchase Bill,view;Purchase Bill,add;Purchase Bill,edit;Purchase Bill,delete;Purchase Bill,suspend;Sales Invoice,view;Sales Invoice,add;Sales Invoice,edit;Sales Invoice,delete;'

# Errors shown on the page: the harness's (validation messages, alerts) and the line errors.
function AllErrors($r) { @(Errors $r) + @([regex]::Matches($r.Content, '<span class="text-danger small">([^<]+)</span>') | ForEach-Object { $_.Groups[1].Value }) }
function Shows($r, $text) { (AllErrors $r) -match [regex]::Escape($text) }
# Purchase bill 1 as a 3-unit bill with its own supplier bill number and the given serials.
function BillForm($no, $serials, $qty = '3') { ReferenceForm $bill1 $no @{ 'Input.Lines[0].Quantity' = $qty; 'Input.Lines[0].SerialText' = $serials; 'Input.CustomerOrderNo' = $no; 'Input.UpdateStock' = 'true' } }
# Sales invoice 2 (one line of the same product) issuing the given serials; its customer on the line too (the company's
# settings may put the customer in the body).
$customer = (Db "select d.fdebitacc id, c.fname name from fl_data d join fl_customermaster c on c.fmasterid = d.fdebitacc where d.fhid = $sale2 and d.ffirstrowflag = 0").Rows[0]
function SaleForm($no, $serials, $qty = '1') { ReferenceForm $sale2 $no @{ 'Input.Lines[0].Quantity' = $qty; 'Input.Lines[0].SerialText' = $serials; 'Input.UpdateStock' = 'true'; 'Input.Lines[0].PartyId' = "$($customer.id)"; 'Input.Lines[0].PartyText' = "$($customer.name)".Trim() } }
# The vouchers are numbered from the company's series: found by the test user instead of by number.
function Count($vind) { [int](Scalar "select count(*) from fl_header where vind = $vind and fuserid = 9121") }
function Last($vind) { [int](Scalar "select isnull(max(hid), 0) from fl_header where vind = $vind and fuserid = 9121") }
function Vno($hid) { [string](Scalar "select vno from fl_header where hid = $hid") }
function SerialRows($hid) { Db "select s.* from fl_snotracking s where s.fserialid in (select fserialnoid from fl_data where fhid = $hid and isnull(fserialnoid, 0) <> 0) order by s.fserialno" }
function SerialNos($hid) { ((SerialRows $hid).Rows | ForEach-Object { $_.fserialno }) -join ',' }

try {
    Check 'desktop purchase bill 1 and sales invoice 2 present' ($bill1 -gt 0 -and $sale2 -gt 0)
    UseJar 'clerk'; Login 'webtest_serialclerk' $pw | Out-Null

    # ---------------------------------------------------------------- stock in (purchase bill)
    $page = Get '/PurchaseBill/Create'
    Check 'form: each line has its S/N button and serial box, and the serial window (stock in)' ($page.Content -match 'serial-btn' -and $page.Content -match 'name="Input.Lines\[0\].SerialText"' -and $page.Content -match 'id="serial-dialog"' -and $page.Content -match '"stockIn":true')
    $r = Save '/PurchaseBill/Create' (BillForm 'WT-SNB0' '')
    Check 'no serials: "Please Enter Serial Number", nothing saved' ((Shows $r 'Please Enter Serial Number') -and (Count 1) -eq 0) (AllErrors $r)
    $r = Save '/PurchaseBill/Create' (BillForm 'WT-SNB0' "WTSN-001`nWTSN-002")
    Check 'stock in needs one serial per unit (2 for 3)' ((Shows $r 'enter 3 serial numbers') -and (Count 1) -eq 0) (AllErrors $r)
    $r = Save '/PurchaseBill/Create' (BillForm 'WT-SNB0' "WTSN-001`nWTSN;002`nWTSN-003")
    Check 'special characters refused' ((Shows $r 'special characters') -and (Count 1) -eq 0) (AllErrors $r)
    $r = Save '/PurchaseBill/Create' (BillForm 'WT-SNB0' "WTSN-001`nwtsn-001`nWTSN-003")
    Check 'duplicate serial on the voucher refused (any case)' ((Shows $r 'Duplicate data found') -and (Count 1) -eq 0) (AllErrors $r)
    $r = Save '/PurchaseBill/Create' (BillForm 'WT-SNB0' "WTSN-001`nWTSN-002`nWTSN-003" '2.5')
    Check 'a part quantity takes no serials' ((Shows $r 'whole number') -and (Count 1) -eq 0) (AllErrors $r)

    $r = Save '/PurchaseBill/Create' (BillForm 'WT-SNB1' "WTSN-001`nWTSN-002`tALIAS-2`nWTSN-003")
    $b1 = Last 1
    Check 'saved with 3 serials' ($b1 -gt 0 -and $r.Content -match 'Saved Successfully') (AllErrors $r)
    $rows = SerialRows $b1
    $line = (Db "select fserialnoid, fprodid, fwarehouse, fcostcenter, fdebitacc from fl_data where fhid = $b1 and ffirstrowflag = 0").Rows[0]
    Check 'fl_snotracking: 3 stock-in rows (fstype 0) under the line''s fserialnoid' ($rows.Rows.Count -eq 3 -and @($rows.Rows | Where-Object { $_.fstype -ne 0 -or $_.fserialid -ne $line.fserialnoid }).Count -eq 0) "rows=$($rows.Rows.Count) fserialnoid=$($line.fserialnoid)"
    $r2 = $rows.Rows | Where-Object { $_.fserialno -eq 'WTSN-002' }
    Check 'stock-in row as the desktop writes it: product, voucher no, party, warehouse, cost center, type, alias, qty, foth = 1' ($r2.fproductid -eq $line.fprodid -and $r2.fvoucherno -eq (Vno $b1) -and $r2.fvoucherinfo -eq "$($line.fdebitacc)" -and $r2.fwarid -eq $line.fwarehouse -and $r2.fcostid -eq $line.fcostcenter -and $r2.fvindex -eq 1 -and $r2.faliasno -eq 'ALIAS-2' -and $r2.fquantity -eq 3 -and $r2.foth1 -eq 1 -and $r2.foth5 -eq 1) "row: $(if ($r2) { ($r2.ItemArray) -join ' | ' })"
    $edit = (Get "/PurchaseBill/Edit/$b1").Content -replace '&#xA;', "`n" -replace '&#x9;', "`t"
    Check 'edit form brings the serials back onto the line (alias after a tab)' ($edit -match "WTSN-001\nWTSN-002\tALIAS-2\nWTSN-003" -and $edit -match '>S/N<span class="serial-count"> 3<')
    $r = Save '/PurchaseBill/Create' (BillForm 'WT-SNB2' "WTSN-002`nWTSN-010`nWTSN-011")
    Check 'a serial already in stock cannot come in again ("Duplicate Found")' ((Shows $r 'Duplicate Found: serial number WTSN-002') -and (Count 1) -eq 1) (AllErrors $r)
    $r = Save "/PurchaseBill/Edit/$b1" (BillForm 'WT-SNB1' "WTSN-001`nWTSN-002`tALIAS-2`nWTSN-004")
    Check 'edit: serials rewritten (WTSN-003 replaced by WTSN-004)' ($r.Content -match 'Updated Successfully' -and (SerialNos $b1) -eq 'WTSN-001,WTSN-002,WTSN-004') (@(AllErrors $r) + "now: $(SerialNos $b1)")

    # ---------------------------------------------------------------- stock out (sales invoice)
    $p = $pass; $f = $fail; $V = $asSale.Clone(); . $lib; $pass = $p; $fail = $f
    $page = Get '/SalesInvoice/Create'
    Check 'invoice form: the serial window picks from stock' ($page.Content -match '"stockIn":false' -and $page.Content -match 'id="serial-filter"')
    $wh = [int](Scalar "select fwarehouse from fl_data where fhid = $sale2 and ffirstrowflag = 0")
    $list = (Get "/SalesInvoice/Serials?product=$($line.fprodid)&warehouse=$wh&id=0").Content
    Check 'serials in stock: the bill''s three' ($list -match '"no":"WTSN-001"' -and $list -match ('"no":"WTSN-002","alias":"ALIAS-2","voucherNo":"' + (Vno $b1) + '"') -and $list -match '"no":"WTSN-004"' -and $list -notmatch 'WTSN-003') $list
    $r = Save '/SalesInvoice/Create' (SaleForm 'WT-SNS1' 'WTSN-999')
    Check 'a serial not in stock cannot go out ("this serial number is not found")' ((Shows $r 'this serial number is not found') -and (Count 3000) -eq 0) (AllErrors $r)
    $r = Save '/SalesInvoice/Create' (SaleForm 'WT-SNS1' "WTSN-001`nWTSN-002")
    Check 'stock out: no more serials than the quantity' ((Shows $r 'at most 1 serial') -and (Count 3000) -eq 0) (AllErrors $r)
    $r = Save '/SalesInvoice/Create' (SaleForm 'WT-SNS1' 'wtsn-002')
    $sale = Last 3000
    Check 'invoice saved issuing WTSN-002 (typed in another case)' ($sale -gt 0 -and $r.Content -match 'Saved Successfully') (AllErrors $r)
    $out = @((SerialRows $sale).Rows)
    Check 'issue row (fstype 1) copies the stock-in row: its serial, voucher no, alias, type' ($out.Count -eq 1 -and $out[0].fstype -eq 1 -and $out[0].fserialno -eq 'WTSN-002' -and $out[0].fvoucherno -eq (Vno $b1) -and $out[0].faliasno -eq 'ALIAS-2' -and $out[0].fvindex -eq 1) "rows=$($out.Count) $(if ($out.Count) { ($out[0].ItemArray) -join ' | ' })"
    $list = (Get "/SalesInvoice/Serials?product=$($line.fprodid)&warehouse=$wh&id=0").Content
    $own = (Get "/SalesInvoice/Serials?product=$($line.fprodid)&warehouse=$wh&id=$sale").Content
    Check 'an issued serial leaves the stock list; editing its invoice lists it again' ($list -notmatch 'WTSN-002' -and $list -match 'WTSN-001' -and $own -match 'WTSN-002')
    $r = Save '/SalesInvoice/Create' (SaleForm 'WT-SNS2' 'WTSN-002')
    Check 'an issued serial cannot be issued twice' ((Shows $r 'this serial number is not found') -and (Count 3000) -eq 1) (AllErrors $r)
    $r = Save "/SalesInvoice/Edit/$sale" (SaleForm 'WT-SNS1' 'WTSN-002')
    Check 'the invoice re-saves with its own serial' ($r.Content -match 'Updated Successfully' -and (SerialNos $sale) -eq 'WTSN-002') (AllErrors $r)

    # ---------------------------------------------------------------- the bill once its serial is issued
    $p = $pass; $f = $fail; $V = $asBill.Clone(); . $lib; $pass = $p; $fail = $f
    $t = Token (Get "/PurchaseBill/Delete/$b1").Content
    $r = Post "/PurchaseBill/Delete/$b1" @{ __RequestVerificationToken = $t }
    Check 'delete refused: "Serial No Issued"' ($r.Content -match 'Serial No Issued' -and [int](Scalar "select count(*) from fl_header where hid = $b1") -eq 1)
    $r = Save "/PurchaseBill/Edit/$b1" (BillForm 'WT-SNB1' "WTSN-001`nWTSN-005`nWTSN-004")
    Check 'edit dropping the issued serial refused ("Serial Number Issued Please check")' ((Shows $r 'Serial Number Issued Please check: WTSN-002') -and (SerialNos $b1) -eq 'WTSN-001,WTSN-002,WTSN-004') (AllErrors $r)
    $r = Save "/PurchaseBill/Edit/$b1" (BillForm 'WT-SNB1' "WTSN-001`nWTSN-002`nWTSN-004") 'suspend'
    Check 'suspend refused: "Serial No Issued Cannot Be Suspended"' ($r.Content -match 'Serial No Issued Cannot Be Suspended' -and (SerialNos $b1) -eq 'WTSN-001,WTSN-002,WTSN-004') (AllErrors $r)

    # ---------------------------------------------------------------- deletes free the serials
    $p = $pass; $f = $fail; $V = $asSale.Clone(); . $lib; $pass = $p; $fail = $f
    $t = Token (Get "/SalesInvoice/Delete/$sale").Content
    $r = Post "/SalesInvoice/Delete/$sale" @{ __RequestVerificationToken = $t }
    Check 'deleting the invoice removes its issue row' ($r.Content -match 'Deleted Successfully' -and [int](Scalar "select count(*) from fl_snotracking where fserialno = 'WTSN-002' and fstype = 1") -eq 0)
    $p = $pass; $f = $fail; $V = $asBill.Clone(); . $lib; $pass = $p; $fail = $f
    $t = Token (Get "/PurchaseBill/Delete/$b1").Content
    $r = Post "/PurchaseBill/Delete/$b1" @{ __RequestVerificationToken = $t }
    Check 'then the bill deletes, with its serials' ($r.Content -match 'Deleted Successfully' -and [int](Scalar "select count(*) from fl_snotracking where fserialno like 'WTSN-%'") -eq 0)

    # ---------------------------------------------------------------- setting off: no serials asked
    Db "update fl_inventorysettings set fenableserialno = 0" | Out-Null
    $r = Save '/PurchaseBill/Create' (BillForm 'WT-SNB3' '')
    Check 'with "Enable Serial No" off the bill saves without serials, and the form has no S/N button' ((Count 1) -eq 1 -and (Get '/PurchaseBill/Create').Content -notmatch 'serial-btn') (AllErrors $r)
}
finally {
    Db "update fl_inventorysettings set fenableserialno = $setting" | Out-Null
    Db $serialCleanup | Out-Null
    Db $billCleanup | Out-Null; Db $saleCleanup | Out-Null
    $same = $true
    foreach ($pair in @(@($beforeBill, (Db $billSnapshot)), @($beforeSale, (Db $saleSnapshot)))) {
        foreach ($col in $pair[0].Columns.ColumnName) { if ("$($pair[0].Rows[0][$col])" -ne "$($pair[1].Rows[0][$col])") { $same = $false; "      changed: $col $($pair[0].Rows[0][$col]) -> $($pair[1].Rows[0][$col])" } }
    }
    Check 'all voucher, stock, archive and user tables identical after cleanup' $same
    Check 'fl_snotracking and the setting as before' ([int](Scalar "select count(*) from fl_snotracking") -eq $serialsBefore -and [int](Scalar "select top 1 isnull(fenableserialno, 0) from fl_inventorysettings") -eq $setting)
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
