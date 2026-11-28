# Parity tests for the web Journal, Contra and Opening Balance saves (frm_salinv voucherfdflg 18 / 19 / 22) against vouchers
# the desktop saved in Manishee00002: each row's account (fdebitacc), the account it posts against (fcreditacc: the second
# line's for the first row, the first line's for the others; the Opening Balance Control A/c 2 for opening balances),
# credit - debit in fdebitamount (opening balance: its negation in fcreditamount). Then the form's checks, view, edit, delete.
$cases = @(
    @{ Vind = 3901; Route = '/Journal'; Users = 9231..9231; Right = 'Journal'; Ref = 4157; Number = $null }
    @{ Vind = 801; Route = '/Contra'; Users = 9232..9232; Right = 'Contra'; Ref = 4154; Number = $null }
    @{ Vind = 4201; Route = '/OpeningBalance'; Users = 9233..9233; Right = 'Opening Balance'; Ref = 4152; Number = 'WT-OB1' }
)
$totalPass = 0; $totalFail = 0

foreach ($case in $cases) {
    $V = @{ Vind = $case.Vind; Route = $case.Route; Users = $case.Users }
    . (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')
    "`n== $($case.Right) ($($case.Vind)) against desktop voucher hid $($case.Ref)"

    # The web form for a desktop journal: number (typed only without a series), date, narration, the hidden header
    # values the form posts, and one line per row (account id, debit or credit).
    function JournalReferenceForm([int]$hid, [string]$number) {
        $h = (Db "select top 1 d.*, hd.fcurrency, hd.fcustomerorderno from fl_data d join fl_header hd on hd.hid = d.fhid where d.fhid = $hid order by d.fseqid").Rows[0]
        $pairs = New-Object System.Collections.Generic.List[object]
        function Add($k, $v) { $pairs.Add(@($k, $v)) }
        if ($number) { Add 'Input.Number' $number }
        Add 'Input.Date' $h.fdate.ToString('yyyy-MM-dd'); Add 'Input.DueDate' $h.fdate.ToString('yyyy-MM-dd')
        Add 'Input.CurrencyId' $h.fcurrency; Add 'Input.PlaceOfSupplyId' $h.fstate; Add 'Input.PriceBookId' $h.fpricebookid
        Add 'Input.CostCenterId' $h.fcostcenter; Add 'Input.CustomerOrderNo' "$($h.fcustomerorderno)".Trim()
        Add 'Input.RemainderOnAccount' 'false'  # the form's default for a journal line's bill: a new reference
        $i = 0
        foreach ($l in (Db "select fdebitacc, fdebitamount from fl_data where fhid = $hid and ffirstrowflag <> 2 order by fseqid").Rows) {
            $amount = [double]$l.fdebitamount
            Add "Input.Lines[$i].PartyId" $l.fdebitacc; Add "Input.Lines[$i].PartyText" ''
            Add "Input.Lines[$i].Debit" $(if ($amount -lt 0) { Inv (-$amount) } else { '' })
            Add "Input.Lines[$i].Credit" $(if ($amount -gt 0) { Inv $amount } else { '' })
            $i++
        }
        $pairs
    }
    function Replace($pairs, $key, $value) { @($pairs | ForEach-Object { if ($_[0] -eq $key) { ,@($key, $value) } else { ,$_ } }) }
    function MyHid { [int](Scalar "select isnull(max(hid), 0) from fl_header where vind = $($V.Vind) and (vno like 'WT-%' or fuserid between $($V.UserMin) and $($V.UserMax))") }

    $before = Db $snapshotSql
    Db $cleanup | Out-Null
    $r = $case.Right
    $pw = NewUser $V.UserMin "Journal$($case.Vind)" "$r,view;$r,add;$r,edit;$r,delete;"
    try {
        Check 'desktop reference voucher present' ([int](Scalar "select count(*) from fl_header where hid = $($case.Ref) and vind = $($V.Vind)") -eq 1)
        UseJar "journal$($case.Vind)"; Login "webtest_journal$($case.Vind)" $pw | Out-Null
        $page = Get "$($V.Route)/Create"
        Check 'entry form: account grid with debit and credit' ($page.StatusCode -eq 200 -and $page.Content -match 'id="journal-lines"' -and $page.Content -match 'Input\.Lines\[1\]\.Credit')
        if ($V.Vind -eq 801) {
            Check 'contra lists cash and bank accounts only' ($page.Content -match 'data-id="3442"' -and $page.Content -match 'data-id="16"' -and $page.Content -notmatch 'data-id="27"')
        }
        if ($V.Vind -eq 4201) {
            Check 'opening balance date is locked' ($page.Content -match 'id="Input_Date"[^>]*readonly')
        }

        # ---- saved like the desktop's
        $form = JournalReferenceForm $case.Ref $case.Number
        $res = Save "$($V.Route)/Create" $form
        $web = MyHid
        Check 'saved' ($web -gt 0 -and $res.Content -match 'Saved Successfully') (@(Errors $res) + "status $($res.StatusCode)")
        if ($web -gt 0) {
            # The references' first line is a customer (Journal 2239, Opening Balance 2348), but the desktop build that saved
            # them dropped its bill (frm_salinv tests "voucherfdflg == 18 && voucherfdflg == 22"). Its bill is checked
            # against the pattern of Journal 4143, saved with one: a new reference on the first row for the line's account,
            # fAmount = the row's fdebitamount (a debit negated), dated the voucher date with that due date.
            CompareVoucher $case.Right $case.Ref $web -NoBills
            $first = (Db "select top 1 fbid, fdebitacc, fdebitamount, fdate, fcostcenter from fl_data where fhid = $web and fsuspendflg <> 2 order by fseqid").Rows[0]
            $type = [int](Scalar "select AccType from flview_accountmaster where mid = $($first.fdebitacc)")
            $updates = "$(Scalar "select fupdatefinance from fl_salesinvoicetransactionsettings where fvoucherindex = $($V.Vind)")" -eq '1'
            $bills = Db "select * from fl_billadjust where fRefId in (select fbid from fl_data where fhid = $web)"
            if ($updates -and $type -in 7, 8, 9) {
                $b = $bills.Rows[0]
                Check 'first line bill: one new reference like the desktop journal 4143' ($bills.Rows.Count -eq 1 -and $b.freftype -eq 1 -and [long]$b.fRef -lt 0 -and $b.fRefId -eq $first.fbid `
                    -and $b.faccid -eq $first.fdebitacc -and [double]$b.fAmount -eq [double]$first.fdebitamount -and $b.fDate_ -eq $first.fdate -and $b.fDueDate -eq $first.fdate -and $b.fcostid -eq $first.fcostcenter) `
                    ($bills.Rows | ForEach-Object { "fRefId $($_.fRefId) fRef $($_.fRef) acc $($_.faccid) amt $($_.fAmount) type $($_.freftype)" })
            }
            else {
                Check 'no bill (not a customer / supplier line, or no Update Finance)' ($bills.Rows.Count -eq 0)
            }

            # ---- view, edit form, resave unchanged
            $view = Get "$($V.Route)/Details/$web"
            Check 'view shows the debit and credit totals' ($view.StatusCode -eq 200 -and $view.Content -match 'Total Debit' -and $view.Content -match 'Total Credit')
            $edit = Get "$($V.Route)/Edit/$web"
            Check 'edit form loads the lines' ($edit.StatusCode -eq 200 -and $edit.Content -match 'name="Input\.Lines\[0\]\.(Debit|Credit)"[^>]*\svalue="[0-9]')
            $res = Save "$($V.Route)/Edit/$web" (Replace (JournalReferenceForm $case.Ref $null) 'Input.CustomerOrderNo' 'WT edited')
            Check 'update keeps the rows' ($res.Content -match 'Updated Successfully' -and [int](Scalar "select count(*) from fl_data where fhid = $web and fsuspendflg <> 2") -eq [int](Scalar "select count(*) from fl_data where fhid = $($case.Ref)")) (@(Errors $res))
            Check 'update stores the narration' ("$(Scalar "select fcustomerorderno from fl_header where hid = $web")" -eq 'WT edited')
        }

        # ---- the desktop's checks
        $bad = JournalReferenceForm $case.Ref 'WT-BAD'
        $bad = Replace $bad 'Input.Lines[0].PartyId' '0'
        $res = Save "$($V.Route)/Create" $bad
        Check 'a line without an account is refused' ($res.Content -match 'Line 1: Please Select') (@(Errors $res))
        $both = Replace (Replace (JournalReferenceForm $case.Ref 'WT-BAD') 'Input.Lines[0].Debit' '10') 'Input.Lines[0].Credit' '10'
        $res = Save "$($V.Route)/Create" $both
        Check 'a debit and a credit on one line are refused' ($res.Content -match 'not both') (@(Errors $res))
        if ($V.Vind -ne 4201) {
            $unbalanced = JournalReferenceForm $case.Ref 'WT-BAD'
            $unbalanced = Replace $unbalanced 'Input.Lines[1].Debit' $(if (@($unbalanced | Where-Object { $_[0] -eq 'Input.Lines[1].Debit' })[0][1]) { '1' } else { '' })
            $unbalanced = Replace $unbalanced 'Input.Lines[1].Credit' $(if (@($unbalanced | Where-Object { $_[0] -eq 'Input.Lines[1].Credit' })[0][1]) { '1' } else { '' })
            $res = Save "$($V.Route)/Create" $unbalanced
            Check 'debits not equal to credits are refused' ($res.Content -match 'Debit Does Not Equal to Credit Amount') (@(Errors $res))
        }
        if ($V.Vind -eq 3901) {
            # Customer 2239 (type 7) on the second line (frm_salinv 2026: only the first line may be a customer / supplier).
            $swap = JournalReferenceForm $case.Ref 'WT-BAD'
            $swap = Replace (Replace $swap 'Input.Lines[0].PartyId' '29') 'Input.Lines[1].PartyId' '2239'
            $res = Save "$($V.Route)/Create" $swap
            Check 'a customer on a later line is refused' ($res.Content -match 'can only be on the first line') (@(Errors $res))
        }
        Check 'refused saves wrote nothing' ([int](Scalar "select count(*) from fl_header where vind = $($V.Vind) and (vno like 'WT-BAD%' or (fuserid between $($V.UserMin) and $($V.UserMax) and hid <> $web))") -eq 0)

        if ($web -gt 0) {
            $t = Token (Get "$($V.Route)/Delete/$web").Content
            $res = Post "$($V.Route)/Delete/$web" @{ __RequestVerificationToken = $t }
            Check 'delete archives the voucher' ($res.Content -match 'Deleted Successfully' -and [int](Scalar "select count(*) from fl_headerdelete where hid = $web") -eq 1)
        }
    }
    finally {
        Db $cleanup | Out-Null
        $after = Db $snapshotSql
        $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
        Check 'all voucher, bill, archive and user tables identical after cleanup' $same
        Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
    }
    $totalPass += $pass; $totalFail += $fail
}
"`n$totalPass passed, $totalFail failed"
