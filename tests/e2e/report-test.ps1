# Voucher reports (desktop Report menu → frm_reportsetting_report): every view's figures checked against SQL computed
# straight from the voucher tables. Grouped rows must carry correct totals (amounts summed, the net counted once per
# voucher) — not the desktop's stored "max", which shows a voucher's largest line. Read-only: nothing is written except
# a temporary user.
$V = @{ Vind = 3000; Route = '/SalesInvoice'; Users = 9201..9202 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')
$before = Db $snapshotSql
Db $cleanup | Out-Null

# The report table as text cells: header captions, body rows, totals row. The screen's S.No column is left out, so the
# cells line up with the report settings and the export; the totals row's first cell is its "Total" label.
function Table($html) {
    $t = [regex]::Match($html, '(?s)<table[^>]*id="report".*?</table>').Value
    function Cells($tr, $tag) { @([regex]::Matches($tr, "(?s)<$tag[^>]*>(.*?)</$tag>") | ForEach-Object { [System.Net.WebUtility]::HtmlDecode(($_.Groups[1].Value -replace '<[^>]+>', '').Trim()) }) }
    function Rest($cells) { ,@($cells | Select-Object -Skip 1) }
    $head = Cells ([regex]::Match($t, '(?s)<thead.*?</thead>').Value) 'th'
    $body = @([regex]::Matches([regex]::Match($t, '(?s)<tbody.*?</tbody>').Value, '(?s)<tr.*?</tr>') | ForEach-Object { Rest (Cells $_.Value 'td') })
    $foot = Cells ([regex]::Match($t, '(?s)<tfoot.*?</tfoot>').Value) 'td'
    [pscustomobject]@{ Head = (Rest $head); Rows = $body; Foot = (Rest $foot); FootLabel = @($foot)[0] }
}
function Col($table, $label) { [array]::IndexOf($table.Head, $label) }
function Num($s) { if ("$s".Trim() -eq '') { 0 } else { [double]("$s" -replace ',', '') } }
function Near($a, $b) { [Math]::Abs([double]$a - [double]$b) -lt 0.006 }
# The report is paged on screen: the largest page size, and every page after the first is fetched and its rows added.
function Report($type, $query = '') {
    $sep = if ($query) { '&' } else { '?' }
    $html = (Get "/Reports/$type$query$($sep)size=50").Content
    if ($html -match 'Page 1 of (\d+)') {
        $rows = for ($p = 2; $p -le [int]$Matches[1]; $p++) {
            [regex]::Match((Get "/Reports/$type$query$($sep)size=50&page=$p").Content, '(?s)<tbody>(.*?)</tbody>').Groups[1].Value
        }
        $html = $html.Replace('</tbody>', ($rows -join '') + '</tbody>')
    }
    $html
}

try {
    $year = (Db "select top 1 fstdate, fenddt from fl_finacialyear where fmasterid = (select ffyear from fl_companydetails where fmasterid = 1)").Rows[0]
    $from = $year.fstdate.ToString('yyyy-MM-dd'); $to = $year.fenddt.ToString('yyyy-MM-dd')
    $range = "d.fdate between '$from' and '$to'"
    $pw = NewUser 9201 'Reports' 'Sales Invoice,view;Receipt,view;'
    UseJar 'reports'; Login 'webtest_reports' $pw | Out-Null

    # Per-voucher truth: lines summed, the net and round-off from the footer.
    $truth = Db @"
select h.hid, max(d.fvoucherno) vno, sum(d.fqty) qty, sum(d.fgross) gross, sum(s.fcgstval) cgst, max(f.fscreenvalue16) net, max(f.fscreenvalue15) roff, count(*) lines,
       max(d.fdate) dt, max(d.fdebitacc) party
from fl_data d join fl_header h on h.hid = d.fhid join fl_screendata s on s.fscreenid = d.fbid left join fl_screenfooter f on f.fscreenid = h.hid
where d.fvchindex = 3000 and d.fsuspendflg not in (1, 2, 3) and d.ffirstrowflag <> 2 and $range group by h.hid
"@
    $byNo = @{}; foreach ($r in $truth.Rows) { $byNo["$($r.vno)".Trim()] = $r }
    $netTotal = ($truth.Rows | Measure-Object net -Sum).Sum; $grossTotal = ($truth.Rows | Measure-Object gross -Sum).Sum

    # ---------------------------------------------------------------- menu, page
    $start = (Get '/').Content
    Check 'Reports menu lists the reports the user may view (Sales Invoice, Receipt only)' ($start -match '>\s*Reports</a>' -and $start -match '/Reports/SalesInvoice' -and $start -match '/Reports/Receipt' -and $start -notmatch '/Reports/PurchaseBill')
    $page = Report 'SalesInvoice'
    Check 'printed copy: company and "Printed by <user> on <time>" (print-only heading)' ($page -match '(?s)d-none d-print-flex[^>]*>\s*<span class="fw-bold fs-5">[^<]+</span>\s*<span[^>]*>Printed by webtest_reports on <span id="printed-at">\d\d-\d\d-\d{4} \d\d:\d\d [AP]M</span>')
    Check 'dates default to the selected financial year' ($page -match "id=`"filter-from`"[^>]*value=`"$from`"" -and $page -match "id=`"filter-to`"[^>]*value=`"$to`"")
    Check 'period list (the desktop''s date list) shows the current financial year by default, a range once dates are given' ($page -match "(?s)id=`"filter-range`"[^>]*data-year-start=`"$from`".*?<option value=`"fy`" selected=`"selected`">Current financial year<" -and $page -match '<option value="today">Today<' -and (Report 'SalesInvoice' "?from=$from&to=$from") -match '<option value="range" selected="selected">Date range<')
    Check 'close button goes to the home page' ($page -match '<a (?=[^>]*href="/")[^>]*title="Close the report"')

    # ---------------------------------------------------------------- voucher-wise: real totals per voucher
    $t = Table $page
    $cols = Db "select falies from fl_reportvchcolumn where fflg = 3000 and fcol2 = 'voucherwise' and fvisible <> 'false' order by try_cast(findex as int), freportid"
    Check 'voucher-wise columns and captions come from the report settings (fl_reportvchcolumn)' ((@($cols.Rows | ForEach-Object { "$($_.falies)".Trim() }) -join '|') -eq ($t.Head -join '|')) "$($t.Head -join '|')"
    Check "one row per voucher in the year ($($truth.Rows.Count))" ($t.Rows.Count -eq $truth.Rows.Count)
    $iNo = Col $t 'Invoice No'; $iGross = Col $t 'Gross'; $iQty = Col $t 'Quantity'; $iCgst = Col $t 'CGST Value'; $iNet = Col $t 'Net Amount'; $iRoff = Col $t 'Roff'
    $bad = @(foreach ($row in $t.Rows) {
        $x = $byNo[$row[$iNo]]
        if (-not $x -or -not (Near (Num $row[$iGross]) $x.gross) -or -not (Near (Num $row[$iQty]) $x.qty) -or -not (Near (Num $row[$iCgst]) $x.cgst) -or -not (Near (Num $row[$iNet]) $x.net) -or -not (Near (Num $row[$iRoff]) $x.roff)) { "$($row[$iNo]): gross $($row[$iGross]) qty $($row[$iQty]) cgst $($row[$iCgst]) net $($row[$iNet])" }
    })
    Check 'every voucher row: quantity, gross and CGST summed over its lines; net and round-off as stored' ($bad.Count -eq 0) ($bad | Select-Object -First 5)
    $multi = @($truth.Rows | Where-Object { $_.lines -gt 1 })
    if ($multi.Count) { $m = $multi[0]; Check "multi-line voucher $($m.vno): gross $($m.gross) (the desktop's max shows one line)" (Near (Num (@($t.Rows | Where-Object { $_[$iNo] -eq "$($m.vno)".Trim() })[0][$iGross])) $m.gross) }
    Check "totals row: net $netTotal, gross $grossTotal" ($t.FootLabel -eq 'Total' -and (Near (Num $t.Foot[$iNet]) $netTotal) -and (Near (Num $t.Foot[$iGross]) $grossTotal))
    $nos = @($t.Rows | ForEach-Object { $_[$iNo] }); $numeric = @($nos | Where-Object { $_ -match '^\d+$' } | ForEach-Object { [int]$_ })
    Check 'vouchers in natural number order (2 before 10)' (($numeric -join ',') -eq (($numeric | Sort-Object) -join ','))
    Check 'voucher rows link to the voucher' ($page -match '<a [^>]*href="/SalesInvoice/Details/\d+"')

    # ---------------------------------------------------------------- suspended / imported vouchers (desktop "Suspend Only")
    $suspNos = @((Db "select distinct d.fvoucherno from fl_data d where d.fvchindex = 3000 and d.fsuspendflg = 1 and d.ffirstrowflag <> 2 and $range").Rows | ForEach-Object { "$($_.fvoucherno)".Trim() })
    $otherNos = @((Db "select distinct d.fvoucherno from fl_data d where d.fvchindex = 3000 and d.fsuspendflg in (1, 3) and d.ffirstrowflag <> 2 and $range").Rows | ForEach-Object { "$($_.fvoucherno)".Trim() })
    Check 'default view leaves out suspended and transaction-import vouchers' (@($nos | Where-Object { $otherNos -contains $_ -and -not $byNo.ContainsKey($_) }).Count -eq 0)
    $st = Table (Report 'SalesInvoice' '?suspended=true')
    $sNo = Col $st 'Invoice No'
    Check "suspended only: the $($suspNos.Count) suspended voucher(s)" ((@($st.Rows | ForEach-Object { $_[$sNo] } | Sort-Object) -join ',') -eq (@($suspNos | Sort-Object) -join ','))

    # ---------------------------------------------------------------- detail: one row per line, line nets
    $d = Table (Report 'SalesInvoice' '?mode=Detail')
    $lineCount = ($truth.Rows | Measure-Object lines -Sum).Sum
    Check "detail: one row per line ($lineCount)" ($d.Rows.Count -eq $lineCount)
    $dGross = Col $d 'Gross'
    Check 'detail: gross total equals the voucher-wise total' (Near (Num $d.Foot[$dGross]) $grossTotal)

    # ---------------------------------------------------------------- month / week / year
    $mt = Table (Report 'SalesInvoice' '?mode=Month')
    $months = Db "select year(dt) y, month(dt) m, sum(net) net from (select h.hid, max(d.fdate) dt, max(f.fscreenvalue16) net from fl_data d join fl_header h on h.hid = d.fhid join fl_screendata s on s.fscreenid = d.fbid left join fl_screenfooter f on f.fscreenid = h.hid where d.fvchindex = 3000 and d.fsuspendflg not in (1, 2, 3) and d.ffirstrowflag <> 2 and $range group by h.hid) v group by year(dt), month(dt) order by 1, 2"
    $mNet = Col $mt 'Net Amount'
    $mBad = @(for ($i = 0; $i -lt $months.Rows.Count; $i++) {
        $want = "{0}-{1}" -f [Globalization.CultureInfo]::InvariantCulture.DateTimeFormat.GetMonthName($months.Rows[$i].m), $months.Rows[$i].y
        if ($i -ge $mt.Rows.Count -or $mt.Rows[$i][0] -ne $want -or -not (Near (Num $mt.Rows[$i][$mNet]) $months.Rows[$i].net)) { "$want expected $($months.Rows[$i].net), got $($mt.Rows[$i] -join ' | ')" } })
    Check "month-wise: one row per month labelled like the desktop (April-2026), each voucher's net counted once ($($months.Rows.Count) months)" ($mt.Rows.Count -eq $months.Rows.Count -and $mBad.Count -eq 0) ($mBad | Select-Object -First 3)
    $wk = Table (Report 'SalesInvoice' '?mode=Week')
    Check 'week-wise: labels like 2026-April(14week) and the same net total' ($wk.Rows.Count -gt 0 -and $wk.Rows[0][0] -match '^\d{4}-[A-Z][a-z]+\(\d+week\)$' -and (Near (Num $wk.Foot[(Col $wk 'Net Amount')]) $netTotal)) "$($wk.Rows[0][0])"
    $yrPage = Report 'SalesInvoice' "?mode=Year&from=$to&to=$to"
    $yr = Table $yrPage
    $allNet = [double](Scalar "select isnull(sum(net), 0) from (select max(f.fscreenvalue16) net from fl_data d join fl_header h on h.hid = d.fhid join fl_screendata s on s.fscreenid = d.fbid left join fl_screenfooter f on f.fscreenid = h.hid where d.fvchindex = 3000 and d.fsuspendflg not in (1, 2, 3) and d.ffirstrowflag <> 2 group by h.hid) v")
    Check 'year-wise: financial years (2026-2027), all dates (as the desktop), net of every voucher' ($yr.Rows.Count -ge 1 -and $yr.Rows[0][0] -match '^\d{4}-\d{4}$' -and (Near (Num $yr.Foot[(Col $yr 'Net Amount')]) $allNet) -and $yrPage -match 'dates are not applied')

    # ---------------------------------------------------------------- by party / account / product / cost center / warehouse
    foreach ($m in 'Party', 'Account', 'CostCenter', 'Warehouse') {
        $x = Table (Report 'SalesInvoice' "?mode=$m")
        Check "by $($m): net total equals the voucher-wise total" ($x.Rows.Count -gt 0 -and (Near (Num $x.Foot[(Col $x 'Net Amount')]) $netTotal)) "$($x.Foot -join ' | ')"
    }
    $pt = Table (Report 'SalesInvoice' '?mode=Party')
    $parties = Db "select (select fname from fl_customermaster where fmasterid = party) name, sum(net) net from (select max(d.fdebitacc) party, max(f.fscreenvalue16) net from fl_data d join fl_header h on h.hid = d.fhid join fl_screendata s on s.fscreenid = d.fbid left join fl_screenfooter f on f.fscreenid = h.hid where d.fvchindex = 3000 and d.fsuspendflg not in (1, 2, 3) and d.ffirstrowflag <> 2 and $range group by h.hid) v group by party"
    $pBad = @(foreach ($p in $parties.Rows) { $row = @($pt.Rows | Where-Object { $_[0] -eq "$($p.name)".Trim() }); if ($row.Count -ne 1 -or -not (Near (Num $row[0][(Col $pt 'Net Amount')]) $p.net)) { "$($p.name): expected $($p.net)" } })
    Check "by customer: each customer's net = its vouchers' nets ($($parties.Rows.Count) customers)" ($pBad.Count -eq 0) $pBad
    $pr = Table (Report 'SalesInvoice' '?mode=Product')
    $prodGross = Db "select (select fname from fl_productmaster where fmasterid = d.fprodid) name, sum(d.fgross) gross from fl_data d join fl_screendata s on s.fscreenid = d.fbid where d.fvchindex = 3000 and d.fsuspendflg not in (1, 2, 3) and d.ffirstrowflag <> 2 and $range group by d.fprodid"
    $prBad = @(foreach ($p in $prodGross.Rows) { $row = @($pr.Rows | Where-Object { $_[0] -eq "$($p.name)".Trim() }); if ($row.Count -ne 1 -or -not (Near (Num $row[0][(Col $pr 'Gross')]) $p.gross)) { "$($p.name): expected $($p.gross)" } })
    Check "by product: each item's gross = its lines' gross ($($prodGross.Rows.Count) items)" ($pr.Rows.Count -eq $prodGross.Rows.Count -and $prBad.Count -eq 0) $prBad

    # ---------------------------------------------------------------- summary graphs (value / quantity)
    function ChartData($html) { $m = [regex]::Match($html, '(?s)<script id="report-chart-data"[^>]*>(.*?)</script>'); if ($m.Success) { $m.Groups[1].Value | ConvertFrom-Json } }
    $qtyTotal = ($truth.Rows | Measure-Object qty -Sum).Sum
    $mPage = Report 'SalesInvoice' '?mode=Month'
    Check 'summary graph is hidden until the graph button is pressed' ($mPage -match 'id="toggle-chart"' -and $mPage -match 'id="report-chart-card" class="[^"]*\bcollapse"')
    $mc = ChartData $mPage
    Check 'month-wise graph: a point per month, value = net, quantity = lines summed' ($mc -and $mc.byPeriod -and @($mc.labels).Count -eq $months.Rows.Count -and (Near (($mc.value | Measure-Object -Sum).Sum) $netTotal) -and (Near (($mc.quantity | Measure-Object -Sum).Sum) $qtyTotal))
    $pc = ChartData (Report 'SalesInvoice' '?mode=Party')
    Check 'by-customer graph: bars by master, value adds up to the net total' ($pc -and -not $pc.byPeriod -and @($pc.labels).Count -eq $parties.Rows.Count -and (Near (($pc.value | Measure-Object -Sum).Sum) $netTotal))
    $gFile = Join-Path $JarDir 'graph.pdf'
    $gCode = & curl.exe -sk -b $script:jar -o $gFile -w '%{http_code}' "$base/Reports/SalesInvoice/ExportChart?mode=Product&measure=quantity"
    $gHead = if (Test-Path $gFile) { [Text.Encoding]::ASCII.GetString([IO.File]::ReadAllBytes($gFile), 0, 5) } else { '' }
    Check 'graph export: a PDF of the by-product graph by quantity' ($gCode -eq '200' -and $gHead -eq '%PDF-' -and $mPage -match 'id="chart-png"' -and $mPage -match 'ExportChart\?[^"]*measure=value') "$gCode $gHead"
    Remove-Item $gFile -ErrorAction SilentlyContinue
    $vCode = & curl.exe -sk -b $script:jar -o NUL -w '%{http_code}' "$base/Reports/SalesInvoice/ExportChart?mode=Voucher"
    Check 'graph export of a view without a graph -> 400' ($vCode -eq '400') $vCode
    Check 'voucher-wise and detail views have no graph' ($null -eq (ChartData $page) -and $null -eq (ChartData (Report 'SalesInvoice' '?mode=Detail')))

    # ---------------------------------------------------------------- filters (a group includes its members)
    $c1 = [int](Scalar "select top 1 d.fdebitacc from fl_data d where d.fvchindex = 3000 and d.fsuspendflg not in (1, 2, 3) and d.ffirstrowflag = 0 and $range group by d.fdebitacc order by count(*) desc")
    $c1Name = "$(Scalar "select fname from fl_customermaster where fmasterid = $c1")".Trim()
    $c1Vouchers = @($truth.Rows | Where-Object { $_.party -eq $c1 }).Count
    $f = Table (Report 'SalesInvoice' "?debit=$c1")
    Check "customer filter ($c1Name): only its $c1Vouchers voucher(s)" ($f.Rows.Count -eq $c1Vouchers -and @($f.Rows | Where-Object { $_[(Col $f 'Customer')] -ne $c1Name }).Count -eq 0)
    $grp = [int](Scalar "select fgrpid from fl_customermaster where fmasterid = $c1")
    $members = Db "with t as (select fmasterid from fl_customermaster where fmasterid = $grp union all select m.fmasterid from fl_customermaster m join t on m.fgrpid = t.fmasterid where m.fmasterid <> m.fgrpid and m.fmasterid <> 0) select fmasterid from t"
    $ids = @($members.Rows | ForEach-Object { [int]$_.fmasterid })
    $inGroup = @($truth.Rows | Where-Object { $ids -contains [int]$_.party }).Count
    $g = Table (Report 'SalesInvoice' "?debit=$grp")
    Check "group filter (group $grp): every voucher of its members ($inGroup)" ($g.Rows.Count -eq $inGroup)
    $narrow = Table (Report 'SalesInvoice' "?from=$from&to=$from")
    $first = @($truth.Rows | Where-Object { $_.dt.ToString('yyyy-MM-dd') -eq $from }).Count
    Check "date range: only vouchers dated $from ($first)" ($narrow.Rows.Count -eq $first -or ($first -eq 0 -and (Report 'SalesInvoice' "?from=$from&to=$from") -match 'No sales invoice for the selected period'))

    # ---------------------------------------------------------------- export
    $csvFile = Join-Path $JarDir 'report.csv'
    $code = & curl.exe -sk -b $script:jar -o $csvFile -w '%{http_code}' "$base/Reports/SalesInvoice/Export?format=csv"
    $csv = [IO.File]::ReadAllText($csvFile, [Text.Encoding]::UTF8) -split "`r?`n" | Where-Object { $_ }
    Check 'export: CSV with the captions, one line per voucher and the totals' ($code -eq '200' -and $csv[0] -eq ($t.Head -join ',') -and $csv.Count -eq $truth.Rows.Count + 2 -and $csv[-1] -like 'Total,*')
    $netCsv = [double](($csv[-1] -split ',')[$iNet])
    Check 'export: plain numbers (no thousands separators) that add up to the net total' (Near $netCsv $netTotal) "$netCsv"
    Remove-Item $csvFile -ErrorAction SilentlyContinue
    $xFile = Join-Path $JarDir 'report.xlsx'
    $code = & curl.exe -sk -b $script:jar -o $xFile -w '%{http_code}' "$base/Reports/SalesInvoice/Export?format=xlsx"
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $zip = [IO.Compression.ZipFile]::OpenRead($xFile)
    $xml = (New-Object IO.StreamReader($zip.GetEntry('xl/worksheets/sheet1.xml').Open())).ReadToEnd(); $zip.Dispose()
    Check 'export: Excel heading has the company (bold), who printed it and when; the table starts below it' ($code -eq '200' -and $xml -match '<row r="1"><c r="A1" t="inlineStr" s="1"><is><t xml:space="preserve">[^<]+<' -and $xml -match '>Printed by webtest_reports on \d\d-\d\d-\d{4} \d\d:\d\d [AP]M<' -and $xml -match '<pane ySplit="6" topLeftCell="A7"')
    Remove-Item $xFile -ErrorAction SilentlyContinue

    # ---------------------------------------------------------------- receipts, rights
    $rc = Report 'Receipt'
    Check 'receipt report: no product / warehouse filters or views' ($rc -match 'Receipt Report' -and $rc -notmatch 'id="filter-product"' -and $rc -notmatch 'id="filter-warehouse"' -and $rc -notmatch 'value="Product"' -and $rc -match 'Cash / Bank')
    $rcm = Report 'Receipt' '?mode=Month'
    Check 'receipt graph: value only (no quantity switch)' ($rcm -notmatch 'id="chart-quantity"' -and ($rcm -match 'id="report-chart"' -or $rcm -match 'No receipt for the selected period'))
    Check 'a report without the view right -> 403' ((Get '/Reports/PurchaseBill').StatusCode -eq 403)
    Check 'unknown report -> 404' ((Get '/Reports/Nothing').StatusCode -eq 404)

    # ---------------------------------------------------------------- every view of every report renders
    $types = @{ SalesInvoice = 'Sales Invoice'; PurchaseBill = 'Purchase Bill'; SalesReturn = 'Sales Return'; PurchaseReturn = 'Purchase Return'; Receipt = 'Receipt'; Payment = 'Payment' }
    $pw2 = NewUser 9202 'AllReports' (($types.Values | ForEach-Object { "$_,view;" }) -join '')
    UseJar 'allreports'; Login 'webtest_allreports' $pw2 | Out-Null
    $broken = @(foreach ($k in $types.Keys) {
        $modes = if ($k -in 'Receipt', 'Payment') { 'Voucher', 'Detail', 'Month', 'Week', 'Year', 'Party', 'Account', 'CostCenter' } else { 'Voucher', 'Detail', 'Month', 'Week', 'Year', 'Party', 'Account', 'Product', 'CostCenter', 'Warehouse' }
        foreach ($m in $modes) {
            $r = Get "/Reports/$k`?mode=$m"
            if ($r.StatusCode -ne 200 -or $r.Content -notmatch "$([regex]::Escape($types[$k])) Report" -or $r.Content -notmatch '(id="report"|No [a-z ]+ for the selected period|No report columns)') { "$k/$m -> $($r.StatusCode)" }
        } })
    Check 'all six reports render every view (table, or the no-data / no-settings note)' ($broken.Count -eq 0) $broken
}
finally {
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'voucher and user tables unchanged (reports only read)' $same
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
