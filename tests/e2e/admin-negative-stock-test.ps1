# The Administrator (user 1) and negative stock (frm_salinv: userid 1 gets every right but user_allow_negative_stock = 0):
# a shortage asks Yes / No, as for a user without the "Allow Negative Stock" right; a role holding that right is blocked.
# Nothing is saved. The Administrator's password is replaced for the run and restored exactly; stock check setting too.
$V = @{ Vind = 3000; Route = '/SalesInvoice'; Users = 9151..9151 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')

$before = Db $snapshotSql
Db $cleanup | Out-Null
$admin = (Db "select pass, confirm_password from fl_user where fmasterid = 1").Rows[0]
$stockCheck = [int](Scalar "select top 1 fdisablestockcheck from fl_inventorysettings")
# (Serial numbers off for the run: a stock-out line would otherwise need serials in stock before the stock check.)
$serials = [int](Scalar "select top 1 isnull(fenableserialno, 0) from fl_inventorysettings")
$temp = NewPw
$sale2 = [int](Scalar "select hid from fl_header where vind = 3000 and vno = '2'")
$pwStrict = NewUser 9151 'NegStrict' 'Sales Invoice,view;Sales Invoice,add;Sales Invoice,alownegativestock;'

# Sales invoice 2 for 99,999,999 units (far beyond stock), its customer on the line too.
$customer = (Db "select d.fdebitacc id, c.fname name from fl_data d join fl_customermaster c on c.fmasterid = d.fdebitacc where d.fhid = $sale2 and d.ffirstrowflag = 0").Rows[0]
$huge = ReferenceForm $sale2 'WT-NEGADM' @{ 'Input.Lines[0].Quantity' = '99999999'; 'Input.UpdateStock' = 'true'; 'Input.Lines[0].PartyId' = "$($customer.id)"; 'Input.Lines[0].PartyText' = "$($customer.name)".Trim() }
function StockCheck {
    $t = Token (Get '/SalesInvoice/Create').Content
    PostPairs '/SalesInvoice/StockCheck' (@(WithRequiredCustom $huge) + ,@('id', '0') + ,@('__RequestVerificationToken', $t))
}
$count = [int](Scalar "select count(*) from fl_header where vind = 3000")

try {
    Db "update fl_inventorysettings set fdisablestockcheck = 1, fenableserialno = 0" | Out-Null
    Db "update fl_user set pass = @p, confirm_password = @p where fmasterid = 1" @{ '@p' = $temp } | Out-Null

    UseJar 'admin'; $login = Login 'Administrator' $temp
    Check 'signed in as the Administrator' ($login.Path -ne '/Account/Login')
    $check = (StockCheck).Content
    Check 'Administrator: the stock check asks (blocked = false), with the shortage' ($check -match '"blocked":false' -and $check -match 'enough stock') $check
    $r = Save '/SalesInvoice/Create' $huge 'save' -NoConfirm
    Check 'Administrator: Save offers Yes / No (no block), nothing saved yet' ($r.Content -match 'name="Input.ConfirmNegativeStock"' -and [int](Scalar "select count(*) from fl_header where vind = 3000") -eq $count) (Errors $r)

    UseJar 'strict'; Login 'webtest_negstrict' $pwStrict | Out-Null
    $check = (StockCheck).Content
    Check 'a role with "Allow Negative Stock": blocked (OK only), as before' ($check -match '"blocked":true') $check
    $r = Save '/SalesInvoice/Create' $huge 'save' -NoConfirm
    Check 'a role with "Allow Negative Stock": Save refused without Yes / No' ((Errors $r) -match 'do not have enough stock' -and $r.Content -notmatch 'name="Input.ConfirmNegativeStock"') (Errors $r)
}
finally {
    Db "update fl_user set pass = @p, confirm_password = @c where fmasterid = 1" @{ '@p' = $admin.pass; '@c' = $admin.confirm_password } | Out-Null
    Db "update fl_inventorysettings set fdisablestockcheck = $stockCheck, fenableserialno = $serials" | Out-Null
    Db $cleanup | Out-Null
    Check 'stock check and serial number settings restored' ([int](Scalar "select top 1 fdisablestockcheck from fl_inventorysettings") -eq $stockCheck -and [int](Scalar "select top 1 isnull(fenableserialno, 0) from fl_inventorysettings") -eq $serials)
    $restored = (Db "select pass, confirm_password from fl_user where fmasterid = 1").Rows[0]
    Check 'Administrator password restored exactly' ($restored.pass -ceq $admin.pass -and $restored.confirm_password -ceq $admin.confirm_password)
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ($col -notmatch '^fl_user' -and "$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'voucher tables unchanged (nothing saved)' $same
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
