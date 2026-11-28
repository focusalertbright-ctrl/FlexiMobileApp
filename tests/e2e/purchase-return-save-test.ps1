# Parity test for the web Purchase Return save against the desktop's purchase return 1 (docs/migration/reference/
# returns-roundR2.txt): stock out, sign dr, adjusted against VendorA's purchase bill 32.
$V = @{ Vind = 3101; Route = '/PurchaseReturn'; Users = 9111..9111 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')

$pr1 = [int](Scalar "select hid from fl_header where vind = 3101 and vno = '1'")

$before = Db $snapshotSql
Db $cleanup | Out-Null
$pw = NewUser 9111 'PurchaseReturnClerk' 'Purchase Return,view;Purchase Return,add;Purchase Return,edit;Purchase Return,delete;'

try {
    Check 'desktop reference purchase return present' ($pr1 -gt 0)
    UseJar 'clerk'; Login 'webtest_purchasereturnclerk' $pw | Out-Null
    $page = Get '/PurchaseReturn/Create'
    Check 'create form: Supplier, settings-driven grid, bill adjustment' ($page.StatusCode -eq 200 -and $page.Content -match '>Supplier \*<' -and $page.Content -match 'Discount' -and $page.Content -match 'Bill adjustment')
    $bills = (Get '/PurchaseReturn/Bills?party=32&id=0').Content
    Check 'open bills of VendorA (purchase bills, credit side) include bill 32' ($bills -match '"billNo":32,')

    HideFromLedger $pr1
    $r = Save '/PurchaseReturn/Create' (ReferenceForm $pr1 'WT-PR1')
    $web = WebHid 'WT-PR1'
    Check 'saved: purchase return adjusted against bill 32' ($web -gt 0 -and $r.Content -match 'Saved Successfully') (@(Errors $r) + "status $($r.StatusCode)")
    RestoreHidden
    if ($web -gt 0) {
        CompareVoucher 'WT-PR1' $pr1 $web
        Check 'stock goes out: fqty2 / fpostqty negative' ([double](Scalar "select fpostqty from fl_data where fhid = $web and ffirstrowflag = 0") -eq -1)
    }
    RestoreHidden

    $t = Token (Get "/PurchaseReturn/Delete/$web").Content
    $r = Post "/PurchaseReturn/Delete/$web" @{ __RequestVerificationToken = $t }
    Check 'delete archives the return' ($r.Content -match 'Deleted Successfully' -and [int](Scalar "select count(*) from fl_headerdelete where hid = $web") -eq 1)
}
finally {
    RestoreHidden
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'all voucher, stock, bill, archive and user tables identical after cleanup' $same
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
