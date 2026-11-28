# Parity test for the web Receipt save against the desktop's receipts 1, 3 and 4 (docs/migration/reference/cashbank-*;
# receipt 2, the bank/cheque reference, was deleted in the desktop on purpose on 2026-10-03):
# cash and bank accounts, cheque fields, adjustment against invoice bills, new reference / on account remainder.
$V = @{ Vind = 701; Route = '/Receipt'; Users = 9112..9113 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')

function Ref($no) { [int](Scalar "select hid from fl_header where vind = 701 and vno = '$no'") }
$r1 = Ref '1'; $r3 = Ref '3'; $r4 = Ref '4'

$before = Db $snapshotSql
Db $cleanup | Out-Null
$pw = @{}
$pw[9112] = NewUser 9112 'Cashier' 'Receipt,view;Receipt,add;Receipt,edit;Receipt,delete;Receipt,suspend;'
$pw[9113] = NewUser 9113 'CashViewer' 'Receipt,view;'

try {
    Check 'desktop reference receipts present' ($r1 -gt 0 -and $r3 -gt 0 -and $r4 -gt 0) "1=$r1 3=$r3 4=$r4"
    UseJar 'viewer'; $r = Login 'webtest_cashviewer' $pw[9113]
    Check 'Cash And Bank menu with Receipt; view-only cannot create' ($r.Content -match 'href="/Receipt"' -and (Get '/Receipt/Create').StatusCode -eq 403)

    UseJar 'cashier'; Login 'webtest_cashier' $pw[9112] | Out-Null
    $page = Get '/Receipt/Create'
    Check 'cash form: Received From, Cash / Bank, Amount, cheque fields from settings, remainder choice, no product grid' ($page.StatusCode -eq 200 -and $page.Content -match '>Received From \*<' -and $page.Content -match '>Cash / Bank \*<' -and $page.Content -match 'Cheque No' -and $page.Content -match 'type="date"[^>]*Cheque|Cheque Date' -and $page.Content -match 'On account' -and $page.Content -notmatch 'id="lines"')
    $bills = (Get '/Receipt/Bills?party=31&id=0').Content
    Check 'open bills of Customer1 (invoices) listed' ($bills -match '"billNo":4,')

    $cases = @(
        @{ hid = $r1; no = 'WT-C1'; what = 'cash, adjusted against invoice bill 4' },
        @{ hid = $r3; no = 'WT-C3'; what = 'no adjustment, remainder as new reference' },
        @{ hid = $r4; no = 'WT-C4'; what = 'adjusted against bill 10' }
    )
    foreach ($case in $cases) {
        # The desktop receipt is taken out (fsuspendflg 2) so its adjustment does not use up the bill for the web copy.
        HideFromLedger $case.hid
        $r = Save '/Receipt/Create' (CashReferenceForm $case.hid $case.no)
        RestoreHidden
        $web = WebHid $case.no
        Check "saved: $($case.what)" ($web -gt 0 -and $r.Content -match 'Saved Successfully') (@(Errors $r) + "status $($r.StatusCode)")
        if ($web -gt 0) { CompareVoucher $case.no $case.hid $web }
    }

    # ---------------------------------------------------------------- edit: amount 1000 -> 1200 with the same adjustment
    $edit = WebHid 'WT-C1'
    $r = Save "/Receipt/Edit/$edit" (CashReferenceForm $r1 'WT-C1' @{ 'Input.Amount' = '1200' })
    $rows = Db "select b.freftype, b.fAmount from fl_billadjust b join fl_data d on d.fbid = b.fRefId where d.fhid = $edit order by b.freftype"
    Check 'edit: amount updated, bill rows rebuilt (200 on account + 1000 adjusted)' ($r.Content -match 'Saved Successfully: WT-C1' -and [double](Scalar "select fgross from fl_data where fhid = $edit") -eq 1200 -and $rows.Rows.Count -eq 2 -and [double]$rows.Rows[0].fAmount -eq 200) (Errors $r)
    $form = (Get "/Receipt/Edit/$edit").Content
    Check 'edit form shows the stored amount and adjustment' ($form -match 'id="Input_Amount" name="Input.Amount" value="1200"' -and $form -match '"billNo":4,"amount":1000')

    # ---------------------------------------------------------------- delete
    $t = Token (Get "/Receipt/Delete/$edit").Content
    $r = Post "/Receipt/Delete/$edit" @{ __RequestVerificationToken = $t }
    Check 'delete archives the receipt and removes its bill rows' ($r.Content -match 'Deleted Successfully' -and [int](Scalar "select count(*) from fl_headerdelete where hid = $edit") -eq 1 -and [int](Scalar "select count(*) from fl_billadjust where fRefId in (select fbid from fl_datadelete where fhid = $edit)") -eq 0)
    $c3 = WebHid 'WT-C3'
    $amt3 = ([double](Scalar "select fgross from fl_data where fhid = $c3 and ffirstrowflag = 0")).ToString('#,##0.00', [Globalization.CultureInfo]::InvariantCulture)
    Check "view of a receipt renders (amount $amt3)" ((Get "/Receipt/Details/$c3").Content -match [regex]::Escape($amt3))

    HideFromLedger $r1   # bill 4 fully open again for the rules below

    # ---------------------------------------------------------------- on account (the desktop's default when nothing is adjusted)
    $r = Save '/Receipt/Create' (CashReferenceForm $r3 'WT-CONACC' @{ 'Input.RemainderOnAccount' = 'true' })
    $oa = WebHid 'WT-CONACC'
    $b = Db "select b.freftype, b.fRef, b.fAmount, b.fDueDate, d.fdate from fl_billadjust b join fl_data d on d.fbid = b.fRefId where d.fhid = $oa"
    Check 'on account: one bill row, freftype 2, a new reference number, +amount, due = date' ($b.Rows.Count -eq 1 -and $b.Rows[0].freftype -eq 2 -and [long]$b.Rows[0].fRef -lt 0 -and [double]$b.Rows[0].fAmount -eq 250 -and $b.Rows[0].fDueDate -eq $b.Rows[0].fdate) (Errors $r)

    # ---------------------------------------------------------------- partial: adjusted part + on account
    $r = Save '/Receipt/Create' (CashReferenceForm $r1 'WT-CPART' @{ 'Input.Amount' = '1500' })
    $rows = Db "select b.freftype, b.fRef, b.fAmount from fl_billadjust b join fl_data d on d.fbid = b.fRefId where d.fhid = $(WebHid 'WT-CPART') order by b.freftype"
    Check 'partial: on account 500 then 1000 against bill 4' ($rows.Rows.Count -eq 2 -and $rows.Rows[0].freftype -eq 2 -and [double]$rows.Rows[0].fAmount -eq 500 -and $rows.Rows[1].freftype -eq 3 -and [long]$rows.Rows[1].fRef -eq 4) (Errors $r)

    # ---------------------------------------------------------------- validation
    $r = Save '/Receipt/Create' (CashReferenceForm $r1 'WT-CBAD' @{ 'Input.PlaceOfSupplyId' = '0' })
    Check 'place of supply required (none refused)' ((Errors $r) -match 'Please select place of supply' -and (WebHid 'WT-CBAD') -eq 0) (Errors $r)
    $r = Save '/Receipt/Create' (CashReferenceForm $r1 'WT-CBAD' @{ 'Input.Amount' = '0' })
    Check 'amount required' ((Errors $r) -match 'Enter the amount' -and (WebHid 'WT-CBAD') -eq 0) (Errors $r)
    $r = Save '/Receipt/Create' (CashReferenceForm $r1 'WT-CBAD' @{ 'Input.Amount' = '500' })
    Check 'adjusting more than the amount rejected' ((Errors $r) -match 'more than the net amount' -and (WebHid 'WT-CBAD') -eq 0) (Errors $r)
    $r = Save '/Receipt/Create' (CashReferenceForm $r1 'WT-CBAD' @{ 'Input.Extras[fextra2]' = '12/09/2026'; 'Input.Amount' = '1000' })
    Check 'cheque date must be a date' ((Errors $r) -match 'Cheque Date: enter a date' -and (WebHid 'WT-CBAD') -eq 0) (Errors $r)
    RestoreHidden
}
finally {
    RestoreHidden
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'all voucher, bill, archive and user tables identical after cleanup' $same
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
