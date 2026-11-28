# Parity test for the web Payment save against the desktop's payment 1 (docs/migration/reference/cashbank-roundC2.txt):
# cash credited, supplier debited, adjusted against a purchase bill.
$V = @{ Vind = 3701; Route = '/Payment'; Users = 9114..9114 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')

$p1 = [int](Scalar "select hid from fl_header where vind = 3701 and vno = '1'")

$before = Db $snapshotSql
Db $cleanup | Out-Null
$pw = NewUser 9114 'Payer' 'Payment,view;Payment,add;Payment,edit;Payment,delete;'

try {
    Check 'desktop reference payment present' ($p1 -gt 0)
    UseJar 'payer'; Login 'webtest_payer' $pw | Out-Null
    $page = Get '/Payment/Create'
    Check 'cash form: Paid To, Cash / Bank (cash accounts only, per settings)' ($page.StatusCode -eq 200 -and $page.Content -match '>Paid To \*<' -and $page.Content -match '>Cash<' -and $page.Content -notmatch '>Icici<')
    $bills = (Get '/Payment/Bills?party=32&id=0').Content
    Check 'open bills of VendorA are purchase bills (credit side)' ($bills -match '"billNo":44,')

    $r = Save '/Payment/Create' (CashReferenceForm $p1 'WT-P1')
    $web = WebHid 'WT-P1'
    Check 'saved: cash payment to VendorA adjusted against purchase bill 44' ($web -gt 0 -and $r.Content -match 'Saved Successfully') (@(Errors $r) + "status $($r.StatusCode)")
    if ($web -gt 0) { CompareVoucher 'WT-P1' $p1 $web }

    $t = Token (Get "/Payment/Delete/$web").Content
    $r = Post "/Payment/Delete/$web" @{ __RequestVerificationToken = $t }
    Check 'delete archives the payment' ($r.Content -match 'Deleted Successfully' -and [int](Scalar "select count(*) from fl_headerdelete where hid = $web") -eq 1)
}
finally {
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'all voucher, bill, archive and user tables identical after cleanup' $same
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
