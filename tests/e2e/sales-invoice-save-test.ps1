# Parity test for the web Sales Invoice save: re-enters the desktop's reference invoices (TE-26-27-0002..0007,
# see docs/migration/reference) through the web and compares every row the web writes with the desktop's rows.
# Stock values are skipped: these references were valued before the purchase bills existed (average cost is
# verified against the desktop in the return suites).
$V = @{ Vind = 3000; Route = '/SalesInvoice'; Users = 9101..9103; IgnoreStockValue = $true }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')

$before = Db $snapshotSql
$dgvSettings = [string](Scalar "select fdgvsettings from fl_salesinvoicetransactionsettings where fvoucherindex = 3000")
Db $cleanup | Out-Null
$pw = @{}
$pw[9101] = NewUser 9101 'SalesClerk' 'Sales Invoice,view;Sales Invoice,add;Sales Invoice,edit;Sales Invoice,delete;Sales Invoice,suspend;'
$pw[9102] = NewUser 9102 'SalesStrict' 'Sales Invoice,view;Sales Invoice,add;Sales Invoice,alownegativestock;'
$pw[9103] = NewUser 9103 'SalesViewer' 'Sales Invoice,view;'

try {
    # ---------------------------------------------------------------- rights
    UseJar 'viewer'; Login 'webtest_salesviewer' $pw[9103] | Out-Null
    $r = Get '/SalesInvoice'
    Check 'view-only user: no New button, create refused' ($r.Content -notmatch '/SalesInvoice/Create' -and (Get '/SalesInvoice/Create').StatusCode -eq 403)

    UseJar 'clerk'; Login 'webtest_salesclerk' $pw[9101] | Out-Null
    # The references were entered with Packing visible; the company hides it now (on purpose). The grid follows the
    # settings, then Packing is shown for this run so the references can be re-entered, and restored in finally.
    $packingHidden = $dgvSettings -match 'DBname(\d+)=fpackingper,Fieldname\1=[^,]*,preload\1=[^,]*,view\1=Hidden'
    if ($packingHidden) {
        Check 'hidden grid column (Packing) is not on the form' ((Get '/SalesInvoice/Create').Content -notmatch '>\s*Packing1\s*<')
        $shown = [regex]::Replace($dgvSettings, '(DBname(\d+)=fpackingper,Fieldname\2=[^,]*,preload\2=[^,]*,view\2=)Hidden', '${1}Normal')
        Db "update fl_salesinvoicetransactionsettings set fdgvsettings = @s where fvoucherindex = 3000" @{ '@s' = $shown } | Out-Null
    }
    $page = Get '/SalesInvoice/Create'
    Check 'create form: settings-driven grid (captions as in Transaction Settings: Discount1, Packing1, no "%" added), customers from Sundry Debtors' ($page.StatusCode -eq 200 -and $page.Content -match '>\s*Discount1\s*<' -and $page.Content -match '>\s*Packing1\s*<' -and $page.Content -notmatch 'Discount1 %' -and $page.Content -match 'value="360 TOOLINGS(?: \([^)]*\))?" data-id="52"' -and $page.Content -notmatch '#52"' -and $page.Content -match 'id="Input_PartyText"' -and $page.Content -notmatch 'id="Input_RoundOff"')
    $bar = [regex]::Match($page.Content, '(?s)<div class="voucher-titlebar.*?</div>\s*</div>').Value
    Check 'Save / Cancel in the title bar (submitting the form), none at the bottom' ($bar -match 'form="voucher-form" name="submit" value="save"' -and $bar -match '>Cancel<' -and ([regex]::Matches($page.Content, 'value="save"')).Count -eq 1)
    Check 'mandatory fields have the red-border marker (number, date, due date, currency, customer, account, product, quantity)' ((@('Input_Number"[^>]*mandatory', 'id="Input_Date"[^>]*mandatory', 'id="Input_DueDate"[^>]*mandatory', 'id="Input_CurrencyId"[^>]*mandatory', 'id="Input_PartyText"[^>]*mandatory', 'id="Input_AccountId"[^>]*mandatory', 'product mandatory', 'qty mandatory') | Where-Object { $page.Content -notmatch $_ }).Count -eq 0)
    Check 'price book hidden and set to the Default price book (1), as the desktop' ($page.Content -notmatch 'id="Input_PriceBookId"' -and $page.Content -match 'type="hidden" name="Input.PriceBookId" value="1"')
    $inrRate = [double](Scalar "select fconvrate from fl_currency where currid = 1")
    Check "Conversion box shows the currency's rate ($inrRate), read-only" ($page.Content -match ('id="conversion"[^>]*readonly[^>]*value="' + [regex]::Escape($inrRate.ToString([Globalization.CultureInfo]::InvariantCulture)) + '"'))
    Check 'picking a customer gives its state for the place of supply (Craftsman: 27)' ((Get '/SalesInvoice/Party/349').Content -match '"state":27')
    $termsParty = Db "select top 1 fmasterid, fPayTerms from fl_customermaster where isnull(fPayTerms, 0) <> 0 order by fmasterid"
    if ($termsParty.Rows.Count) {
        $tp = $termsParty.Rows[0]
        Check "picking a customer gives its payment terms (account $($tp.fmasterid): $($tp.fPayTerms))" ((Get "/SalesInvoice/Party/$($tp.fmasterid)").Content -match "`"paymentTerms`":$($tp.fPayTerms)")
    }
    Check 'a customer without payment terms gives 0 (the box is left as it is)' ((Get '/SalesInvoice/Party/349').Content -match "`"paymentTerms`":$([int](Scalar "select isnull(fPayTerms, 0) from fl_customermaster where fmasterid = 349"))")
    $days = Db "select fmasterid, cast(fcreditdays as float) d from fl_paymentterms where fmasterid <> 0 and fcreditdays > 0"
    Check "create form carries each payment term's credit days for the due date ($($days.Rows.Count) terms)" (@($days.Rows | Where-Object { $page.Content -notmatch "`"$($_.fmasterid)`":$([double]$_.d)" }).Count -eq 0 -and $page.Content -match '"paymentTermDays":\{')
    $prod = Get '/SalesInvoice/Product/3'
    Check 'product lookup returns units with conversion (Apple: Pcs, Mtr x2)' ($prod.Content -match '"name":"Pcs","conversion":1' -and $prod.Content -match '"name":"Mtr","conversion":2')

    # ---------------------------------------------------------------- validation
    # A currency with a conversion rate other than 1: the desktop multiplies amounts by it, the web refuses (for now).
    try {
        Db "update fl_currency set fconvrate = 2 where currid = 1" | Out-Null
        $r = Save '/SalesInvoice/Create' (ReferenceForm 61 'WT-BAD')
        Check 'converted currency refused (enter it in the desktop app)' ((Errors $r) -match 'conversion 2' -and (WebHid 'WT-BAD') -eq 0) (Errors $r)
    } finally { Db "update fl_currency set fconvrate = @r where currid = 1" @{ '@r' = $inrRate } | Out-Null }
    Check 'currency rate restored' ([double](Scalar "select fconvrate from fl_currency where currid = 1") -eq $inrRate)
    $r = Save '/SalesInvoice/Create' (ReferenceForm 61 'WT-BAD' @{ 'Input.PlaceOfSupplyId' = '0' })
    Check 'place of supply required (none refused)' ((Errors $r) -match 'Please select place of supply' -and (WebHid 'WT-BAD') -eq 0) (Errors $r)
    $r = Save '/SalesInvoice/Create' (ReferenceForm 61 'WT-BAD' @{ 'Input.PartyId' = '0' })
    Check 'missing customer -> Please Select Values' ((Errors $r) -match 'Please Select Values' -and (WebHid 'WT-BAD') -eq 0) (Errors $r)
    $r = Save '/SalesInvoice/Create' (ReferenceForm 61 'WT-BAD' @{ 'Input.AccountId' = (Scalar "select fdebitacc from fl_data where fhid=61 and ffirstrowflag=0") })
    Check 'customer as sales account rejected' ((Errors $r) -match 'Please Select Values|Please change' -and (WebHid 'WT-BAD') -eq 0) (Errors $r)
    $r = Save '/SalesInvoice/Create' (ReferenceForm 61 'WT-BAD' @{ 'Input.DueDate' = '2026-08-01' })
    Check 'due date before date -> Duedate Error' ((Errors $r) -match 'Duedate Error' -and (WebHid 'WT-BAD') -eq 0) (Errors $r)
    $r = Save '/SalesInvoice/Create' (ReferenceForm 61 'WT-BAD' @{ 'Input.Date' = '2030-01-01'; 'Input.DueDate' = '2030-01-02' })
    Check 'date outside the financial year rejected' ((Errors $r) -match 'financial year' -and (WebHid 'WT-BAD') -eq 0) (Errors $r)
    $r = Save '/SalesInvoice/Create' (ReferenceForm 61 'WT-BAD' @{ 'Input.Lines[0].UnitId' = '999' })
    Check 'unit not of the product rejected' ((Errors $r) -match 'select (a|the) unit' -and (WebHid 'WT-BAD') -eq 0) (Errors $r)
    $r = Save '/SalesInvoice/Create' (ReferenceForm 61 'TE-26-27-0004')
    Check 'existing number -> Already Bill No Exists' ((Errors $r) -match 'Already Bill No Exists' -and [int](Scalar "select count(*) from fl_header where vno='TE-26-27-0004' and vind=3000") -eq 1) (Errors $r)

    # ---------------------------------------------------------------- parity: create (one per reference invoice)
    $cases = @(
        @{ hid = 61; no = 'WT-0004'; what = 'single line, CGST+SGST, payment terms (TE-26-27-0004)' },
        @{ hid = 60; no = 'WT-0003'; what = 'IGST, other state (TE-26-27-0003)' },
        @{ hid = 62; no = 'WT-0005'; what = 'round-off up (TE-26-27-0005)' },
        @{ hid = 59; no = 'WT-0002'; what = '3 lines, discount + packing, negative round-off (TE-26-27-0002)' },
        @{ hid = 64; no = 'WT-0007'; what = 'unit conversion Mtr x2 (TE-26-27-0007)' }
    )
    foreach ($case in $cases) {
        $form = ReferenceForm $case.hid $case.no
        # The IGST case is entered by the customer's name only (the search box), as without script.
        if ($case.hid -eq 60) { $form = ReferenceForm $case.hid $case.no @{ 'Input.PartyId' = '0'; 'Input.PartyText' = 'CRAFTSMAN AUTOMATION LIMITED - MH #349' } }
        $r = Save '/SalesInvoice/Create' $form
        $web = WebHid $case.no
        Check "saved: $($case.what)" ($web -gt 0 -and $r.Content -match 'Saved Successfully') (@(Errors $r) + "status $($r.StatusCode) $($r.Path)")
        if ($web -gt 0) { CompareVoucher $case.no $case.hid $web }
    }
    $s = Db "select s.fqtys from fl_stock s where s.fprodid = 3 and s.fDate = '2026-10-01' and s.fwarehouse = 0"
    Check 'stock in base units: Apple fl_stock = desktop (-22) plus web lines (-1 Pcs, -20 for 10 Mtr) = -43' ($s.Rows.Count -eq 1 -and [double]$s.Rows[0].fqtys -eq -43) "fqtys=$($s.Rows[0].fqtys)"

    # ---------------------------------------------------------------- suspend
    # Reference 63 was entered on Service Sales; the Sales A/c default (fcreditAccdef) is now the single account GST Sales,
    # so for this save the list is widened to the reference account's group and restored right after.
    $salesAccDef = "$(Scalar "select fcreditAccdef from fl_salesinvoicetransactionsettings where fvoucherindex = 3000")"
    Db "update fl_salesinvoicetransactionsettings set fcreditAccdef = (select fgrpid from fl_customermaster where fmasterid = (select top 1 fcreditacc from fl_data where fhid = 63 and ffirstrowflag = 0)) where fvoucherindex = 3000" | Out-Null
    try { $r = Save '/SalesInvoice/Create' (ReferenceForm 63 'WT-0006') 'suspend' }
    finally { Db "update fl_salesinvoicetransactionsettings set fcreditAccdef = @v where fvoucherindex = 3000" @{ '@v' = $salesAccDef } | Out-Null }
    $web = WebHid 'WT-0006'
    Check 'suspend saves the invoice' ($web -gt 0 -and $r.Content -match 'Suspended WT-0006') (Errors $r)
    if ($web -gt 0) { CompareVoucher 'WT-0006 (suspended)' 63 $web }

    # ---------------------------------------------------------------- edit: one line -> the desktop's edited TE-26-27-0002
    $one = ReferenceForm 59 'WT-EDIT' | Where-Object { $_[0] -notmatch 'Lines\[[12]\]' }
    $r = Save '/SalesInvoice/Create' $one
    $editHid = WebHid 'WT-EDIT'
    $oldBids = (Db "select fbid from fl_data where fhid=$editHid").fbid
    $oldRef = Scalar "select b.fRef from fl_billadjust b join fl_data d on d.fbid=b.fRefId where d.fhid=$editHid"
    $created = Scalar "select creationtime from fl_header where hid=$editHid"
    Start-Sleep -Seconds 1
    $r = Save "/SalesInvoice/Edit/$editHid" (ReferenceForm 59 'WT-EDIT')
    Check 'edit saved' ($r.Content -match 'Saved Successfully: WT-EDIT') (Errors $r)
    CompareVoucher 'WT-EDIT (edited)' 59 $editHid
    $newBids = (Db "select fbid from fl_data where fhid=$editHid").fbid
    Check 'edit re-inserts rows with new ids above the old ones; old rows gone' (@($newBids | Where-Object { $oldBids -contains $_ }).Count -eq 0 -and ($newBids | Measure-Object -Minimum).Minimum -gt ($oldBids | Measure-Object -Maximum).Maximum -and [int](Scalar "select count(*) from fl_screendata where fscreenid in ($($oldBids -join ','))") -eq 0)
    Check 'edit keeps the bill reference (same customer) and the creation time' ((Scalar "select b.fRef from fl_billadjust b join fl_data d on d.fbid=b.fRefId where d.fhid=$editHid") -eq $oldRef -and (Scalar "select creationtime from fl_header where hid=$editHid") -eq $created)

    # ---------------------------------------------------------------- automatic number
    $max = Scalar "select top 1 vno from fl_header where vind = 3000 and ffinid = 1 and vno like 'TE-26-27-%' order by vno desc"
    $expected = 'TE-26-27-' + ([int]$max.Substring(9) + 1).ToString('D4')
    $r = Save '/SalesInvoice/Create' (ReferenceForm 61 '')
    Check 'blank number refused (no document number, no voucher)' ($r.Content -match 'Enter the [^<]+' -and (WebHid $expected) -eq 0) (Errors $r)
    $r = Save '/SalesInvoice/Create' (ReferenceForm 61 $expected @{ 'Input.SuggestedNumber' = $expected })
    Check "suggested number kept -> next in sequence ($expected)" ((WebHid $expected) -gt 0 -and $r.Content -match "Saved Successfully: $expected") (Errors $r)

    # ---------------------------------------------------------------- negative stock (desktop semantics)
    # The check runs only when Inventory Settings has it on (fdisablestockcheck = 1): switch it on for these checks.
    $stockCheck = [int](Scalar "select top 1 fdisablestockcheck from fl_inventorysettings")
    Db "update fl_inventorysettings set fdisablestockcheck = 1" | Out-Null
    UseJar 'strict'; Login 'webtest_salesstrict' $pw[9102] | Out-Null
    $huge = ReferenceForm 61 'WT-NEG' @{ 'Input.Lines[0].Quantity' = '99999999' }
    $r = Save '/SalesInvoice/Create' $huge 'save' -NoConfirm
    Check 'role WITH "Allow Negative Stock": blocked, no confirm offered (as the desktop)' ((Errors $r) -match 'do not have enough stock' -and $r.Content -notmatch 'name="Input.ConfirmNegativeStock"' -and (WebHid 'WT-NEG') -eq 0) (Errors $r)
    SetJar 'clerk'
    $r = Save '/SalesInvoice/Create' $huge 'save' -NoConfirm
    Check 'role WITHOUT it: warning with a confirm option, nothing saved yet' ($r.Content -match 'name="Input.ConfirmNegativeStock"' -and (WebHid 'WT-NEG') -eq 0) (Errors $r)
    Db "update fl_inventorysettings set fdisablestockcheck = $stockCheck" | Out-Null
    $stockCheck = $null

    # ---------------------------------------------------------------- delete
    $del = WebHid 'WT-0004'
    $t = Token (Get "/SalesInvoice/Delete/$del").Content
    $r = Post "/SalesInvoice/Delete/$del" @{ __RequestVerificationToken = $t }
    Check 'delete: removed from every voucher table' ($r.Content -match 'Deleted Successfully' -and [int](Scalar "select count(*) from fl_header where hid=$del") -eq 0 -and [int](Scalar "select count(*) from fl_data where fhid=$del") -eq 0 -and [int](Scalar "select count(*) from fl_screenfooter where fscreenid=$del") + [int](Scalar "select count(*) from fl_attachheader where fattid=$del") + [int](Scalar "select count(*) from fl_customheader3000 where fcustomid=$del") + [int](Scalar "select count(*) from fl_headerpost where fhid=$del") -eq 0)
    $arch = Db "select (select count(*) from fl_headerdelete where hid=$del and fuserid=9101 and frole=9101) h, (select count(*) from fl_datadelete where fhid=$del) d, (select count(*) from fl_screenfooterdelete where fscreenid=$del) f, (select count(*) from fl_screendatadelete where fscreenid in (select fbid from fl_datadelete where fhid=$del)) s"
    Check 'delete: archived like DeleteAll (header with deleting user/role, rows, screen data, footer)' ($arch.Rows[0].h -eq 1 -and $arch.Rows[0].d -ge 1 -and $arch.Rows[0].f -eq 1 -and $arch.Rows[0].s -ge 1)
    Check 'delete of an unknown voucher -> 404' ((Get '/SalesInvoice/Delete/999999').StatusCode -eq 404)
}
finally {
    if ($null -ne $stockCheck) { Db "update fl_inventorysettings set fdisablestockcheck = $stockCheck" | Out-Null }
    Db "update fl_salesinvoicetransactionsettings set fdgvsettings = @s where fvoucherindex = 3000" @{ '@s' = $dgvSettings } | Out-Null
    Check 'Sales Invoice grid settings restored exactly' ([string](Scalar "select fdgvsettings from fl_salesinvoicetransactionsettings where fvoucherindex = 3000") -ceq $dgvSettings)
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'all voucher, stock, archive and user tables identical after cleanup' $same
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
