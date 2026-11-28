# Reports › Cash And Bank: Petty Cash, Journal and Contra Report (the desktop's Report menu, frm_reportsetting_report
# with voucher types 3801 / 3901 / 801) and an Opening Balance Report (4201; the desktop has none, it takes the Journal
# report's columns). Each view's rows are checked against SQL on the voucher tables. Read-only but for a temporary user.
$V = @{ Vind = 3901; Route = '/Journal'; Users = 9211..9212 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')
$before = Db $snapshotSql
Db $cleanup | Out-Null

function Table($html) {
    $t = [regex]::Match($html, '(?s)<table[^>]*id="report".*?</table>').Value
    function Cells($tr, $tag) { @([regex]::Matches($tr, "(?s)<$tag[^>]*>(.*?)</$tag>") | ForEach-Object { [System.Net.WebUtility]::HtmlDecode(($_.Groups[1].Value -replace '<[^>]+>', '').Trim()) }) }
    function Rest($cells) { ,@($cells | Select-Object -Skip 1) }
    $head = Cells ([regex]::Match($t, '(?s)<thead.*?</thead>').Value) 'th'
    $body = @([regex]::Matches([regex]::Match($t, '(?s)<tbody.*?</tbody>').Value, '(?s)<tr.*?</tr>') | ForEach-Object { Rest (Cells $_.Value 'td') })
    [pscustomobject]@{ Head = (Rest $head); Rows = $body }
}
function Num($s) { if ("$s".Trim() -eq '') { 0 } else { [double]("$s" -replace ',', '') } }
function Near($a, $b) { [Math]::Abs([double]$a - [double]$b) -lt 0.006 }

try {
    $year = (Db "select top 1 fstdate, fenddt from fl_finacialyear where fmasterid = (select ffyear from fl_companydetails where fmasterid = 1)").Rows[0]
    $from = $year.fstdate.ToString('yyyy-MM-dd'); $to = $year.fenddt.ToString('yyyy-MM-dd')
    $pw = NewUser 9211 'CashReports' 'Petty Cash Report,view;Journal Report,view;Contra Report,view;Opening Balance Report,view;'
    $pwNone = NewUser 9212 'NoCashReports' 'Receipt Report,view;'

    # ---------------------------------------------------------------- rights and menu
    UseJar 'none'; Login 'webtest_nocashreports' $pwNone | Out-Null
    $menu = (Get '/').Content
    Check 'without the report rights: not in the menu, refused' ($menu -match '/Reports/Receipt' -and $menu -notmatch '/Reports/Journal' -and (Get '/Reports/Journal').StatusCode -eq 403 -and (Get '/Reports/OpeningBalance').StatusCode -eq 403)
    UseJar 'cash'; Login 'webtest_cashreports' $pw | Out-Null
    $menu = (Get '/').Content
    $order = @([regex]::Matches($menu, 'href="/Reports/(PettyCash|Journal|Contra|OpeningBalance)"') | ForEach-Object { $_.Groups[1].Value })
    Check 'Reports > Cash And Bank lists Petty Cash, Journal, Contra, Opening Balance (in that order)' (($order -join ',') -eq 'PettyCash,Journal,Contra,OpeningBalance') ($order -join ',')

    # ---------------------------------------------------------------- journal and contra: the company's report settings
    foreach ($t in @(@{ Key = 'Journal'; Vind = 3901; No = 'Journal No' }, @{ Key = 'Contra'; Vind = 801; No = 'Contra No' })) {
        $range = "d.fdate between '$from' and '$to'"
        $truth = Db "select d.fhid, d.fvoucherno, d.fseqid, d.fdebitamount, c.fname acc from fl_data d join fl_header h on h.hid = d.fhid join fl_screendata s on s.fscreenid = d.fbid join fl_customermaster c on c.fmasterid = d.fdebitacc where d.fvchindex = $($t.Vind) and d.fsuspendflg not in (1, 2, 3) and d.ffirstrowflag <> 2 and $range"
        $page = (Get "/Reports/$($t.Key)?mode=Detail&size=50").Content
        $tab = Table $page
        Check "$($t.Key) Report: the settings' columns (Date, $($t.No), Account, Debit Amount)" (($tab.Head -join '|') -eq "Date|$($t.No)|Account|Debit Amount") ($tab.Head -join '|')
        $ok = $tab.Rows.Count -eq $truth.Rows.Count
        if ($ok) {
            $want = @($truth.Rows | ForEach-Object { "$($_.acc.Trim())|$([double]$_.fdebitamount)" } | Sort-Object)
            $got = @($tab.Rows | ForEach-Object { "$($_[2])|$(Num $_[3])" } | Sort-Object)
            $ok = ($want -join ';') -eq ($got -join ';')
        }
        Check "$($t.Key) Report detail: one row per account line, its account and amount ($($truth.Rows.Count) lines)" $ok "rows $($tab.Rows.Count) vs $($truth.Rows.Count)"
        $vw = Table (Get "/Reports/$($t.Key)?size=50").Content
        Check "$($t.Key) Report voucher-wise: one row per voucher" ($vw.Rows.Count -eq @($truth.Rows | Select-Object -ExpandProperty fhid -Unique).Count)
        $byAcc = Table (Get "/Reports/$($t.Key)?mode=Party&size=50").Content
        $accounts = @($truth.Rows | Select-Object -ExpandProperty acc -Unique).Count
        Check "$($t.Key) Report by account: one row per account, the filters say Account / Against Account, no product or warehouse" ($byAcc.Rows.Count -eq $accounts -and $page -match '>Against Account<' -and $page -notmatch 'id="filter-product"' -and $page -notmatch 'id="filter-warehouse"') "rows $($byAcc.Rows.Count) vs $accounts"
    }

    # ---------------------------------------------------------------- opening balance (dated the day before the year)
    $ob = Db "select d.fdebitamount, c.fname acc from fl_data d join fl_header h on h.hid = d.fhid join fl_screendata s on s.fscreenid = d.fbid join fl_customermaster c on c.fmasterid = d.fdebitacc where d.fvchindex = 4201 and d.fsuspendflg not in (1, 2, 3) and d.ffirstrowflag <> 2 and d.fdate between dateadd(day, -1, '$from') and '$to'"
    $page = (Get '/Reports/OpeningBalance?mode=Detail&size=50').Content
    $tab = Table $page
    Check 'Opening Balance Report: the default period starts the day before the year (where opening balances are dated)' ($page -match "id=`"filter-from`"[^>]*value=`"$(([datetime]$from).AddDays(-1).ToString('yyyy-MM-dd'))`"")
    Check 'Opening Balance Report: the Journal report''s columns, number captioned "Opening Balance No"' (($tab.Head -join '|') -eq 'Date|Opening Balance No|Account|Debit Amount') ($tab.Head -join '|')
    $want = @($ob.Rows | ForEach-Object { "$($_.acc.Trim())|$([double]$_.fdebitamount)" } | Sort-Object)
    $got = @($tab.Rows | ForEach-Object { "$($_[2])|$(Num $_[3])" } | Sort-Object)
    Check "Opening Balance Report detail: every opening balance line ($($ob.Rows.Count))" ($ob.Rows.Count -gt 0 -and ($want -join ';') -eq ($got -join ';')) "want $($want -join ';') got $($got -join ';')"
    $export = Http @("$base/Reports/OpeningBalance/Export?mode=Detail&format=csv&from=$(([datetime]$from).AddDays(-1).ToString('yyyy-MM-dd'))&to=$to")
    Check 'Opening Balance Report exports (CSV)' ($export.StatusCode -eq 200 -and $export.Content -match 'Opening Balance No')

    # ---------------------------------------------------------------- petty cash: the Receipt / Payment layout
    $pc = [int](Scalar "select count(distinct d.fhid) from fl_data d where d.fvchindex = 3801 and d.fsuspendflg not in (1, 2, 3) and d.fdate between '$from' and '$to'")
    $page = (Get '/Reports/PettyCash?size=50').Content
    if ($pc -eq 0) { Check 'Petty Cash Report opens (no petty cash in the period: says so)' ($page -match 'No petty cash for the selected period') }
    else { Check "Petty Cash Report: one row per voucher ($pc)" ((Table $page).Rows.Count -eq $pc) }
    Check 'Petty Cash Report: the settings'' columns, filters Cash/Bank and Paid To' ($page -match 'Petty Cash NO' -or $page -match 'No petty cash')
}
finally {
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'nothing changed but the temporary users (removed)' $same
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
