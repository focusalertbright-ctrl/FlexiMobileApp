# Admin > Supply Chain Settings (frm_Supplychainsetting): rights, the two tabs' flows, the desktop's checks, saving
# (InsertSupplychainsetting, then UpdateSupplychainsetting) and the purchase list kept to one way of buying.
# fl_supplychainsetting is restored exactly afterwards.
$V = @{ Vind = 3000; Route = '/SalesInvoice'; Users = 9141..9142 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')

$before = Db $snapshotSql
Db $cleanup | Out-Null
Db "if object_id('fl_supplychainsetting_wtbak') is not null drop table fl_supplychainsetting_wtbak; select * into fl_supplychainsetting_wtbak from fl_supplychainsetting" | Out-Null
$rowsBefore = Db "select * from fl_supplychainsetting order by fmasterid"
$pwNone = NewUser 9141 'ScNone' 'Sales Invoice,view;'
$pw = NewUser 9142 'ScAdmin' 'Supply Chain Settings,view;'

function AllErrors($r) { @(Errors $r) + @([regex]::Matches($r.Content, '<span class="text-danger small">([^<]+)</span>') | ForEach-Object { $_.Groups[1].Value }) }
function SaveRule($side, $fields) {
    $t = Token (Get "/SupplyChainSettings?side=$side").Content
    $form = @{ __RequestVerificationToken = $t }
    foreach ($k in $fields.Keys) { $form["Setting.$k"] = $fields[$k] }
    Post "/SupplyChainSettings?side=$side" $form
}
function Row($flow, $side) { Db "select * from fl_supplychainsetting where fcol1 = $flow and fcol2 = $side" }

try {
    # ---------------------------------------------------------------- rights
    UseJar 'none'; Login 'webtest_scnone' $pwNone | Out-Null
    Check 'without "Supply Chain Settings,view": not in the menu, refused' ((Get '/').Content -notmatch 'href="/SupplyChainSettings"' -and (Get '/SupplyChainSettings').StatusCode -eq 403)
    UseJar 'admin'; Login 'webtest_scadmin' $pw | Out-Null
    $home_ = (Get '/').Content
    Check 'with it: Admin > Supply Chain Settings' ($home_ -match '(?s)Admin</a>\s*<ul[^>]*class="dropdown-menu">.*?href="/SupplyChainSettings"')

    # ---------------------------------------------------------------- the tabs
    $sales = (Get '/SupplyChainSettings').Content
    Check 'Sales Supply lists the three sales flows' ($sales -match '>Sales Order with Sales Invoice<' -and $sales -match '>Delivery Note with Sales Invoice<' -and $sales -match '>Sales Quatation with Sales Order<' -and $sales -notmatch 'Purchase Bill<')
    $purchase = (Get '/SupplyChainSettings?side=purchase').Content
    Check 'Purchase Supply lists the three purchase flows' ($purchase -match '>Purchase Order with Purchase Bill<' -and $purchase -match '>Purchase Order with Material Receipt Note<' -and $purchase -match '>Material Receipt Note with Purchase Bill<')
    $blank = (Get '/SupplyChainSettings?side=sales&flow=2').Content
    Check 'a flow without rules: a blank form, Doc link value to choose' ($blank -match 'name="Setting.Flow" value="2"' -and $blank -match '<option value="" selected[^>]*>-- Select --</option>' -and $blank -notmatch 'checked="checked"')

    # ---------------------------------------------------------------- checks and saving
    $r = SaveRule 'sales' @{ Flow = 2; LinkValue = 'fqty'; Tolerance = '' }
    Check '"Enter Tolerance"' ((AllErrors $r) -match 'Enter Tolerance' -and (Row 2 0).Rows.Count -eq 0) (AllErrors $r)
    $r = SaveRule 'sales' @{ Flow = 2; LinkValue = ''; Tolerance = '5' }
    Check '"Select Doclinkvalue"' ((AllErrors $r) -match 'Select Doclinkvalue') (AllErrors $r)
    $r = SaveRule 'sales' @{ Flow = 2; LinkValue = 'fqty'; Tolerance = 'abc' }
    Check 'a tolerance that is not a number refused' ((AllErrors $r) -match 'as a number') (AllErrors $r)
    $r = SaveRule 'sales' @{ Flow = 0; LinkValue = 'fqty'; Tolerance = '5' }
    Check '"Select Sales"' ((AllErrors $r) -match 'Select Sales') (AllErrors $r)

    $r = SaveRule 'sales' @{ Flow = 2; CustomerOnly = 'true'; WarehouseOnly = 'true'; Mandatory = 'true'; Enable = 'true'; LinkCannotExceed = 'true'; LinkValue = 'fqty'; Tolerance = '2.5' }
    $row = (Row 2 0).Rows
    Check 'saved (InsertSupplychainsetting): the row as the desktop writes it' ($r.Content -match 'Saved Sucessfully' -and $row.Count -eq 1 -and $row[0].fcustomeronly -eq 1 -and $row[0].fcostcenteronly -eq 0 -and $row[0].fwarehouseonly -eq 1 -and $row[0].fproductonly -eq 0 -and $row[0].fmandatory -eq 1 -and $row[0].fenable -eq 1 -and $row[0].fdocumenteenable -eq 0 -and $row[0].flinkex -eq 1 -and $row[0].flinkval -eq 'fqty' -and $row[0].ftolerance -eq 2.5 -and $row[0].fcol3 -eq 0) (AllErrors $r)
    $shown = (Get '/SupplyChainSettings?side=sales&flow=2').Content
    Check 'choosing the flow again loads its rules' ($shown -match 'id="sc-CustomerOnly"[^>]*checked' -and $shown -notmatch 'id="sc-CostCenterOnly"[^>]*checked' -and $shown -match '<option value="fqty" selected' -and $shown -match 'value="2.5"')
    $id = $row[0].fmasterid
    $r = SaveRule 'sales' @{ Flow = 2; CostCenterOnly = 'true'; DocumentLocked = 'true'; LinkValue = 'none'; Tolerance = '0' }
    $row = (Row 2 0).Rows
    Check 'saved again: the same row updated (UpdateSupplychainsetting), blank link value' ($r.Content -match 'Updated Sucessfully' -and $row.Count -eq 1 -and $row[0].fmasterid -eq $id -and $row[0].fcustomeronly -eq 0 -and $row[0].fcostcenteronly -eq 1 -and $row[0].fdocumenteenable -eq 1 -and $row[0].flinkval -eq '' -and $row[0].ftolerance -eq 0) (AllErrors $r)
    Check 'a blank link value shows as chosen when loaded' ((Get '/SupplyChainSettings?side=sales&flow=2').Content -match '<option value="none" selected')

    # ---------------------------------------------------------------- purchase: one way of buying
    $r = SaveRule 'purchase' @{ Flow = 5; ProductOnly = 'true'; LinkValue = 'fqty'; Tolerance = '1' }
    Check 'purchase flow saved with fcol2 = 1' ($r.Content -match 'Saved Sucessfully' -and (Row 5 1).Rows.Count -eq 1 -and (Row 5 1).Rows[0].fproductonly -eq 1) (AllErrors $r)
    $purchase = (Get '/SupplyChainSettings?side=purchase').Content
    Check 'then the purchase list keeps to the Material Receipt Note flows' ($purchase -match '>Purchase Order with Material Receipt Note<' -and $purchase -match '>Material Receipt Note with Purchase Bill<' -and $purchase -notmatch '>Purchase Order with Purchase Bill<')
    $r = SaveRule 'purchase' @{ Flow = 4; LinkValue = 'fqty'; Tolerance = '1' }
    Check 'and Purchase Order with Purchase Bill is refused ("Select Purchase")' ((AllErrors $r) -match 'Select Purchase' -and (Row 4 1).Rows.Count -eq 0) (AllErrors $r)
}
finally {
    Db "delete from fl_supplychainsetting; insert into fl_supplychainsetting select * from fl_supplychainsetting_wtbak; drop table fl_supplychainsetting_wtbak" | Out-Null
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'voucher and user tables identical after cleanup' $same
    $rowsAfter = Db "select * from fl_supplychainsetting order by fmasterid"
    Check 'fl_supplychainsetting restored exactly' (($rowsBefore.Rows | ForEach-Object { $_.ItemArray -join '|' }) -join "`n" -eq ($rowsAfter.Rows | ForEach-Object { $_.ItemArray -join '|' }) -join "`n")
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
