# Transaction labels that open their master (desktop frm_salinv: clicking "Customer", "Sales A/c", "Payment Terms",
# "Cost Center", "Warehouse", "Ship To" or the grid's "Product" opens the master to add a record, or the selected one,
# then selects it). The page side (window, postMessage, filling the field) runs in the browser; this suite checks the
# links, the popup forms and what a popup save hands back. Temporary rows are removed afterwards.
$V = @{ Vind = 3000; Route = '/SalesInvoice'; Users = 9221..9222 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')

$masterSnapshot = "select (select count(*) from fl_costcentermaster) cc, (select checksum_agg(binary_checksum(*)) from fl_costcentermaster) ccc, (select count(*) from fl_paymentterms) pt, (select checksum_agg(binary_checksum(*)) from fl_paymentterms) ptc, (select count(*) from fl_shiptomaster) st"
$masterCleanup = @"
declare @cc table (id int); insert @cc select fmasterid from fl_costcentermaster where fname like 'WebTest Popup%';
delete from fl_costcentermaster where fmasterid in (select id from @cc); delete from fl_costcentermastercustom where fcustomid in (select id from @cc);
delete from fl_costcenterheader where fheaderid in (select id from @cc); delete from fl_costcentermasterAttach where fattid in (select id from @cc);
;WITH s AS (SELECT fseqid, ROW_NUMBER() OVER (ORDER BY fseqid) AS rn FROM fl_costcentermaster WHERE fseqid >= 0 AND fmasterid <> 0) UPDATE s SET fseqid = rn;
delete from fl_paymentterms where fname like 'WebTest Popup%';
"@
$before = Db $snapshotSql; $mBefore = Db $masterSnapshot
Db $masterCleanup | Out-Null; Db $cleanup | Out-Null   # masters first: their rows reference the test users
function Saved($html) { $m = [regex]::Match($html, '<script type="application/json" id="popup-saved">(.*?)</script>'); if ($m.Success) { $m.Groups[1].Value | ConvertFrom-Json } else { $null } }

try {
    $pw = NewUser 9221 'Popup' ('Sales Invoice,view;Sales Invoice,add;Receipt,view;Receipt,add;Account Master,add;Account Master,edit;Payment Terms,add;Payment Terms,edit;' +
        'Costcenter Master,add;Costcenter Master,edit;Warehouse Master,add;Shipto Master,add;Product Master,add;')
    $pw2 = NewUser 9222 'NoMasters' 'Sales Invoice,view;Sales Invoice,add;'
    UseJar 'popup'; Login 'webtest_popup' $pw | Out-Null

    # ---------------------------------------------------------------- the labels
    $page = (Get '/SalesInvoice/Create').Content
    $partyGroup = [int](Scalar "select isnull(fdebitAccdef, 0) from fl_salesinvoicetransactionsettings where fvoucherindex = 3000")
    $accountGroup = [int](Scalar "select isnull(fcreditAccdef, 0) from fl_salesinvoicetransactionsettings where fvoucherindex = 3000")
    Check "Customer label opens Account Master (new under the customers' group $partyGroup, or the selected one)" ($page -match "class=`"master-link`" data-target=`"party`" data-new=`"/AccountMaster/Create\?parent=$partyGroup&amp;popup=1`"\s+data-edit=`"/AccountMaster/Edit/__id__\?popup=1`"[^>]*>Customer \*</a>")
    Check "Sales A/c label opens Account Master (parent $accountGroup)" ($page -match "data-target=`"Input_AccountId`" data-new=`"/AccountMaster/Create\?parent=$accountGroup&amp;popup=1`"")
    $links = @{ 'Input_PaymentTermsId' = '/PaymentTerms/Create\?popup=1'; 'Input_ShipToId' = '/ShipTo/Create\?popup=1'; 'product' = '/ProductMaster/Create\?popup=1' }
    foreach ($k in $links.Keys) { Check "label for $k opens its master in a popup" ($page -match "data-target=`"$k`" data-new=`"$($links[$k])`"") }
    foreach ($f in @{ fcostcenter = 'Input_CostCenterId'; fwarehouse = 'Input_WarehouseId' }.GetEnumerator()) {
        if ($page -match "id=`"$($f.Value)`"") { Check "label for $($f.Value) opens its master" ($page -match "data-target=`"$($f.Value)`" data-new=`"/[A-Za-z]+/Create\?popup=1`"") }
    }
    # Ctrl+E (frm_salinv KeyDown): the master of the focused field, else the party - shown in every voucher's title bar.
    $js = (Get '/js/voucher-form.js').Content
    Check 'Ctrl+E handler in the voucher script (focused field''s master, else the party)' ($js -match 'e.ctrlKey' -and $js -match 'e.key !== "e"' -and $js -match 'link.click\(\)')
    $hint = '<kbd>Ctrl</kbd>\+<kbd>E</kbd> new / open master'
    foreach ($route in '/SalesInvoice/Create', '/Receipt/Create') { Check "$route shows the Ctrl+E hint in the title bar" ((Get $route).Content -match $hint) }
    $cash = (Get '/Receipt/Create').Content
    Check 'Receipt: party and cash/bank labels open Account Master' ($cash -match 'data-target="party" data-new="/AccountMaster/Create' -and $cash -match 'data-target="Input_AccountId" data-new="/AccountMaster/Create')

    # ---------------------------------------------------------------- the popup forms
    $form = (Get "/AccountMaster/Create?parent=$partyGroup&popup=1").Content
    Check 'popup form: no menus or footer, carries popup=1, Cancel closes the window' ($form -notmatch 'class="navbar' -and $form -notmatch 'manishee-footer' -and $form -match '<input type="hidden" name="popup" value="1" />' -and $form -match 'onclick="window.close\(\)">Cancel')
    $sel = [regex]::Match([regex]::Match($form, '(?s)<select id="Input_ParentId".*?</select>').Value, '<option value="(\d+)" selected="selected"').Groups[1].Value
    $expected = if ([int](Scalar "select isnull(fIsGrp, 0) from fl_customermaster where fmasterid = $partyGroup") -eq 1) { $partyGroup } else { [int](Scalar "select fgrpid from fl_customermaster where fmasterid = $partyGroup") }
    Check "new customer: in the customers' group ($expected)" ($sel -eq "$expected") "selected $sel"
    $acc = (Get '/AccountMaster/Create?parent=27&popup=1').Content
    $accSel = [regex]::Match([regex]::Match($acc, '(?s)<select id="Input_ParentId".*?</select>').Value, '<option value="(\d+)" selected="selected"').Groups[1].Value
    Check 'a default that is an account (27, GST Sales): the new account goes into its group (24)' ($accSel -eq "$(Scalar "select fgrpid from fl_customermaster where fmasterid = 27")") "selected $accSel"
    $ship = (Get '/ShipTo/Create?popup=1&customer=52').Content
    Check 'new ship to from an invoice: the invoice''s customer is chosen' ([regex]::Match($ship, '(?s)<select id="Input_CustomerId".*?</select>').Value -match '<option value="52" selected="selected"')
    Check 'normal (non-popup) form keeps the menus' ((Get '/CostCenter/Create?parent=1').Content -match 'class="navbar')

    # ---------------------------------------------------------------- a popup save hands the record back
    $t = Token (Get '/CostCenter/Create?parent=1&popup=1').Content
    $r = Post '/CostCenter/Create' @{ 'Input.ParentId' = '1'; 'Input.IsGroup' = 'false'; 'Input.Name' = 'WebTest Popup CC'; 'Input.Code' = 'WPC1'; 'Input.CityId' = '0'; 'Input.StateId' = '0'; 'Input.CountryId' = '0'; 'Input.IsActive' = 'true'; popup = '1'; __RequestVerificationToken = $t }
    $s = Saved $r.Content
    $ccId = [int](Scalar "select isnull(max(fmasterid), 0) from fl_costcentermaster where fname = 'WebTest Popup CC'")
    Check 'popup save (tree master): saved page with id, name, code and "Name (Code)" for the opener' ($ccId -gt 0 -and $s -and $s.type -eq 'manishee-master-saved' -and $s.id -eq $ccId -and $s.name -eq 'WebTest Popup CC' -and $s.code -eq 'WPC1' -and $s.text -eq 'WebTest Popup CC (WPC1)' -and $r.Content -match 'window.opener.postMessage')
    $t = Token (Get "/CostCenter/Edit/$ccId`?popup=1").Content
    $r = Post "/CostCenter/Edit/$ccId" @{ 'Input.ParentId' = '1'; 'Input.IsGroup' = 'false'; 'Input.Name' = 'WebTest Popup CC2'; 'Input.Code' = 'WPC1'; 'Input.CityId' = '0'; 'Input.StateId' = '0'; 'Input.CountryId' = '0'; 'Input.IsActive' = 'true'; popup = '1'; __RequestVerificationToken = $t }
    $s = Saved $r.Content
    Check 'popup edit of the selected record: handed back with its new name' ($s -and $s.id -eq $ccId -and $s.name -eq 'WebTest Popup CC2')
    $t = Token (Get '/PaymentTerms/Create?popup=1').Content
    $r = Post '/PaymentTerms/Create' @{ Name = 'WebTest Popup Terms'; Code = 'WPT'; CreditDays = '21'; IsActive = 'true'; popup = '1'; __RequestVerificationToken = $t }
    $s = Saved $r.Content
    $ptId = [int](Scalar "select isnull(max(fmasterid), 0) from fl_paymentterms where fname = 'WebTest Popup Terms'")
    Check 'popup save (simple master: Payment Terms): handed back' ($ptId -gt 0 -and $s -and $s.id -eq $ptId -and $s.name -eq 'WebTest Popup Terms')
    $t = Token (Get '/PaymentTerms/Create').Content
    $r = Post '/PaymentTerms/Create' @{ Name = 'WebTest Popup Plain'; CreditDays = '1'; IsActive = 'true'; __RequestVerificationToken = $t }
    Check 'a normal save still goes back to the list' ($r.Path -eq '/PaymentTerms' -and -not (Saved $r.Content))

    # ---------------------------------------------------------------- rights
    UseJar 'nomasters'; Login 'webtest_nomasters' $pw2 | Out-Null
    $plain = (Get '/SalesInvoice/Create').Content
    Check 'without master rights: labels are plain text' ($plain -notmatch 'class="master-link"' -and $plain -match '>Customer \*</label>')
}
finally {
    Db $masterCleanup | Out-Null; Db $cleanup | Out-Null
    $after = Db $snapshotSql; $mAfter = Db $masterSnapshot
    $same = $true
    foreach ($pair in @(@($before, $after), @($mBefore, $mAfter))) { foreach ($col in $pair[0].Columns.ColumnName) { if ("$($pair[0].Rows[0][$col])" -ne "$($pair[1].Rows[0][$col])") { $same = $false; "      changed: $col $($pair[0].Rows[0][$col]) -> $($pair[1].Rows[0][$col])" } } }
    Check 'voucher, user and master tables unchanged after cleanup' $same
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
