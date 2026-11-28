# Parity test for the web Sales Return save against the desktop's reference returns (docs/migration/reference/returns-*):
# return 2 (IGST, Apple, average-cost stock value as the desktop last saved it, adjusted against invoice bill 42) and return 1 (deleted by the
# desktop; discount, new reference) - plus edit, bill adjustment rules and delete.
$V = @{ Vind = 101; Route = '/SalesReturn'; Users = 9109..9110 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')

$r2 = [int](Scalar "select hid from fl_header where vind = 101 and vno = '2'")
$r3 = [int](Scalar "select isnull(max(hid), 0) from fl_header where vind = 101 and vno = '3'")
$r1 = [int](Scalar "select max(hid) from fl_headerdelete where vind = 101 and vno = '1'")
$bill42Before = [double](Scalar "select sum(fAmount) from fl_billadjust where faccid = 349 and (fRef = 42 or fRef = 42 - 432147483648)")

$before = Db $snapshotSql
Db $cleanup | Out-Null
$pw = @{}
$pw[9109] = NewUser 9109 'ReturnClerk' 'Sales Return,view;Sales Return,add;Sales Return,edit;Sales Return,delete;Sales Return,suspend;'
$pw[9110] = NewUser 9110 'ReturnViewer' 'Sales Return,view;'

try {
    Check 'desktop reference returns present' ($r2 -gt 0 -and $r3 -gt 0 -and $r1 -gt 0) "r2=$r2 r3=$r3 r1(archived)=$r1"
    UseJar 'viewer'; Login 'webtest_returnviewer' $pw[9110] | Out-Null
    Check 'view-only: register opens, create refused' ((Get '/SalesReturn').StatusCode -eq 200 -and (Get '/SalesReturn/Create').StatusCode -eq 403)

    UseJar 'clerk'; Login 'webtest_returnclerk' $pw[9109] | Out-Null
    $page = Get '/SalesReturn/Create'
    Check 'create form: Return No, Customer, Bill adjustment section' ($page.StatusCode -eq 200 -and $page.Content -match '>Return No \*<' -and $page.Content -match '>Customer \*<' -and $page.Content -match 'Bill adjustment')
    $bills = (Get '/SalesReturn/Bills?party=349&id=0').Content
    Check 'open bills of the customer list invoice bill 42 with its pending amount' ($bills -match '"billNo":42,' -and $bills -match ('"pending":' + [regex]::Escape((([math]::Abs($bill42Before)).ToString([Globalization.CultureInfo]::InvariantCulture)))))

    # ---------------------------------------------------------------- return 3 (2026-10-03): the average-cost reference
    # Entered after invoices 5 and 15 changed Apple's history; valued in the ledger the desktop saw (return 2 in place).
    if ($r3 -gt 0) {
        HideFromLedger $r3
        $r = Save '/SalesReturn/Create' (ReferenceForm $r3 'WT-R3')
        $web3 = WebHid 'WT-R3'
        Check 'saved: return 3 (other customer, Apple at 250, adjusted against bill 43)' ($web3 -gt 0 -and $r.Content -match 'Saved Successfully') (@(Errors $r) + "status $($r.StatusCode)")
        RestoreHidden
        if ($web3 -gt 0) {
            CompareVoucher 'WT-R3' $r3 $web3
            $deskAvg = [double](Scalar "select favgrate from fl_data where fhid = $r3 and ffirstrowflag = 0")
            Check "average-cost stock value as the desktop ($deskAvg per Pcs)" ([double](Scalar "select fstockvalue from fl_data where fhid = $web3 and ffirstrowflag = 0") -eq [double](Scalar "select fstockvalue from fl_data where fhid = $r3 and ffirstrowflag = 0") -and [double](Scalar "select favgrate from fl_data where fhid = $web3 and ffirstrowflag = 0") -eq $deskAvg)
            # Undo now, so return 3's adjustment of bill 43 and its stock do not affect the return 2 checks below.
            $t = Token (Get "/SalesReturn/Delete/$web3").Content
            Post "/SalesReturn/Delete/$web3" @{ __RequestVerificationToken = $t } | Out-Null
        }
    }

    # ---------------------------------------------------------------- return 2: everything but the stock value
    # Return 2 was valued before invoices 5 and 15 were edited (2026-10-03), so its stored average cost is stale;
    # return 3 above checks the average cost against the desktop.
    $ignoreStock = @($ignore.fl_data); $ignore.fl_data = $ignoreStock + 'fstockvalue', 'favgrate'
    HideFromLedger $r2
    $r = Save '/SalesReturn/Create' (ReferenceForm $r2 'WT-R2')
    $web = WebHid 'WT-R2'
    Check 'saved: IGST return of Apple adjusted against invoice bill 42' ($web -gt 0 -and $r.Content -match 'Saved Successfully') (@(Errors $r) + "status $($r.StatusCode)")
    RestoreHidden   # compare with the desktop voucher back in place
    if ($web -gt 0) {
        CompareVoucher 'WT-R2' $r2 $web
        Check 'fully adjusted: no new reference row' ([int](Scalar "select count(*) from fl_billadjust b join fl_data d on d.fbid = b.fRefId where d.fhid = $web and b.freftype = 1") -eq 0)
    }

    # ---------------------------------------------------------------- edit: two lines, no adjustment -> the desktop's edited return 2
    $two = ReferenceForm $r2 'WT-REDIT' @{ 'Input.Lines[1].ProductId' = '3'; 'Input.Lines[1].ProductText' = ''; 'Input.Lines[1].Description' = 'Apple'; 'Input.Lines[1].UnitId' = '24'; 'Input.Lines[1].Quantity' = '1'; 'Input.Lines[1].Rate' = '365'; 'Input.Lines[1].TaxId' = '4'; 'Input.Adjustments[0].Amount' = '' }
    $r = Save '/SalesReturn/Create' $two
    $editHid = WebHid 'WT-REDIT'
    Check 'two-line return saved with a new reference (no adjustment)' ($editHid -gt 0 -and [int](Scalar "select count(*) from fl_billadjust b join fl_data d on d.fbid = b.fRefId where d.fhid = $editHid and b.freftype = 1") -eq 1) (Errors $r)
    HideFromLedger $r2; HideFromLedger $web   # the desktop voucher and the first web copy, so the edit is valued like the desktop's edit
    $r = Save "/SalesReturn/Edit/$editHid" (ReferenceForm $r2 'WT-REDIT')
    Check 'edit saved' ($r.Content -match 'Saved Successfully: WT-REDIT') (Errors $r)
    RestoreHidden
    CompareVoucher 'WT-REDIT (edited)' $r2 $editHid
    Check 'edit: the header records the editing user and computer' ([int](Scalar "select fuserid from fl_header where hid = $editHid") -eq 9109 -and (Scalar "select Computername from fl_header where hid = $editHid") -eq 'Manishee Web')

    # ---------------------------------------------------------------- adjustment rules
    $over = ReferenceForm $r2 'WT-RBAD' @{ 'Input.Adjustments[0].Amount' = '999999' }
    $r = Save '/SalesReturn/Create' $over
    Check 'adjusting more than the bill''s pending amount -> Invalid Bill Adjustment' ((Errors $r) -match 'Invalid Bill Adjustment' -and (WebHid 'WT-RBAD') -eq 0) (Errors $r)
    $r = Save '/SalesReturn/Create' (ReferenceForm $r2 'WT-RBAD' @{ 'Input.Adjustments[0].BillNo' = '999999'; 'Input.Adjustments[0].Amount' = '10' })
    Check 'unknown bill rejected' ((Errors $r) -match 'not an open bill' -and (WebHid 'WT-RBAD') -eq 0) (Errors $r)
    $r = Save '/SalesReturn/Create' (ReferenceForm $r2 'WT-RPART' @{ 'Input.Adjustments[0].Amount' = '100' })
    $part = WebHid 'WT-RPART'
    $rows = Db "select b.freftype, b.fRef, b.fAmount from fl_billadjust b join fl_data d on d.fbid = b.fRefId where d.fhid = $part order by b.freftype"
    Check 'partial adjustment: new reference for the rest (+308.80) then the adjustment (+100 against bill 42)' ($rows.Rows.Count -eq 2 -and $rows.Rows[0].freftype -eq 1 -and [double]$rows.Rows[0].fAmount -eq 308.8 -and [long]$rows.Rows[0].fRef -lt 0 -and $rows.Rows[1].freftype -eq 3 -and [long]$rows.Rows[1].fRef -eq 42 -and [double]$rows.Rows[1].fAmount -eq 100) (Errors $r)
    $r = Save '/SalesReturn/Create' (ReferenceForm $r2 'WT-RSUS') 'suspend'
    Check 'suspended return writes no bill rows (adjustment ignored)' ((WebHid 'WT-RSUS') -gt 0 -and [int](Scalar "select count(*) from fl_billadjust b join fl_data d on d.fbid = b.fRefId where d.fhid = $(WebHid 'WT-RSUS')") -eq 0) (Errors $r)

    # ---------------------------------------------------------------- return 1 (the desktop deleted it): compared with its archive
    $r = Save '/SalesReturn/Create' (ArchivedForm $r1 'WT-R1')
    $web1 = WebHid 'WT-R1'
    Check 'saved: return 1 (discount, earlier date)' ($web1 -gt 0 -and $r.Content -match 'Saved Successfully') (Errors $r)
    if ($web1 -gt 0) { CompareArchived 'WT-R1' $r1 $web1 }

    Check 'register and view work' ((Get '/SalesReturn').Content -match 'WT-R2' -and (Get "/SalesReturn/Details/$web").StatusCode -eq 200)

    # ---------------------------------------------------------------- delete
    $t = Token (Get "/SalesReturn/Delete/$part").Content
    $r = Post "/SalesReturn/Delete/$part" @{ __RequestVerificationToken = $t }
    Check 'delete removes the return and its bill rows (incl. the adjustment)' ($r.Content -match 'Deleted Successfully' -and [int](Scalar "select count(*) from fl_billadjust where fRefId in (select fbid from fl_datadelete where fhid = $part)") -eq 0)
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
