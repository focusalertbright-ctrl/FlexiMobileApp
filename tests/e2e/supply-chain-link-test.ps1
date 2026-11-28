# Supply chain Link (frm_salinv btn_link â†’ frm_pending, Isearchorder; Admin â€º Supply Chain Settings): a sales order saved
# with "Sales Order with Sales Invoice" enabled gives each line a link id (flink1 = MAX + 1, UpdateSupplyLink); the sales
# invoice's Link window lists what is still pending (order quantity less the invoices' quantities on the link), a linked
# invoice line keeps the id, and the save checks the rules - Customer Only, "Link Cannot be Exceed the Value" with the
# tolerance, Mandatory - and "Document Cannot be edited after link is enable" locks the order. The order is built from the
# company's sales order 1 and the invoice from sales invoice 2 (its line changed to the order's product).
# fl_supplychainsetting is restored exactly; every voucher is removed afterwards.
$lib = Join-Path $PSScriptRoot 'lib\voucher-parity.ps1'
$asOrder = @{ Vind = 3301; Route = '/SalesOrder'; Users = 9151..9151 }
$asSale = @{ Vind = 3000; Route = '/SalesInvoice'; Users = 9151..9151 }
$V = $asSale.Clone(); . $lib
$saleCleanup = $cleanup; $saleSnapshot = $snapshotSql
$V = $asOrder.Clone(); . $lib
$orderCleanup = $cleanup; $orderSnapshot = $snapshotSql
# (The test user goes once, after both voucher types' rows.)
$saleVouchers = ($saleCleanup -split "`n" | Where-Object { $_ -notmatch 'from fl_(logindetails|user|role) ' }) -join "`n"

$order1 = [int](Scalar "select isnull(min(hid), 0) from fl_header where vind = 3301 and vno = '1'")
$sale2 = [int](Scalar "select isnull(min(hid), 0) from fl_header where vind = 3000 and vno = '2'")
$orderLine = (Db "select fprodid, funit, ftax, frate, fdebitacc from fl_data where fhid = $order1 and ffirstrowflag = 0").Rows[0]
$customer = (Db "select fmasterid id, fname name from fl_customermaster where fmasterid = $($orderLine.fdebitacc)").Rows[0]
$other = (Db "select top 1 d.fdebitacc id, c.fname name from fl_data d join fl_customermaster c on c.fmasterid = d.fdebitacc where d.fvchindex = 3000 and d.fdebitacc not in (0, $($customer.id)) and d.fsuspendflg = 0 group by d.fdebitacc, c.fname order by count(*) desc").Rows[0]
$beforeOrder = Db $orderSnapshot; $beforeSale = Db $saleSnapshot
Db $saleVouchers | Out-Null; Db $orderCleanup | Out-Null
Db "if object_id('fl_supplychainsetting_wlbak') is not null drop table fl_supplychainsetting_wlbak; select * into fl_supplychainsetting_wlbak from fl_supplychainsetting" | Out-Null
$rowsBefore = Db "select * from fl_supplychainsetting order by fmasterid"
$pw = NewUser 9151 'LinkClerk' 'Sales Order,view;Sales Order,add;Sales Order,edit;Sales Order,delete;Sales Invoice,view;Sales Invoice,add;Sales Invoice,edit;Sales Invoice,delete;'

