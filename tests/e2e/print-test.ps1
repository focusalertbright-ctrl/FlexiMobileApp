# Voucher printing with the company's own RDLC layouts (fl_printsettings): every active layout renders, the content
# carries the voucher's data, copy labels, bill-wise rows on receipts, rights, and isprint (restored afterwards).
$V = @{ Vind = 3000; Route = '/SalesInvoice'; Users = 9122..9123 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')
Add-Type -AssemblyName System.IO.Compression.FileSystem

$types = @(
    @{ Route = '/SalesInvoice'; Item = 'Sales Invoice'; Vind = 3000 }, @{ Route = '/SalesReturn'; Item = 'Sales Return'; Vind = 101 },
    @{ Route = '/PurchaseReturn'; Item = 'Purchase Return'; Vind = 3101 }, @{ Route = '/Receipt'; Item = 'Receipt'; Vind = 701 },
    @{ Route = '/Payment'; Item = 'Payment'; Vind = 3701 }, @{ Route = '/PurchaseBill'; Item = 'Purchase Bill'; Vind = 1 })
$userCleanup = "delete from fl_logindetails where fuserid between 9122 and 9123; delete from fl_user where fmasterid between 9122 and 9123; delete from fl_role where froleid between 9122 and 9123;"
$printedBefore = @{}; foreach ($r in (Db "select hid, isprint from fl_header").Rows) { $printedBefore[[int]$r.hid] = [int]$r.isprint }
Db $userCleanup | Out-Null
$pwPrint = NewUser 9122 'Printer' (($types | ForEach-Object { "$($_.Item),view;$($_.Item),print;" }) -join '')
$pwView = NewUser 9123 'NoPrint' 'Sales Invoice,view;'
$tmp = Join-Path $JarDir 'print-tmp'
New-Item -ItemType Directory -Force $tmp | Out-Null

function Download($path, $file) { & curl.exe -sk -b $script:jar -o $file -w "%{http_code}" "$base$path" }
function WordText($file) {
    $zip = [IO.Compression.ZipFile]::OpenRead($file)
    # Body, page headers and footers (an RDLC page header becomes word/header*.xml).
    $xml = ''
    try { foreach ($e in $zip.Entries | Where-Object { $_.FullName -match '^word/(document|header\d*|footer\d*)\.xml$' }) { $sr = New-Object IO.StreamReader($e.Open()); $xml += $sr.ReadToEnd(); $sr.Close() } } finally { $zip.Dispose() }
    ($xml -replace '<w:tab/>', ' ' -replace '</w:p>', "`n" -replace '<[^>]+>', '')
}

try {
    UseJar 'noprint'; Login 'webtest_noprint' $pwView | Out-Null
    $inv = [int](Scalar "select top 1 hid from fl_header h where vind = 3000 and exists (select 1 from fl_data d where d.fhid = h.hid and d.fsuspendflg = 0) order by hid desc")
    Check 'without the print right: no Print button, print refused' ((Get "/SalesInvoice/Details/$inv").Content -notmatch '/SalesInvoice/Print/' -and (Get "/SalesInvoice/Print/$inv").StatusCode -eq 403)

    UseJar 'printer'; Login 'webtest_printer' $pwPrint | Out-Null
    $company = [string](Scalar "select fname from fl_companydetails where fmasterid = 1")
    foreach ($t in $types) {
        $hid = [int](Scalar "select top 1 hid from fl_header h where vind = $($t.Vind) and exists (select 1 from fl_data d where d.fhid = h.hid and d.fsuspendflg = 0) order by hid desc")
        $layouts = Db "select fmasterid, ffilename from fl_printsettings where factive = 1 and fvoucherindex = $($t.Vind)"
        if ($layouts.Rows.Count -eq 0) {
            $r = Get "$($t.Route)/Print/$hid"
            Check "$($t.Item): no layout set up -> 404 with a hint (as the desktop cannot print it either)" ($r.StatusCode -eq 404 -and $r.Content -match 'No print layout')
            continue
        }
        $v = Db "select h.vno, (select fname from fl_customermaster where fmasterid = case when h.vind in (701, 3701) then d.fcreditacc else d.fdebitacc end) party from fl_header h join fl_data d on d.fhid = h.hid and d.ffirstrowflag = 0 where h.hid = $hid"
        $details = (Get "$($t.Route)/Details/$hid").Content
        Check "$($t.Item): Print offered on the voucher page" ($details -match "$([regex]::Escape($t.Route))/Print/$hid")
        foreach ($l in $layouts.Rows) {
            $pdf = Join-Path $tmp "$($t.Vind)-$($l.fmasterid).pdf"
            $code = Download "$($t.Route)/Print/$hid`?layout=$($l.fmasterid)" $pdf
            $ok = $code -eq '200' -and [Text.Encoding]::ASCII.GetString([IO.File]::ReadAllBytes($pdf), 0, 5) -eq '%PDF-'
            $docx = Join-Path $tmp "$($t.Vind)-$($l.fmasterid).docx"
            $code2 = Download "$($t.Route)/Print/$hid`?layout=$($l.fmasterid)&format=word" $docx
            $text = if ($code2 -eq '200') { WordText $docx } else { '' }
            $missing = @(@($v.Rows[0].vno, $v.Rows[0].party, $company) | Where-Object { $_ -and $text -notmatch [regex]::Escape(([string]$_).Trim()) })
            Check "$($t.Item) / $($l.ffilename): PDF renders; content has number, party and company" ($ok -and $missing.Count -eq 0) "pdf $code, word $code2, missing: $($missing -join ' | ')"
        }
    }

    # ---------------------------------------------------------------- copy labels (Default1 asks for CopyType)
    $d1 = Scalar "select fmasterid from fl_printsettings where fvoucherindex = 3000 and ffilename = 'Default1' and factive = 1"
    if ($d1) {
        $f1 = Join-Path $tmp 'copy1.docx'; Download "/SalesInvoice/Print/$inv`?layout=$d1&copy=1&format=word" $f1 | Out-Null
        $f2 = Join-Path $tmp 'copy2.docx'; Download "/SalesInvoice/Print/$inv`?layout=$d1&copy=2&format=word" $f2 | Out-Null
        $f3 = Join-Path $tmp 'copy3.docx'; Download "/SalesInvoice/Print/$inv`?layout=$d1&copy=3&format=word" $f3 | Out-Null
        Check 'Default1: copy 1 prints ORIGINAL, copy 2 DUPLICATE, copy 3 TRIPLICATE' ((WordText $f1) -match 'ORIGINAL' -and (WordText $f2) -match 'DUPLICATE' -and (WordText $f3) -match 'TRIPLICATE')
        $menu = (Get "/SalesInvoice/Details/$inv").Content
        Check 'print menu lists Default1 once (no per-copy entries)' (([regex]::Matches($menu, ">Default1(?: \(default\))?</a>")).Count -eq 1 -and $menu -notmatch 'Default1 - (Original|Duplicate|Triplicate)' -and $menu -notmatch "layout=$d1&amp;copy=")
        # Page objects of a PDF ("/Type /Page", not "/Pages").
        function Pages($file) { ([regex]::Matches([Text.Encoding]::ASCII.GetString([IO.File]::ReadAllBytes($file)), '/Type\s*/Page(?![s\w])')).Count }
        $one = Join-Path $tmp 'one.pdf'; Download "/SalesInvoice/Print/$inv`?layout=$d1&copy=1" $one | Out-Null
        $all = Join-Path $tmp 'all.pdf'; $code = Download "/SalesInvoice/Print/$inv`?layout=$d1" $all
        # A one-item invoice fits one page per copy (the desktop's page settings: sizes in hundredths of an inch).
        $single = [int](Scalar "select top 1 h.hid from fl_header h join fl_data d on d.fhid = h.hid and d.ffirstrowflag <> 2 where h.vind = 3000 and d.fsuspendflg = 0 group by h.hid having count(*) = 1 order by h.hid desc")
        if ($single) {
            $over = @(foreach ($l in (Db "select fmasterid, ffilename from fl_printsettings where factive = 1 and fvoucherindex = 3000").Rows) {
                $p = Join-Path $tmp "single-$($l.fmasterid).pdf"; Download "/SalesInvoice/Print/$single`?layout=$($l.fmasterid)&copy=1" $p | Out-Null
                if ((Pages $p) -ne 1) { "$($l.ffilename): $(Pages $p) pages" } })
            Check 'one-item invoice: every layout prints one page per copy (as the desktop)' ($over.Count -eq 0) $over
            $p = Join-Path $tmp 'single-all.pdf'; Download "/SalesInvoice/Print/$single`?layout=$d1" $p | Out-Null
            Check 'one-item invoice with Default1: 3 pages (Original, Duplicate, Triplicate)' ((Pages $p) -eq 3) "$(Pages $p) pages"
        }
        Check 'Default1 printed: one PDF with Original, Duplicate and Triplicate (3x the pages of one copy)' ($code -eq '200' -and [Text.Encoding]::ASCII.GetString([IO.File]::ReadAllBytes($all), 0, 5) -eq '%PDF-' -and (Pages $one) -gt 0 -and (Pages $all) -eq 3 * (Pages $one)) "one copy $(Pages $one) pages, printed $(Pages $all) pages"
    }

    # ---------------------------------------------------------------- receipt: the adjusted bills are listed
    $rc = [int](Scalar "select top 1 h.hid from fl_header h join fl_data d on d.fhid = h.hid join fl_billadjust b on b.fRefId = d.fbid and b.freftype = 3 where h.vind = 701 and d.fsuspendflg = 0 order by h.hid desc")
    $layout = Scalar "select top 1 fmasterid from fl_printsettings where factive = 1 and fvoucherindex = 701"
    if ($rc -and $layout) {
        $billVoucher = Scalar "select top 1 od.fvoucherno from fl_billadjust b join fl_data d on d.fbid = b.fRefId join fl_billadjust o on o.fRef = b.fRef - 432147483648 join fl_data od on od.fbid = o.fRefId where d.fhid = $rc and b.freftype = 3"
        $f = Join-Path $tmp 'receipt.docx'; Download "/Receipt/Print/$rc`?layout=$layout&format=word" $f | Out-Null
        Check "receipt print lists the adjusted bill ($billVoucher)" ((WordText $f) -match [regex]::Escape([string]$billVoucher))
    }
    Check 'printing marks the voucher as printed (isprint = 1)' ([int](Scalar "select isprint from fl_header where hid = $inv") -eq 1)
}
finally {
    foreach ($r in (Db "select hid, isprint from fl_header").Rows) {
        if ($printedBefore.ContainsKey([int]$r.hid) -and $printedBefore[[int]$r.hid] -ne [int]$r.isprint) { Db "update fl_header set isprint = $($printedBefore[[int]$r.hid]) where hid = $($r.hid)" | Out-Null }
    }
    Db $userCleanup | Out-Null
    Remove-Item $tmp -Recurse -Force -ErrorAction SilentlyContinue
    Get-ChildItem $JarDir -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
