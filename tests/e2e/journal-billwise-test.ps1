# Bill-wise adjustment on Journal and Opening Balance lines (frm_salinv voucherfdflg 18 / 22: Frm_billadjustment flgchk 2
# on a customer / supplier row, written by Insertfl_billadjust on that row with refformula "dr" / "cr"). The first line's
# account (only it may be a customer / supplier) adjusts that account's open bills on the other side; the rest is a new
# reference (freftype 1) or on account (2); adjustments are freftype 3 with the adjusted bill's number and due date.
# Amounts carry the line's side: a debit negated, a credit as it is. Customer 3C ENGINEERINGgg (2348) has open sales
# invoice bills; Cash (3446) is the other side. Uses the Journal and Opening Balance series of Manishee00002.
$customer = 2348; $cash = 3446

# The Opening Balance phase's cleanup and snapshot (its own tables), then the Journal phase's (the variables the suite uses).
$V = @{ Vind = 4201; Route = '/OpeningBalance'; Users = 9241..9241 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')
# (Its vouchers only: the user is removed by the Journal cleanup, run after it - fl_header.fuserid refers to fl_user.)
$cleanupOb = $cleanup -replace '(?s)delete from fl_logindetails.*$', ''; $snapshotOb = $snapshotSql
$V = @{ Vind = 3901; Route = '/Journal'; Users = 9241..9241 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')

function Pairs([hashtable]$header, [object[]]$lines, [object[]]$adjust = @()) {
    $pairs = New-Object System.Collections.Generic.List[object]
    foreach ($k in $header.Keys) { $pairs.Add(@($k, $header[$k])) }
    for ($i = 0; $i -lt $lines.Count; $i++) {
        $l = $lines[$i]
        $pairs.Add(@("Input.Lines[$i].PartyId", $l[0])); $pairs.Add(@("Input.Lines[$i].PartyText", ''))
        $pairs.Add(@("Input.Lines[$i].Debit", $(if ($l[1] -gt 0) { Inv $l[1] } else { '' })))
        $pairs.Add(@("Input.Lines[$i].Credit", $(if ($l[2] -gt 0) { Inv $l[2] } else { '' })))
    }
    for ($j = 0; $j -lt $adjust.Count; $j++) {
        $pairs.Add(@("Input.Adjustments[$j].BillNo", $adjust[$j][0])); $pairs.Add(@("Input.Adjustments[$j].Amount", (Inv $adjust[$j][1])))
    }
    $pairs
}
$today = (Get-Date).ToString('yyyy-MM-dd')
function JournalHeader([string]$remainder = 'false', [string]$narration = 'WT billwise') {
    @{ 'Input.Date' = $today; 'Input.DueDate' = $today; 'Input.CurrencyId' = '1'; 'Input.PlaceOfSupplyId' = '0'; 'Input.PriceBookId' = '1'
       'Input.CostCenterId' = '0'; 'Input.CustomerOrderNo' = $narration; 'Input.RemainderOnAccount' = $remainder }
}
function Bills($route, $party, $side, $id = 0) { (Get "$route/Bills?party=$party&side=$side&id=$id").Content | ConvertFrom-Json }
function MyHids($vind) { @((Db "select hid from fl_header where vind = $vind and fuserid = $($V.UserMin) order by hid").Rows | ForEach-Object { [int]$_.hid }) }
function BillRows($hid) { Db "select b.* from fl_billadjust b join fl_data d on d.fbid = b.fRefId where d.fhid = $hid and d.fsuspendflg <> 2 order by b.freftype, b.fRef" }
function FirstBid($hid) { [int](Scalar "select top 1 fbid from fl_data where fhid = $hid and fsuspendflg <> 2 order by fseqid") }

$before = Db $snapshotSql; $beforeOb = Db $snapshotOb
Db $cleanupOb | Out-Null; Db $cleanup | Out-Null
$pw = NewUser $V.UserMin 'JournalBills' 'Journal,view;Journal,add;Journal,edit;Journal,delete;Opening Balance,view;Opening Balance,add;Opening Balance,edit;Opening Balance,delete;'
try {
    UseJar 'journalbills'; Login 'webtest_journalbills' $pw | Out-Null

    # ---- the form and the bills list (Frm_billadjustment's grid: open bills on the other side, own rows left out)
    $page = Get '/Journal/Create'
    Check 'journal form has the bill adjustment section, a new reference by default' ($page.StatusCode -eq 200 -and $page.Content -match 'id="bills"' -and $page.Content -match 'id="rem-newref"[^>]*checked')
    $cr = Bills '/Journal' $customer 1
    Check 'a credit on the customer lists its open sales invoice bills' ($cr.billWise -and @($cr.bills).Count -gt 0) ("billWise $($cr.billWise), $(@($cr.bills).Count) bills")
    $dr = Bills '/Journal' $customer -1
    Check 'a debit on the customer lists none of them (same side)' ($dr.billWise -and @($dr.bills).Count -eq 0) ("$(@($dr.bills).Count) bills")
    Check 'a cash account takes no bills' (-not (Bills '/Journal' $cash -1).billWise)
    $bill = @($cr.bills)[0]; $second = @($cr.bills)[1]
    $pending = [double]$bill.pending
    $billDue = [datetime]::ParseExact($bill.due, 'dd-MM-yyyy', $null)

    # ---- Journal: customer credited (as a receipt), the oldest bill fully adjusted, the rest on account
    $amount = $pending + 50
    $res = Save '/Journal/Create' (Pairs (JournalHeader 'true') @(@($customer, 0, $amount), @($cash, $amount, 0)) @(, @($bill.billNo, $pending)))
    $j1 = @(MyHids 3901)[-1]
    Check 'journal with bills saved' ($j1 -gt 0 -and $res.Content -match 'Saved Successfully') (@(Errors $res) + "status $($res.StatusCode)")
    $rows = BillRows $j1; $fb = FirstBid $j1
    $onAcc = @($rows.Rows | Where-Object { $_.freftype -eq 2 }); $adj = @($rows.Rows | Where-Object { $_.freftype -eq 3 })
    Check 'rest on account: +50 for the customer on the first row (a credit as it is)' ($rows.Rows.Count -eq 2 -and $onAcc.Count -eq 1 -and [double]$onAcc[0].fAmount -eq 50 -and $onAcc[0].faccid -eq $customer -and $onAcc[0].fRefId -eq $fb) `
        ($rows.Rows | ForEach-Object { "type $($_.freftype) ref $($_.fRef) acc $($_.faccid) amt $($_.fAmount) on $($_.fRefId)" })
    Check 'adjustment: the bill number, +pending, the bill''s due date' ($adj.Count -eq 1 -and [long]$adj[0].fRef -eq [long]$bill.billNo -and [double]$adj[0].fAmount -eq $pending -and $adj[0].fDueDate -eq $billDue -and $adj[0].fRefId -eq $fb)
    Check 'the adjusted bill is no longer open' (@((Bills '/Journal' $customer 1).bills | Where-Object { $_.billNo -eq $bill.billNo }).Count -eq 0)
    Check 'editing it, the bill is listed again with its full pending amount' (@((Bills '/Journal' $customer 1 $j1).bills | Where-Object { $_.billNo -eq $bill.billNo -and [double]$_.pending -eq $pending }).Count -eq 1)
    $edit = Get "/Journal/Edit/$j1"
    Check 'edit form reloads the adjustment and on account' ($edit.Content -match ('"billNo":' + $bill.billNo + ',"amount":' + $pending) -and $edit.Content -match 'id="rem-onacc"[^>]*checked')

    # ---- edit: half adjusted, the rest a new reference that keeps going for the line's account
    $half = [math]::Round($pending / 2, 2)
    $res = Save "/Journal/Edit/$j1" (Pairs (JournalHeader 'false') @(@($customer, 0, $amount), @($cash, $amount, 0)) @(, @($bill.billNo, $half)))
    $rows = BillRows $j1; $fb = FirstBid $j1
    $newRef = @($rows.Rows | Where-Object { $_.freftype -eq 1 })
    Check 'update: new reference for what is not adjusted' ($res.Content -match 'Updated Successfully' -and $rows.Rows.Count -eq 2 -and $newRef.Count -eq 1 -and [double]$newRef[0].fAmount -eq [math]::Round($amount - $half, 2) -and $newRef[0].fRefId -eq $fb -and [long]$newRef[0].fRef -lt 0) (@(Errors $res))
    Check 'update: the bill keeps the other half pending' (@((Bills '/Journal' $customer 1).bills | Where-Object { $_.billNo -eq $bill.billNo -and [math]::Abs([double]$_.pending - ($pending - $half)) -lt 0.005 }).Count -eq 1)

    # ---- refused (Frm_billadjustment / the save's "Invalid Bill Adjustment")
    $res = Save '/Journal/Create' (Pairs (JournalHeader) @(@($customer, 0, 10), @($cash, 10, 0)) @(, @($second.billNo, 20)))
    Check 'adjusting more than the line amount is refused' ($res.Content -match 'more than the line') (@(Errors $res))
    $big = [double]$second.pending + 1; $line = $big + 10
    $res = Save '/Journal/Create' (Pairs (JournalHeader) @(@($customer, 0, $line), @($cash, $line, 0)) @(, @($second.billNo, $big)))
    Check 'adjusting more than a bill''s pending amount is refused' ($res.Content -match 'Invalid Bill Adjustment') (@(Errors $res))
    $res = Save '/Journal/Create' (Pairs (JournalHeader) @(@($customer, 10, 0), @($cash, 0, 10)) @(, @($second.billNo, 5)))
    Check 'a debit on the customer cannot adjust its invoices (same side)' ($res.Content -match 'not an open bill') (@(Errors $res))
    Check 'refused saves wrote nothing' (@(MyHids 3901).Count -eq 1)

    # ---- a cash-only journal writes no bills
    $res = Save '/Journal/Create' (Pairs (JournalHeader) @(@($cash, 0, 5), @(29, 5, 0)))
    $j2 = @(MyHids 3901)[-1]
    Check 'a journal without a customer line has no bills' ($j2 -ne $j1 -and $res.Content -match 'Saved Successfully' -and (BillRows $j2).Rows.Count -eq 0) (@(Errors $res))

    # ---- Opening Balance: the customer's opening debit is a bill (a new reference of -500 dated the day before the year)
    $V.Vind = 4201
    $res = Save '/OpeningBalance/Create' (Pairs @{ 'Input.Number' = 'WT-OBB1'; 'Input.Date' = $today; 'Input.DueDate' = $today; 'Input.CurrencyId' = '1'; 'Input.PlaceOfSupplyId' = '0'
        'Input.PriceBookId' = '1'; 'Input.CostCenterId' = '0'; 'Input.CustomerOrderNo' = 'WT'; 'Input.RemainderOnAccount' = 'false' } @(, @($customer, 500, 0)))
    $V.Vind = 3901
    $ob = [int](Scalar "select isnull(max(hid), 0) from fl_header where vind = 4201 and vno = 'WT-OBB1'")
    $obRows = BillRows $ob
    $obDate = [datetime](Scalar "select fdate from fl_data where fhid = $ob and fseqid = 1")
    Check 'opening balance bill: -500 new reference on its row, dated the day before the year' ($ob -gt 0 -and $obRows.Rows.Count -eq 1 -and $obRows.Rows[0].freftype -eq 1 -and [double]$obRows.Rows[0].fAmount -eq -500 `
        -and $obRows.Rows[0].fDate_ -eq $obDate -and $obDate -eq [datetime]'2026-03-31' -and $obRows.Rows[0].fRefId -eq (FirstBid $ob)) (@(Errors $res))
    $obBill = [long]$obRows.Rows[0].fRef + 432147483648
    Check 'a journal credit lists the opening bill with 500 pending' (@((Bills '/Journal' $customer 1).bills | Where-Object { [long]$_.billNo -eq $obBill -and [double]$_.pending -eq 500 }).Count -eq 1)
    $res = Save '/Journal/Create' (Pairs (JournalHeader) @(@($customer, 0, 300), @($cash, 300, 0)) @(, @($obBill, 300)))
    $j3 = @(MyHids 3901)[-1]
    Check 'journal adjusts 300 of the opening bill' ($res.Content -match 'Saved Successfully' -and @((BillRows $j3).Rows).Count -eq 1 -and [long](BillRows $j3).Rows[0].fRef -eq $obBill -and [double](BillRows $j3).Rows[0].fAmount -eq 300) (@(Errors $res))
    Check 'the opening bill has 200 left' (@((Bills '/Journal' $customer 1).bills | Where-Object { [long]$_.billNo -eq $obBill -and [double]$_.pending -eq 200 }).Count -eq 1)
    $V.Vind = 4201
    $res = Save "/OpeningBalance/Edit/$ob" (Pairs @{ 'Input.Date' = $today; 'Input.DueDate' = $today; 'Input.CurrencyId' = '1'; 'Input.PlaceOfSupplyId' = '0'; 'Input.PriceBookId' = '1'
        'Input.CostCenterId' = '0'; 'Input.CustomerOrderNo' = 'WT'; 'Input.RemainderOnAccount' = 'false' } @(, @($customer, 400, 0)))
    $V.Vind = 3901
    Check 'an opening balance whose bill a journal adjusted cannot be changed' ($res.Content -match 'already adjusted with') (@(Errors $res))
    $t = Token (Get "/OpeningBalance/Delete/$ob").Content
    $res = Post "/OpeningBalance/Delete/$ob" @{ __RequestVerificationToken = $t }
    Check '... nor deleted' ($res.Content -match 'already adjusted with' -and [int](Scalar "select count(*) from fl_header where hid = $ob") -eq 1) (@(Errors $res))

    # ---- deleting the journal removes its bills
    $t = Token (Get "/Journal/Delete/$j3").Content
    $res = Post "/Journal/Delete/$j3" @{ __RequestVerificationToken = $t }
    Check 'deleting the journal removes its bills; the opening bill is open again' ($res.Content -match 'Deleted Successfully' -and [int](Scalar "select count(*) from fl_billadjust where fRef = $obBill") -eq 0 `
        -and @((Bills '/Journal' $customer 1).bills | Where-Object { [long]$_.billNo -eq $obBill -and [double]$_.pending -eq 500 }).Count -eq 1)
}
finally {
    Db $cleanupOb | Out-Null; Db $cleanup | Out-Null
    $same = $true
    foreach ($pair in @(@($before, (Db $snapshotSql)), @($beforeOb, (Db $snapshotOb)))) {
        foreach ($col in $pair[0].Columns.ColumnName) { if ("$($pair[0].Rows[0][$col])" -ne "$($pair[1].Rows[0][$col])") { $same = $false; "      changed: $col $($pair[0].Rows[0][$col]) -> $($pair[1].Rows[0][$col])" } }
    }
    Check 'all voucher, bill, archive and user tables identical after cleanup' $same
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
