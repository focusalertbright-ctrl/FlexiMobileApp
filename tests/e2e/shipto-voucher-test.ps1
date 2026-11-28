# Add Shipping / Ship To on vouchers (frm_salinv chkb_add_shipping + ICommonFunctions.Loadshiptomaster):
# the Ship To box is used only when Add Shipping is ticked, lists only the ship-to records configured for the selected
# customer in Ship To Master (fl_shiptomaster.fcustid, non-group), is required when ticked ("Please select shipto"),
# and unticked saves ship to 0. Purchase-side vouchers have no Add Shipping. Saved invoices reload ticked when fshipto <> 0.
$V = @{ Vind = 3000; Route = '/SalesInvoice'; Users = 9161..9162 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')

$before = Db $snapshotSql
Db $cleanup | Out-Null
try {
    $pw = NewUser 9161 'Shipper' 'Sales Invoice,view;Sales Invoice,add;Sales Invoice,edit;Sales Invoice,delete;Purchase Bill,view;Purchase Bill,add;'
    UseJar 'shipper'
    $login = Login 'webtest_shipper' $pw
    Check 'login' ($login.StatusCode -eq 200 -and $login.Path -eq '/') "$($login.StatusCode) $($login.Path)"

    # A customer with ship-to records, one of them for another customer, and one without any.
    $cust = Db "select top 1 s.fcustid c from fl_shiptomaster s join fl_customermaster m on m.fmasterid = s.fcustid where s.fIsGrp = 0 and s.fmasterid <> 0 order by s.fmasterid"
    if ($cust.Rows.Count -eq 0) { throw 'No customer with a ship-to record in Ship To Master: add one to run this test.' }
    $custId = [int]$cust.Rows[0].c
    $own = @((Db "select fmasterid from fl_shiptomaster where fcustid = $custId and fIsGrp = 0 and fmasterid <> 0").Rows | ForEach-Object { [int]$_.fmasterid })
    $foreign = [int](Scalar "select isnull(min(fmasterid), 0) from fl_shiptomaster where fcustid <> $custId and fIsGrp = 0 and fmasterid <> 0")
    $noShip = [int](Scalar "select fdebitacc from fl_data where fhid = 61 and ffirstrowflag = 0")

    # ---- the list follows the customer
    $p = (Get "/SalesInvoice/Party/$custId").Content | ConvertFrom-Json
    $listed = @($p.shipTos | ForEach-Object { [int]$_.id })
    Check "customer $custId lists only its own ship-to records ($($own -join ', '))" ((($listed | Sort-Object) -join ',') -eq (($own | Sort-Object) -join ','))  "listed $($listed -join ', ')"
    if ($foreign -gt 0) { Check "another customer's ship to ($foreign) is not offered" ($listed -notcontains $foreign) }
    $p2 = (Get "/SalesInvoice/Party/$noShip").Content | ConvertFrom-Json
    Check 'customer without ship-to records lists none' (@($p2.shipTos).Count -eq 0) "$(@($p2.shipTos).Count)"

    # ---- new invoice: Add Shipping default from the settings (fshiptodef)
    $page = Get '/SalesInvoice/Create'
    $def = "$(Scalar "select fshiptodef from fl_salesinvoicetransactionsettings where fvoucherindex = 3000")"
    $ticked = $page.Content -match 'id="Input_AddShipping"[^>]*checked'
    Check "Add Shipping default follows fshiptodef ($def)" ($ticked -eq ($def -ne '0'))
    Check 'Ship To box greyed out (not posted) while Add Shipping is unticked' ($ticked -or $page.Content -match '<select id="Input_ShipToId"[^>]*disabled')
    Check 'no customer yet: the Ship To box has no records' ($page.Content -notmatch '<select id="Input_ShipToId"[^>]*>\s*<option value="0">[^<]*</option>\s*<option')

    $partyFields = @{ 'Input.PartyId' = "$custId"; 'Input.PartyText' = ''; 'Input.PlaceOfSupplyId' = "$(Scalar "select isnull(fstate, 0) from fl_customermaster where fmasterid = $custId")" }
    function Form($number, $extra) { $o = @{} + $partyFields; foreach ($k in $extra.Keys) { $o[$k] = $extra[$k] }; ReferenceForm 61 $number $o }

    # ---- ticked: required, and must be one of the customer's
    $r = Save '/SalesInvoice/Create' (Form 'WT-SHIP1' @{ 'Input.AddShipping' = 'true'; 'Input.ShipToId' = '0' })
    Check 'ticked without a ship to: "Please select shipto"' ($r.Content -match 'Please select shipto' -and (WebHid 'WT-SHIP1') -eq 0) (Errors $r)
    if ($foreign -gt 0) {
        $r = Save '/SalesInvoice/Create' (Form 'WT-SHIP1' @{ 'Input.AddShipping' = 'true'; 'Input.ShipToId' = "$foreign" })
        Check "another customer's ship to refused" ($r.Content -match 'Select a ship to configured for this customer' -and (WebHid 'WT-SHIP1') -eq 0) (Errors $r)
    }
    $r = Save '/SalesInvoice/Create' (Form 'WT-SHIP1' @{ 'Input.AddShipping' = 'true'; 'Input.ShipToId' = "$($own[0])" })
    $hid = WebHid 'WT-SHIP1'
    Check "ticked with the customer's ship to saves it (fshipto = $($own[0]))" ($hid -gt 0 -and [int](Scalar "select fshipto from fl_data where fhid = $hid and ffirstrowflag = 0") -eq $own[0]) (Errors $r)
    if ($hid -gt 0) {
        $e = Get "/SalesInvoice/Edit/$hid"
        Check 'saved invoice reloads with Add Shipping ticked and its ship to selected' ($e.Content -match 'id="Input_AddShipping"[^>]*checked' -and $e.Content -match "<option value=`"$($own[0])`" selected=`"selected`"")
        $d = Get "/SalesInvoice/Details/$hid"
        $name = [System.Net.WebUtility]::HtmlEncode([string](Scalar "select fname from fl_shiptomaster where fmasterid = $($own[0])"))
        Check 'details show the ship to' ($d.Content.Contains($name))
    }

    # ---- unticked: ship to cleared even if one was posted
    $r = Save '/SalesInvoice/Create' (Form 'WT-SHIP2' @{ 'Input.AddShipping' = 'false'; 'Input.ShipToId' = "$($own[0])" })
    $hid2 = WebHid 'WT-SHIP2'
    Check 'unticked saves ship to 0' ($hid2 -gt 0 -and [int](Scalar "select fshipto from fl_data where fhid = $hid2 and ffirstrowflag = 0") -eq 0) (Errors $r)
    if ($hid2 -gt 0) { Check '... and reloads unticked' ((Get "/SalesInvoice/Edit/$hid2").Content -notmatch 'id="Input_AddShipping"[^>]*checked') }

    # ---- purchase side: no Add Shipping
    $pb = Get '/PurchaseBill/Create'
    Check 'Purchase Bill has no Add Shipping' ($pb.StatusCode -eq 200 -and $pb.Content -notmatch 'Input_AddShipping' -and $pb.Content -match 'name="Input.ShipToId" value="0"')
    $pp = (Get "/PurchaseBill/Party/$custId").Content | ConvertFrom-Json
    Check '... and offers no ship-to records' (@($pp.shipTos).Count -eq 0)
}
finally {
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'all voucher, bill, archive and user tables identical after cleanup' $same
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