# Flow 2 (Sales Order with Sales Invoice) with the given rules; no other flow.
function Rule([hashtable]$r) {
    $v = @{ customer = 0; cost = 0; warehouse = 0; product = 0; locked = 0; mandatory = 0; exceed = 0; tolerance = 0; enable = 1 }
    foreach ($k in $r.Keys) { $v[$k] = $r[$k] }
    Db "delete from fl_supplychainsetting; insert into fl_supplychainsetting values (1, $($v.customer), $($v.cost), $($v.warehouse), $($v.locked), N'fqty', $($v.tolerance), $($v.mandatory), $($v.exceed), $($v.enable), 2, 0, 0, 0, 0, '', '', '', '', '', $($v.product))" | Out-Null
}
function AllErrors($r) { @(Errors $r) + @([regex]::Matches($r.Content, '<span class="text-danger small">([^<]+)</span>') | ForEach-Object { $_.Groups[1].Value }) }
function Shows($r, $text) { (AllErrors $r) -match [regex]::Escape($text) }
function Count($vind) { [int](Scalar "select count(*) from fl_header where vind = $vind and fuserid = 9151") }
function Last($vind) { [int](Scalar "select isnull(max(hid), 0) from fl_header where vind = $vind and fuserid = 9151") }
function Vno($hid) { [string](Scalar "select vno from fl_header where hid = $hid") }
# The helpers read $V (the voucher type's side tables) when called: switching type is switching $V.
function UseType($t) { $c = $t.Clone(); $c.Extra = "fl_extrabody$($c.Vind)"; $c.Custom = "fl_customheader$($c.Vind)"; $c.UserMin = 9151; $c.UserMax = 9151; $script:V = $c }
function UseOrder { UseType $asOrder }
function UseSale { UseType $asSale }
function OrderForm($qty, $links = @{}) {
    $o = @{ 'Input.Lines[0].Quantity' = $qty }
    foreach ($k in $links.Keys) { $o["Input.Lines[0].Links[$k]"] = "$($links[$k])" }
    ReferenceForm $order1 'WT-LO' $o
}
# Sales invoice 2 with one line of the order's product, the customer on the line (the company's settings put it in the
# body) and the link given.
function SaleForm($qty, $link, $party = $customer) {
    ReferenceForm $sale2 'WT-LS' @{
        'Input.Lines[0].ProductId' = "$($orderLine.fprodid)"; 'Input.Lines[0].UnitId' = "$($orderLine.funit)"; 'Input.Lines[0].TaxId' = "$($orderLine.ftax)"
        'Input.Lines[0].Rate' = (Inv $orderLine.frate); 'Input.Lines[0].Quantity' = $qty; 'Input.Lines[0].Links[1]' = "$link"
        'Input.Lines[0].PartyId' = "$($party.id)"; 'Input.Lines[0].PartyText' = "$($party.name)".Trim(); 'Input.UpdateStock' = 'false'
    }
}
function Pending($link, $party = $customer.id, $id = 0) {
    $json = (Get "/SalesInvoice/Links?flow=2&id=$id&party=$party&costCenter=0&warehouse=0&product=0").Content | ConvertFrom-Json
    # (A list's .error is one $null per row - truthy from two rows on - so test for the property itself.)
    if ($json -isnot [array] -and $json.PSObject.Properties['error']) { return $json.error }
    $row = @($json | Where-Object { $_.link -eq $link })
    if ($row.Count) { $row[0] } else { $null }
}

