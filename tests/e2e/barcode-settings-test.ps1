# Masters › Barcode Settings (frm_barcodesetting) and the vouchers' Barcode button (frm_BrQr): rights by role (the
# administrator has all of them, other users what their role grants), the layouts grid's checks and saves, label files,
# and a sales invoice's label sheet. fl_barcode / fl_barcodefile are restored exactly afterwards.
$V = @{ Vind = 3000; Route = '/SalesInvoice'; Users = 9131..9134 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')

$sale2 = [int](Scalar "select hid from fl_header where vind = 3000 and vno = '2'")
$before = Db $snapshotSql
Db $cleanup | Out-Null
Db "if object_id('fl_barcode_wtbak') is not null drop table fl_barcode_wtbak; select * into fl_barcode_wtbak from fl_barcode; if object_id('fl_barcodefile_wtbak') is not null drop table fl_barcodefile_wtbak; select * into fl_barcodefile_wtbak from fl_barcodefile" | Out-Null
$layoutsBefore = Db "select * from fl_barcode order by fid"
$pw = @{}
$pw[9131] = NewUser 9131 'BarcodeNone' 'Sales Invoice,view;'
$pw[9132] = NewUser 9132 'BarcodeViewer' 'Barcode Settings,view;Sales Invoice,view;Sales Invoice,edit;'
$pw[9133] = NewUser 9133 'BarcodeAdmin' 'Barcode Settings,view;Barcode Settings,add;Barcode Settings,edit;Barcode Settings,delete;Sales Invoice,view;Sales Invoice,edit;Sales Invoice,print;'
$pw[9134] = NewUser 9134 'BarcodeEditor' 'Barcode Settings,view;Barcode Settings,edit;'

function AllErrors($r) { @(Errors $r) + @([regex]::Matches($r.Content, '<span class="text-danger small">([^<]+)</span>') | ForEach-Object { $_.Groups[1].Value }) }
# The grid as posted: every stored row (with changes), then extra rows.
function GridPairs($changes = @{}, $extra = @()) {
    $pairs = New-Object System.Collections.Generic.List[object]
    $i = 0
    foreach ($r in (Db "select * from fl_barcode order by fid").Rows) {
        $p = "Layouts[$i]"
        $row = [ordered]@{ Id = $r.fid; VoucherType = $r.fvouchertype; Name = "$($r.fbarlname)".Trim(); Width = "$($r.fwidth)".Trim(); Height = "$($r.fheight)".Trim()
            LeftMargin = "$($r.fleftmargin)".Trim(); Gap = "$($r.fgap)".Trim(); Columns = "$($r.fhorizontal)".Trim(); MainColumn = "$($r.fvertical)".Trim()
            Customize1 = "$($r.fcol1)".Trim(); Customize2 = "$($r.fcol2)".Trim(); Remove = 'false' }
        if ($changes.ContainsKey([int]$r.fvouchertype)) { foreach ($k in $changes[[int]$r.fvouchertype].Keys) { $row[$k] = $changes[[int]$r.fvouchertype][$k] } }
        foreach ($k in $row.Keys) { $pairs.Add(@("$p.$k", "$($row[$k])")) }
        $i++
    }
    foreach ($x in $extra) { foreach ($k in $x.Keys) { $pairs.Add(@("Layouts[$i].$k", "$($x[$k])")) }; $i++ }
    $pairs
}
function PostGrid($pairs) { $t = Token (Get '/BarcodeSettings').Content; PostPairs '/BarcodeSettings/Layouts' (@($pairs) + ,@('__RequestVerificationToken', $t)) }
function PostFile($fields, $file) {
    $t = Token (Get '/BarcodeSettings?tab=files').Content
    $a = @("$base/BarcodeSettings/SaveFile", '-F', "__RequestVerificationToken=$t")
    foreach ($k in $fields.Keys) { $a += @('-F', "$k=$($fields[$k])") }
    if ($file) { $a += @('-F', "upload=@$file;type=text/xml") }
    Http $a
}
$tmp = Join-Path $env:TEMP "wt-barcode-$PID"; New-Item -ItemType Directory -Force $tmp | Out-Null
$xml = Join-Path $tmp 'labels.xml'; Set-Content $xml '<?xml version="1.0"?><Report><Name>WT</Name></Report>' -Encoding utf8
$txt = Join-Path $tmp 'labels.txt'; Set-Content $txt 'not xml' -Encoding utf8

try {
    Check 'sales invoice 2 present' ($sale2 -gt 0)
    # ---------------------------------------------------------------- rights
    UseJar 'none'; Login 'webtest_barcodenone' $pw[9131] | Out-Null
    $home_ = Get '/'
    Check 'no "Barcode Settings,view": not in the menu, the screen refused' ($home_.Content -notmatch 'BarcodeSettings' -and (Get '/BarcodeSettings').StatusCode -eq 403)
    UseJar 'viewer'; Login 'webtest_barcodeviewer' $pw[9132] | Out-Null
    $page = Get '/BarcodeSettings'
    Check 'view only: menu entry, the layouts shown read-only (no Update, no Add, no Save)' ((Get '/').Content -match 'href="/BarcodeSettings"' -and $page.StatusCode -eq 200 -and $page.Content -match 'value="Sal"' -and $page.Content -notmatch '>Update</button>' -and $page.Content -notmatch 'id="barcode-add"' -and $page.Content -notmatch 'btn-outline-danger barcode-delete')
    $r = PostGrid (GridPairs @{ 3000 = @{ Width = '5' } })
    Check 'view only: a changed layout is refused' ($r.Content -match 'rights to edit' -and "$(Scalar "select fwidth from fl_barcode where fvouchertype = 3000")".Trim() -eq "$(($layoutsBefore.Rows | Where-Object fvouchertype -eq 3000).fwidth)".Trim()) (AllErrors $r)
    Check 'view only: the voucher has no Barcode button without "print", and the sheet is refused' ((Get "/SalesInvoice/Edit/$sale2").Content -notmatch '>Barcode</a>' -and (Get "/SalesInvoice/Barcode/$sale2").StatusCode -eq 403)

    UseJar 'editor'; Login 'webtest_barcodeeditor' $pw[9134] | Out-Null
    $r = PostGrid (GridPairs @{} @(@{ Id = 0; VoucherType = 1; Name = 'WT-New'; Width = '3'; Height = '1'; LeftMargin = '0'; Gap = '0'; Columns = '2'; Remove = 'false' }))
    Check 'edit without add: a new layout is refused' ($r.Content -match 'rights to save' -and [int](Scalar "select count(*) from fl_barcode where fbarlname = 'WT-New'") -eq 0) (AllErrors $r)

    # ---------------------------------------------------------------- the layouts grid
    UseJar 'admin'; Login 'webtest_barcodeadmin' $pw[9133] | Out-Null
    $page = Get '/BarcodeSettings'
    Check 'full rights: Update, Add layout, Delete, the field lists (product fields and rates)' ($page.Content -match '>Update</button>' -and $page.Content -match 'id="barcode-add"' -and $page.Content -match 'barcode-delete' -and $page.Content -match '<option>fbarcode1</option>' -and $page.Content -match '<option>sovrr0</option>' -and $page.Content -match '<option>fHSNCode</option>' -and $page.Content -notmatch '<option>ftax</option>')
    $r = PostGrid (GridPairs @{ 3000 = @{ Width = 'abc' } })
    Check 'a size that is not a number: "Please enter a valid number."' ((AllErrors $r) -match 'Please enter a valid number' -and "$(Scalar "select fwidth from fl_barcode where fvouchertype = 3000")".Trim() -ne 'abc') (AllErrors $r)
    $r = PostGrid (GridPairs @{ 3000 = @{ Gap = '' } })
    Check 'an empty size: "Cell value cannot be empty."' ((AllErrors $r) -match 'Cell value cannot be empty') (AllErrors $r)
    $r = PostGrid (GridPairs @{ 3000 = @{ Name = 'Pub' } })
    Check 'two layouts with one name: "Duplicate data found in Barlname column"' ((AllErrors $r) -match 'Duplicate data found in Barlname column: Pub') (AllErrors $r)
    $r = PostGrid (GridPairs @{ 3000 = @{ Customize1 = 'ftax' } })
    Check 'a field outside the lists refused' ((AllErrors $r) -match 'Select one of the list') (AllErrors $r)

    $r = PostGrid (GridPairs @{ 3000 = @{ Width = '4'; Height = '1.2'; LeftMargin = '0.3'; Gap = '0.2'; Columns = '3'; MainColumn = 'fname'; Customize1 = 'fcode'; Customize2 = 'sovrr0' } })
    $row = (Db "select * from fl_barcode where fvouchertype = 3000").Rows[0]
    Check 'Update saves the sales layout (Updatefl_barcode)' ($r.Content -match 'Updated Sucessfully' -and "$($row.fwidth)".Trim() -eq '4' -and "$($row.fvertical)".Trim() -eq 'fname' -and "$($row.fcol1)".Trim() -eq 'fcode' -and "$($row.fcol2)".Trim() -eq 'sovrr0') (AllErrors $r)
    $r = PostGrid (GridPairs @{} @(@{ Id = 0; VoucherType = 1; Name = 'WT-New'; Width = '3'; Height = '1'; LeftMargin = '0'; Gap = '0'; Columns = '2'; MainColumn = 'fcode'; Remove = 'false' }))
    $newId = [int](Scalar "select isnull(max(fid), 0) from fl_barcode where fbarlname = 'WT-New'")
    Check 'a new row is added (Insertfl_barcode, next id)' ($newId -gt 0 -and $newId -eq [int](Scalar "select max(fid) from fl_barcode")) (AllErrors $r)
    $pairs = GridPairs; for ($j = 0; $j -lt $pairs.Count; $j++) { if ($pairs[$j][0] -match '^Layouts\[(\d+)\]\.Id$' -and $pairs[$j][1] -eq "$newId") { $n = $Matches[1] } }
    $pairs = @($pairs | ForEach-Object { if ($_[0] -eq "Layouts[$n].Remove") { ,@($_[0], 'true') } else { ,$_ } })
    $r = PostGrid $pairs
    Check 'Delete then Update removes the row' ($r.Content -match 'Updated Sucessfully' -and [int](Scalar "select count(*) from fl_barcode where fid = $newId") -eq 0) (AllErrors $r)

    # ---------------------------------------------------------------- label files
    $r = PostFile @{ id = 0; name = 'DEFAULT'; voucherType = 3000 } $xml
    Check 'file named DEFAULT refused ("This name is not allowed")' ((AllErrors $r) -match 'This name is not allowed') (AllErrors $r)
    $r = PostFile @{ id = 0; name = 'WT-Labels'; voucherType = 3000 } $txt
    Check 'a file that is not XML refused ("File must be XML file")' ((AllErrors $r) -match 'File must be XML file') (AllErrors $r)
    $r = PostFile @{ id = 0; name = 'WT-Labels'; voucherType = 3000 } $null
    Check 'no file chosen: "Choose File"' ((AllErrors $r) -match 'Choose File') (AllErrors $r)
    $r = PostFile @{ id = 0; name = 'WT-Labels'; voucherType = 0 } $xml
    Check 'no voucher type: "Select VoucherType"' ((AllErrors $r) -match 'Select VoucherType') (AllErrors $r)
    $r = PostFile @{ id = 0; name = 'WT-Labels'; voucherType = 3000 } $xml
    $fileId = [int](Scalar "select isnull(max(fmasterid), 0) from fl_barcodefile where ffilename = 'WT-Labels'")
    $stored = (Db "select * from fl_barcodefile where fmasterid = $fileId").Rows
    Check 'saved (Insertfl_barcodefile): the XML text, the chosen file''s name in fcol4' ($fileId -gt 0 -and $stored[0].foverall -match '<Name>WT</Name>' -and $stored[0].fcol4 -eq 'labels.xml' -and $stored[0].fvoucherindex -eq 3000) (AllErrors $r)
    $r = PostFile @{ id = 0; name = 'wt-labels'; voucherType = 1 } $xml
    Check 'a second file of the same name refused ("Duplicate Name Found")' ((AllErrors $r) -match 'Duplicate Name Found') (AllErrors $r)
    $list = (Get '/BarcodeSettings?tab=files&q=WT-').Content
    Check 'files list (search by name) and download' ($list -match '>WT-Labels</a>' -and (Get "/BarcodeSettings/Download/$fileId").Content -match '<Name>WT</Name>')
    $r = PostFile @{ id = $fileId; name = 'WT-Labels2'; voucherType = 1 } $null
    $stored = (Db "select * from fl_barcodefile where fmasterid = $fileId").Rows
    Check 'renamed without choosing again: the stored file kept (Updatefl_barcodefile)' ($stored[0].ffilename -eq 'WT-Labels2' -and $stored[0].fvoucherindex -eq 1 -and $stored[0].foverall -match '<Name>WT</Name>') (AllErrors $r)

    # ---------------------------------------------------------------- a voucher's labels (frm_BrQr)
    $edit = (Get "/SalesInvoice/Edit/$sale2").Content
    Check 'with "print": the voucher view shows its Barcode button (not the edit form)' ($edit -notmatch "href=""/SalesInvoice/Barcode/$sale2""" -and (Get "/SalesInvoice/Details/$sale2").Content -match "href=""/SalesInvoice/Barcode/$sale2""")
    $sheet = (Get "/SalesInvoice/Barcode/$sale2").Content
    $line = (Db "select d.fqty, p.fname, isnull(p.fcode, '') fcode from fl_data d join fl_productmaster p on p.fmasterid = d.fprodid where d.fhid = $sale2 and d.fprodid > 0 and d.ffirstrowflag <> 2").Rows[0]
    $labels = [regex]::Matches($sheet, 'class="barcode-label"').Count
    Check 'label sheet: one label per unit, the product''s name as the barcode, its code on the first line' ($labels -eq [int][math]::Round([double]$line.fqty) -and $sheet -match 'class="barcode-svg"' -and $sheet -match [regex]::Escape("aria-label=""Barcode $($line.fname)""") -and $sheet -match "<div class=""barcode-line"">$([regex]::Escape("$($line.fcode)".Trim()))</div>") "labels=$labels qty=$($line.fqty)"
    Check 'label sheet uses the layout: 3 per row of 4 cm, 0.2 cm gap, 0.3 cm left margin' ($sheet -match 'grid-template-columns: repeat\(3, 4cm\); column-gap: 0.2cm; padding-left: 0.3cm;')
    Db "update fl_barcode set fvertical = '' where fvouchertype = 3000" | Out-Null
    Check 'no MainColumn: the sheet says what to set' ((Get "/SalesInvoice/Barcode/$sale2").Content -match 'Choose the MainColumn')
    Db "delete from fl_barcode where fvouchertype = 3000" | Out-Null
    Check 'a voucher type without a layout: "No barcode layout is set"' ((Get "/SalesInvoice/Barcode/$sale2").Content -match 'No barcode layout is set for Sales Invoice')
}
finally {
    Db "delete from fl_barcode; insert into fl_barcode select * from fl_barcode_wtbak; drop table fl_barcode_wtbak; delete from fl_barcodefile; insert into fl_barcodefile select * from fl_barcodefile_wtbak; drop table fl_barcodefile_wtbak" | Out-Null
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'voucher and user tables identical after cleanup' $same
    $layoutsAfter = Db "select * from fl_barcode order by fid"
    Check 'fl_barcode restored exactly' (($layoutsBefore.Rows | ForEach-Object { $_.ItemArray -join '|' }) -join "`n" -eq ($layoutsAfter.Rows | ForEach-Object { $_.ItemArray -join '|' }) -join "`n")
    Remove-Item $tmp -Recurse -Force
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
