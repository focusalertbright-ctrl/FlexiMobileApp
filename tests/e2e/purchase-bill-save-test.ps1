# Parity test for the web Purchase Bill save: re-enters the desktop's reference bills 13-17 (see
# docs/migration/reference/purchase-bill-*) through the web and compares every row with the desktop's rows.
$V = @{ Vind = 1; Route = '/PurchaseBill'; Users = 9106..9108 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')

# Desktop reference bills (fl_header.hid): 106 = bill 13 after its edit (3 lines, discount + packing),
# 108 = bill 15 (Apple in Mtr x2), 109 = bill 16 (manual round-off +0.26), 110 = bill 17 (suspended),
# 107 = bill 14 (IGST, other state; deleted by the desktop, so compared with its fl_*delete archive).
function Ref($no) { [int](Scalar "select hid from fl_header where vind = 1 and vno = '$no'") }
$b13 = Ref '13'; $b15 = Ref '15'; $b16 = Ref '16'; $b17 = Ref '17'
$b14 = [int](Scalar "select max(hid) from fl_headerdelete where vind = 1 and vno = '14'")

$before = Db $snapshotSql
Db $cleanup | Out-Null
$pw = @{}
$pw[9106] = NewUser 9106 'Buyer' 'Purchase Bill,view;Purchase Bill,add;Purchase Bill,edit;Purchase Bill,delete;Purchase Bill,suspend;'
$pw[9107] = NewUser 9107 'BuyerViewer' 'Purchase Bill,view;'
$pw[9108] = NewUser 9108 'SalesOnly' 'Sales Invoice,view;Sales Invoice,add;'

try {
    Check 'desktop reference bills present' ($b13 -gt 0 -and $b15 -gt 0 -and $b16 -gt 0 -and $b17 -gt 0 -and $b14 -gt 0) "13=$b13 15=$b15 16=$b16 17=$b17 14(archived)=$b14"

    # ---------------------------------------------------------------- rights
    UseJar 'viewer'; Login 'webtest_buyerviewer' $pw[9107] | Out-Null
    Check 'view-only user: create refused' ((Get '/PurchaseBill/Create').StatusCode -eq 403)
    UseJar 'sales'; Login 'webtest_salesonly' $pw[9108] | Out-Null
    Check 'sales rights do not open purchase bills' ((Get '/PurchaseBill/Create').StatusCode -eq 403)

    UseJar 'buyer'; Login 'webtest_buyer' $pw[9106] | Out-Null
    $page = Get '/PurchaseBill/Create'
    Check 'create form: Supplier from Sundry Creditors, Freight column, manual Round Off field' ($page.StatusCode -eq 200 -and $page.Content -match '>Supplier \*<' -and $page.Content -match 'value="VendorA(?: \([^)]*\))?" data-id="32"' -and $page.Content -match '>Freight<' -and $page.Content -match 'id="Input_RoundOff"' -and $page.Content -match '>Supplier Bill No<')

    # ---------------------------------------------------------------- parity: create
    $appleBefore = Db "select fqtyr, fval from fl_stock where fprodid = 3 and fDate = '2026-10-01' and fwarehouse = 0"
    $cases = @(
        @{ hid = $b13; no = 'WT-P13'; what = '3 lines, discount + packing (bill 13 as edited)' },
        @{ hid = $b15; no = 'WT-P15'; what = 'unit conversion Mtr x2, stock in base units (bill 15)' },
        @{ hid = $b16; no = 'WT-P16'; what = 'manual round-off +0.26 (bill 16)' }
    )
    foreach ($case in $cases) {
        $r = Save '/PurchaseBill/Create' (ReferenceForm $case.hid $case.no)
        $web = WebHid $case.no
        Check "saved: $($case.what)" ($web -gt 0 -and $r.Content -match 'Saved Successfully') (@(Errors $r) + "status $($r.StatusCode) $($r.Path)")
        if ($web -gt 0) { CompareVoucher $case.no $case.hid $web }
    }
    $r = Save '/PurchaseBill/Create' (ArchivedForm $b14 'WT-P14')
    $web = WebHid 'WT-P14'
    Check 'saved: IGST from another state (bill 14, rebuilt from the desktop archive)' ($web -gt 0 -and $r.Content -match 'Saved Successfully') (Errors $r)
    if ($web -gt 0) { CompareArchived 'WT-P14' $b14 $web }

    $s = Db "select fqtyr, fval from fl_stock where fprodid = 3 and fDate = '2026-10-01' and fwarehouse = 0"
    Check 'stock in: the web bill adds 200 Pcs (100 Mtr x2) worth 35000 to Apple''s receipts' ($s.Rows.Count -eq 1 -and [double]$s.Rows[0].fqtyr -eq ([double]$appleBefore.Rows[0].fqtyr + 200) -and [double]$s.Rows[0].fval -eq ([double]$appleBefore.Rows[0].fval + 35000)) "before fqtyr=$($appleBefore.Rows[0].fqtyr) fval=$($appleBefore.Rows[0].fval); after fqtyr=$($s.Rows[0].fqtyr) fval=$($s.Rows[0].fval)"

    # ---------------------------------------------------------------- suspend
    $r = Save '/PurchaseBill/Create' (ReferenceForm $b17 'WT-P17') 'suspend'
    $web = WebHid 'WT-P17'
    Check 'suspend saves the bill' ($web -gt 0 -and $r.Content -match 'Suspended WT-P17') (Errors $r)
    if ($web -gt 0) { CompareVoucher 'WT-P17 (suspended)' $b17 $web }

    # ---------------------------------------------------------------- freight (no desktop reference: checked against the grid formulas)
    $r = Save '/PurchaseBill/Create' (ReferenceForm $b15 'WT-PFR' @{ 'Input.Lines[0].Entries[ffreightper]' = '150' })
    $fr = Db "select d.fgross, d.fstockvalue, s.ffreightper, s.ffrieightval, s.ftaxableval, s.fcgstval, f.fscreenvalue16 net from fl_data d join fl_screendata s on s.fscreenid = d.fbid join fl_screenfooter f on f.fscreenid = d.fhid where d.fhid = $(WebHid 'WT-PFR')"
    $x = $fr.Rows[0]
    Check 'freight (Value column) adds to taxable and net; stock value stays = gross (fstockvalue=fgross)' ($fr.Rows.Count -eq 1 -and $x.ffrieightval -eq 150 -and $x.ftaxableval -eq ($x.fgross + 150) -and $x.fstockvalue -eq $x.fgross -and [double]$x.net -eq ($x.ftaxableval + 2 * $x.fcgstval)) "gross=$($x.fgross) freight=$($x.ffrieightval) taxable=$($x.ftaxableval) cgst=$($x.fcgstval) net=$($x.net) sv=$($x.fstockvalue)"

    # ---------------------------------------------------------------- edit: one line -> bill 13 as edited on the desktop
    $one = ReferenceForm $b13 'WT-PEDIT' | Where-Object { $_[0] -notmatch 'Lines\[[12]\]' }
    $r = Save '/PurchaseBill/Create' $one
    $editHid = WebHid 'WT-PEDIT'
    $oldRef = Scalar "select b.fRef from fl_billadjust b join fl_data d on d.fbid=b.fRefId where d.fhid=$editHid"
    $r = Save "/PurchaseBill/Edit/$editHid" (ReferenceForm $b13 'WT-PEDIT')
    Check 'edit saved' ($r.Content -match 'Saved Successfully: WT-PEDIT') (Errors $r)
    CompareVoucher 'WT-PEDIT (edited)' $b13 $editHid
    Check 'edit keeps the bill reference (same supplier)' ((Scalar "select b.fRef from fl_billadjust b join fl_data d on d.fbid=b.fRefId where d.fhid=$editHid") -eq $oldRef)

    # ---------------------------------------------------------------- no stock check for stock coming in
    $r = Save '/PurchaseBill/Create' (ReferenceForm $b15 'WT-PBIG' @{ 'Input.Lines[0].Quantity' = '99999' })
    Check 'large purchase quantity saves without a stock warning' ((WebHid 'WT-PBIG') -gt 0 -and $r.Content -notmatch 'enough stock') (Errors $r)

    # ---------------------------------------------------------------- automatic number (no prefix: plain numbers)
    $next = [string]([int](Scalar "select max(cast(vno as int)) from fl_header where vind = 1 and ffinid = 1 and vno not like '%[^0-9]%'") + 1)
    $r = Save '/PurchaseBill/Create' (ReferenceForm $b15 '')
    Check 'blank number refused (no document number, no voucher)' ($r.Content -match 'Enter the [^<]+' -and (WebHid $next) -eq 0) (Errors $r)
    $r = Save '/PurchaseBill/Create' (ReferenceForm $b15 $next @{ 'Input.SuggestedNumber' = $next })
    Check "suggested number kept -> next plain number ($next), test numbers ignored" ((WebHid $next) -gt 0 -and $r.Content -match "Saved Successfully: $next") (Errors $r)

    # ---------------------------------------------------------------- delete
    $del = WebHid 'WT-P15'
    $t = Token (Get "/PurchaseBill/Delete/$del").Content
    $r = Post "/PurchaseBill/Delete/$del" @{ __RequestVerificationToken = $t }
    Check 'delete: removed and archived' ($r.Content -match 'Deleted Successfully' -and [int](Scalar "select count(*) from fl_header where hid=$del") -eq 0 -and [int](Scalar "select count(*) from fl_headerdelete where hid=$del and fuserid=9106") -eq 1 -and [int](Scalar "select count(*) from fl_datadelete where fhid=$del") -eq 1)
    $s = Db "select s.fqtyr, s.fval, (select isnull(sum(fpostqty), 0) from fl_data where fprodid = 3 and fdate = '2026-10-01' and fwarehouse = 0 and fpostqty > 0 and finvupdate = 1 and fsuspendflg = 0) q, (select isnull(sum(fstockvalue), 0) from fl_data where fprodid = 3 and fdate = '2026-10-01' and fwarehouse = 0 and fpostqty > 0 and finvupdate = 1 and fsuspendflg = 0) v from fl_stock s where s.fprodid = 3 and s.fDate = '2026-10-01' and s.fwarehouse = 0"
    Check 'delete: stock recomputed from the remaining rows (received qty and value)' ([double]$s.Rows[0].fqtyr -eq [double]$s.Rows[0].q -and [double]$s.Rows[0].fval -eq [double]$s.Rows[0].v -and [int](Scalar "select count(*) from fl_data where fhid=$del") -eq 0) "fqtyr=$($s.Rows[0].fqtyr) rows=$($s.Rows[0].q)"
}
finally {
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'all voucher, stock, archive and user tables identical after cleanup' $same
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