try {
    Check 'company sales order 1 and sales invoice 2 present, and another customer' ($order1 -gt 0 -and $sale2 -gt 0 -and $other)
    UseJar 'linkclerk'; Login 'webtest_linkclerk' $pw | Out-Null

    # ---------------------------------------------------------------- forms
    Rule @{ enable = 0 }
    Check 'flow switched off: no Link button on the invoice' ((Get '/SalesInvoice/Create').Content -notmatch 'id="link-dialog"')
    Rule @{ customer = 1; exceed = 1; locked = 1 }
    $page = (Get '/SalesInvoice/Create').Content
    Check 'flow on: the invoice has the Link button, a Link button per line and the Link window' ($page -match 'id="link-lines"' -and $page -match 'class="btn btn-sm btn-outline-primary link-line"' -and $page -match 'id="link-dialog"' -and $page -match '"links":\{"url":"/SalesInvoice/Links","columns":\[1,2\],"tabs":\[\{"flow":2,"title":"Sales Order","column":1,"cannotExceed":true')
    Check 'each invoice line carries its link ids (flink1, flink2)' ($page -match 'data-name="Links\[1\]"' -and $page -match 'data-name="Links\[2\]"')
    UseOrder
    Check 'the order (the source) has no Link button' ((Get '/SalesOrder/Create').Content -notmatch 'id="link-dialog"')

    # ---------------------------------------------------------------- the order gets link ids
    $maxBefore = [int](Scalar 'select isnull(max(flink1), 0) from fl_data')
    $r = Save '/SalesOrder/Create' (OrderForm '10' @{ 1 = 777777 })
    $order = Last 3301
    $link = [int](Scalar "select flink1 from fl_data where fhid = $order and ffirstrowflag = 0")
    Check 'order saved; its line gets the next link id (MAX(flink1) + 1), a posted id of no stored line ignored' ($order -gt 0 -and $r.Content -match 'Saved Successfully' -and $link -eq $maxBefore + 1) (@(AllErrors $r) + "link=$link max before=$maxBefore")
    $orderNo = Vno $order

    # ---------------------------------------------------------------- the Link window's list
    UseSale
    $p = Pending $link
    Check 'pending: the order line with its quantity, product, rate and "SOrd-<no>"' ($p -and $p.quantity -eq 10 -and $p.productId -eq $orderLine.fprodid -and $p.rate -eq $orderLine.frate -and $p.status -eq "SOrd-$orderNo") ($p | ConvertTo-Json -Compress)
    Check 'Customer Only: no customer chosen - says so' ((Pending $link 0) -match 'Select the customer first')
    Check 'Customer Only: another customer does not see it' ($null -eq (Pending $link $other.id))

    # ---------------------------------------------------------------- invoice save checks
    $r = Save '/SalesInvoice/Create' (SaleForm '12' $link)
    Check 'Link Cannot be Exceed the Value: 12 of 10 refused' ((Shows $r 'Exceed the Quantity Value') -and (Count 3000) -eq 0) (AllErrors $r)
    Rule @{ customer = 1; exceed = 1; locked = 1; tolerance = 2 }
    $r = Save '/SalesInvoice/Create' (SaleForm '12.5' $link)
    Check 'with tolerance 2: 12.5 still refused' ((Shows $r 'Exceed the Quantity Value') -and (Count 3000) -eq 0) (AllErrors $r)
    Rule @{ customer = 1; exceed = 1; locked = 1 }
    $r = Save '/SalesInvoice/Create' (SaleForm '4' $link $other)
    Check 'Customer Only: a line of another customer refused' ((Shows $r 'is for another customer') -and (Count 3000) -eq 0) (AllErrors $r)
    $r = Save '/SalesInvoice/Create' (SaleForm '4' 999999)
    Check 'a link to no order line refused' ((Shows $r 'no longer exists') -and (Count 3000) -eq 0) (AllErrors $r)

    $r = Save '/SalesInvoice/Create' (SaleForm '4' $link)
    $sale = Last 3000
    Check 'invoice of 4 linked: saved, its line holds the order''s link id (flink1)' ($sale -gt 0 -and $r.Content -match 'Saved Successfully' -and [int](Scalar "select flink1 from fl_data where fhid = $sale and ffirstrowflag = 0") -eq $link) (AllErrors $r)
    Check 'pending now 6' ((Pending $link).quantity -eq 6)
    Check 'editing the invoice: its own 4 count as pending again (10)' ((Pending $link $customer.id $sale).quantity -eq 10)
    $edit = (Get "/SalesInvoice/Edit/$sale").Content
    Check 'invoice edit form: the line shows "SOrd-<no>" and keeps the link id' ($edit -match ">SOrd-$orderNo</button>" -and $edit -match "name=`"Input.Lines\[0\].Links\[1\]`"[^>]* value=`"$link`"") (@(
        [regex]::Matches($edit, '<button[^>]*link-line[^>]*>[^<]*</button>') | ForEach-Object { $_.Value }) + @([regex]::Matches($edit, '<input[^>]*Links\[1\][^>]*>') | ForEach-Object { $_.Value }))
    $r = Save "/SalesInvoice/Edit/$sale" (SaleForm '10' $link)
    Check 'invoice updated to 10 (all of the order): allowed, link kept' ($r.Content -match 'Updated Successfully' -and [int](Scalar "select flink1 from fl_data where fhid = $sale and ffirstrowflag = 0") -eq $link) (AllErrors $r)
    Check 'nothing pending on the order line any more' ($null -eq (Pending $link))

    # ---------------------------------------------------------------- the order is locked
    UseOrder
    $r = Save "/SalesOrder/Edit/$order" (OrderForm '10' @{ 1 = $link })
    Check 'Document Cannot be edited after link is enable: the order cannot be changed' ($r.Content -match 'Not allowed to change')
    $t = Token (Get "/SalesOrder/Delete/$order").Content
    $r = Post "/SalesOrder/Delete/$order" @{ __RequestVerificationToken = $t }
    Check '... nor deleted' ($r.Content -match 'Not allowed to delete' -and [int](Scalar "select count(*) from fl_header where hid = $order") -eq 1)
    Rule @{ customer = 1; exceed = 1 }
    $r = Save "/SalesOrder/Edit/$order" (OrderForm '12' @{ 1 = $link })
    Check 'not locked: the order is updated and its line keeps its link id' ($r.Content -match 'Updated Successfully' -and [int](Scalar "select flink1 from fl_data where fhid = $order and ffirstrowflag = 0") -eq $link) (AllErrors $r)
    UseSale
    Check 'the order raised to 12: 2 pending again' ((Pending $link).quantity -eq 2)

    # ---------------------------------------------------------------- mandatory
    Rule @{ mandatory = 1 }
    $r = Save '/SalesInvoice/Create' (SaleForm '1' 0)
    Check 'Mandatory: a line without a link refused' ((Shows $r 'link it to a Sales Order') -and (Count 3000) -eq 1) (AllErrors $r)
    Rule @{ enable = 0; mandatory = 1 }
    $r = Save '/SalesInvoice/Create' (SaleForm '1' 0)
    Check 'flow switched off: no link needed' ($r.Content -match 'Saved Successfully' -and (Count 3000) -eq 2) (AllErrors $r)

    # ---------------------------------------------------------------- an order saved before the flow was enabled
    # Web only: its line has no link id, yet it is pending (keyed by its fbid negated) and gets the id when an invoice
    # linked to it is saved. Product Only does not hide it from the Link button (the line brings the product in).
    UseOrder
    Rule @{ enable = 0 }
    $r = Save '/SalesOrder/Create' (OrderForm '5')
    $order2 = Last 3301
    $bid2 = [int](Scalar "select fbid from fl_data where fhid = $order2 and ffirstrowflag = 0 and fprodid <> 0")
    Check 'order saved with the flow off: its line has no link id' ($order2 -ne $order -and $bid2 -gt 0 -and [int](Scalar "select flink1 from fl_data where fbid = $bid2") -eq 0) (AllErrors $r)
    UseSale
    Rule @{ customer = 1; exceed = 1; product = 1 }
    $p = Pending (-$bid2)
    Check 'flow on (Product Only, no product yet): the order is pending, keyed by its line' ($p -and $p.quantity -eq 5 -and $p.status -eq "SOrd-$(Vno $order2)") ($p | ConvertTo-Json -Compress)
    $r = Save '/SalesInvoice/Create' (SaleForm '6' (-$bid2))
    Check 'Link Cannot be Exceed the Value: 6 of 5 refused' ((Shows $r 'Exceed the Quantity Value') -and (Count 3000) -eq 2) (AllErrors $r)
    $maxBefore = [int](Scalar 'select isnull(max(flink1), 0) from fl_data')
    $r = Save '/SalesInvoice/Create' (SaleForm '3' (-$bid2))
    $sale3 = Last 3000
    $given = [int](Scalar "select flink1 from fl_data where fbid = $bid2")
    Check 'invoice of 3 linked: the order line gets the next link id and the invoice line holds it' ($r.Content -match 'Saved Successfully' -and $given -eq $maxBefore + 1 -and [int](Scalar "select flink1 from fl_data where fhid = $sale3 and ffirstrowflag = 0") -eq $given) (@(AllErrors $r) + "given=$given max before=$maxBefore")
    Check '2 pending on it now, under its link id' ((Pending $given).quantity -eq 2 -and $null -eq (Pending (-$bid2)))
}
finally {
    Db "delete from fl_supplychainsetting; insert into fl_supplychainsetting select * from fl_supplychainsetting_wlbak; drop table fl_supplychainsetting_wlbak" | Out-Null
    Db $saleVouchers | Out-Null; Db $orderCleanup | Out-Null
    $rowsAfter = Db "select * from fl_supplychainsetting order by fmasterid"
    Check 'fl_supplychainsetting restored exactly' (($rowsBefore.Rows | ForEach-Object { $_.ItemArray -join '|' }) -join "`n" -eq ($rowsAfter.Rows | ForEach-Object { $_.ItemArray -join '|' }) -join "`n")
    foreach ($s in @(@($orderSnapshot, $beforeOrder, 'order'), @($saleSnapshot, $beforeSale, 'invoice'))) {
        $after = Db $s[0]; $same = $true
        foreach ($col in $s[1].Columns.ColumnName) { if ("$($s[1].Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($s[1].Rows[0][$col]) -> $($after.Rows[0][$col])" } }
        Check "$($s[2]) tables identical after cleanup" $same
    }
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
