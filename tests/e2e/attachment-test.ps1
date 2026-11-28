# Voucher Attachment tab (frm_salinv tab_attachments, ICommonFunctions.GetTransactionAttachmentCustomization): a picture
# per slot stored in fl_attachheader.fimage1..5, the desktop's placeholder in empty slots. Uses the Sales Invoice slots
# set up in Manishee00002 (Att1..Att5, Att2 Mandatory). Pictures are generated here (System.Drawing) and posted multipart.
$V = @{ Vind = 3000; Route = '/SalesInvoice'; Users = 9181..9182 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')
Add-Type -AssemblyName System.Drawing

$before = Db $snapshotSql
$viewCols = (1..5 | ForEach-Object { "fimage${_}View" }) -join ', '
$views = (Db "select $viewCols from fl_salesinvoicetransactionsettings where fvoucherindex = 3000").Rows[0]
$labels = (Db "select $((1..5 | ForEach-Object { "fimage${_}Text" }) -join ', ') from fl_salesinvoicetransactionsettings where fvoucherindex = 3000").Rows[0]
function Label($slot) { "$($labels["fimage${slot}Text"])".Trim() }
function SetView($slot, $view) { Db "update fl_salesinvoicetransactionsettings set fimage${slot}View = @v where fvoucherindex = 3000" @{ '@v' = $view } | Out-Null }
function RestoreViews { $p = @{}; foreach ($i in 1..5) { $p["@v$i"] = "$($views["fimage${i}View"])" }; Db "update fl_salesinvoicetransactionsettings set $((1..5 | ForEach-Object { "fimage${_}View = @v$_" }) -join ', ') where fvoucherindex = 3000" $p | Out-Null }
# Mandatory custom fields (custom-fields-test covers them) are relaxed while this suite runs: its posts fill none.
$customCols = (1..30 | ForEach-Object { "fcustom${_}View" }) -join ', '
$customViews = (Db "select $customCols from fl_salesinvoicetransactionsettings where fvoucherindex = 3000").Rows[0]
function RestoreCustomViews { $p = @{}; foreach ($i in 1..30) { $p["@c$i"] = "$($customViews["fcustom${i}View"])" }; Db "update fl_salesinvoicetransactionsettings set $((1..30 | ForEach-Object { "fcustom${_}View = @c$_" }) -join ', ') where fvoucherindex = 3000" $p | Out-Null }
Db $cleanup | Out-Null

# ---------------------------------------------------------------- test pictures
$tmp = Join-Path ([IO.Path]::GetTempPath()) "manishee-attach-$PID"; New-Item -ItemType Directory -Force $tmp | Out-Null
function Picture($name, $format, $w = 40, $h = 30, $color = 'SteelBlue') {
    $bmp = New-Object System.Drawing.Bitmap $w, $h
    $g = [System.Drawing.Graphics]::FromImage($bmp); $g.Clear([System.Drawing.Color]::FromName($color)); $g.Dispose()
    $path = Join-Path $tmp $name; $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::$format); $bmp.Dispose(); $path
}
$png = Picture 'a.png' Png; $jpg = Picture 'b.jpg' Jpeg 50 50 'Orange'; $gif = Picture 'c.gif' Gif 20 20 'Green'
$bmpFile = Picture 'd.bmp' Bmp 10 10 'Purple'
$big = Picture 'big.bmp' Bmp 1500 1200 'Gray'   # ~5.4 MB, over the 5 MB limit
$txt = Join-Path $tmp 'notes.txt'; [IO.File]::WriteAllText($txt, 'not a picture')
function Hash($bytes) { [BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash([byte[]]$bytes)).Replace('-', '') }
function FileHash($path) { Hash ([IO.File]::ReadAllBytes($path)) }
function SlotHashes($hid) {
    $r = (Db "select $((1..5 | ForEach-Object { "convert(varchar(64), hashbytes('SHA2_256', cast(fimage$_ as varbinary(max))), 2) s$_" }) -join ', ') from fl_attachheader where fattid = $hid").Rows
    $h = @{}; if ($r.Count) { foreach ($i in 1..5) { $h[$i] = "$($r[0]["s$i"])" } }; $h
}

# Multipart post of the form pairs plus files (@{ slot = path }); mandatory slots are NOT relaxed here.
function SaveFiles($path, $pairs, $files = @{}, [string]$submit = 'save') {
    function Send($extra) {
        $a = @("$base$path")
        foreach ($p in @($pairs) + $extra) { $a += @('--form-string', "$($p[0])=$($p[1])") }
        foreach ($slot in $files.Keys) { $a += @('-F', "Attachment$slot=@$($files[$slot])") }
        Http $a
    }
    $t = Token (Get ($path -replace '/(Create|Edit/\d+)$', '/Create')).Content
    $r = Send (,@('submit', $submit) + ,@('__RequestVerificationToken', $t))
    if ($r.Content -match 'name="Input.ConfirmNegativeStock"') { $r = Send (,@('Input.ConfirmNegativeStock', 'true') + ,@('submit', $submit) + ,@('__RequestVerificationToken', (Token $r.Content))) }
    $r
}
# The stored picture as served (status, content type, disposition, bytes).
function Fetch($query) {
    $out = Join-Path $tmp 'fetched.bin'; $hdr = Join-Path $tmp 'headers.txt'; Remove-Item $out, $hdr -ErrorAction SilentlyContinue
    $code = & curl.exe -sk -L -c $script:jar -b $script:jar -o $out -D $hdr -w '%{http_code}' "$base/SalesInvoice/Attachment?$query"
    $headers = if (Test-Path $hdr) { Get-Content $hdr -Raw } else { '' }
    [pscustomobject]@{
        Status = [int]$code
        Type = [regex]::Match($headers, '(?im)^content-type:\s*([^;\r\n]+)').Groups[1].Value
        Disposition = [regex]::Match($headers, '(?im)^content-disposition:\s*([^\r\n]+)').Groups[1].Value
        Hash = if ((Test-Path $out) -and (Get-Item $out).Length -gt 0) { FileHash $out } else { '' }
    }
}
function Pane($html) { [regex]::Match($html, '(?s)<div class="tab-pane[^"]*" id="pane-attach".*?(?=<datalist id="products-list")').Value }
function Gallery($html) { [regex]::Match($html, '(?s)<div class="row g-2 mb-3" id="voucher-attachments">.*?(?=<p class="small text-muted mb-0">)').Value }
function Enc($s) { [regex]::Escape([System.Net.WebUtility]::HtmlEncode($s)) }

try {
    $visible = @(1..5 | Where-Object { (Label $_) -ne '' -and "$($views["fimage${_}View"])" -ne 'Hidden' })
    Check "Sales Invoice has attachment slots set up ($($visible.Count) visible)" ($visible.Count -eq 5) "visible: $($visible -join ', ')"
    # The suite expects the demo setup: slot 2 mandatory, the others plain.
    RestoreViews; foreach ($i in 1, 3, 4, 5) { SetView $i 'Normal' }; SetView 2 'Mandatory'
    Db "update fl_salesinvoicetransactionsettings set $((1..30 | ForEach-Object { "fcustom${_}View = case when fcustom${_}View like '%Mandatory%' then 'Normal' else fcustom${_}View end" }) -join ', ') where fvoucherindex = 3000" | Out-Null
    $pw = NewUser 9181 'Attach' 'Sales Invoice,view;Sales Invoice,add;Sales Invoice,edit;Sales Invoice,delete;'
    UseJar 'attach'; Login 'webtest_attach' $pw | Out-Null

    # ---------------------------------------------------------------- the tab
    $page = (Get '/SalesInvoice/Create').Content; $pane = Pane $page
    Check 'Attachment tab with a count of its slots' ($page -match 'id="tab-attach"[^>]*>\s*Attachment <span class="tab-count">\(5\)</span>')
    Check 'one picture box and file input per slot, labelled from the settings' (@(1..5 | Where-Object { $pane -notmatch "for=`"attachment-$_`"[^>]*>$(Enc (Label $_))" -or $pane -notmatch "name=`"Attachment$_`" type=`"file`"" }).Count -eq 0)
    Check "mandatory slot: label * and red border ($(Label 2))" ($pane -match "for=`"attachment-2`"[^>]*>$(Enc (Label 2)) \*<" -and $pane -match 'id="attachment-2"[^>]*class="[^"]*attachment-input mandatory')
    Check 'new voucher: every box says No picture, no Download / Remove' (([regex]::Matches($pane, 'No picture')).Count -eq 5 -and $pane -notmatch 'Download' -and $pane -notmatch 'RemoveAttachments')

    # ---------------------------------------------------------------- mandatory slot empty -> refused, tab opens marked
    $r = SaveFiles '/SalesInvoice/Create' (ReferenceForm 61 'WT-AT0') @{ 1 = $png }
    Check "empty mandatory slot refused: $(Label 2) Attachment Mandatory" ((Errors $r) -match ([regex]::Escape("$(Label 2) Attachment Mandatory")) -and (WebHid 'WT-AT0') -eq 0) (Errors $r)
    Check 'the Attachment tab opens, marked as having errors' ($r.Content -match 'class="tab-pane fade show active" id="pane-attach"' -and $r.Content -match 'id="tab-attach"[^>]*>[\s\S]*?<span class="visually-hidden">\(has errors\)')
    Check 'after an error the user is told to choose the pictures again' ((Pane $r.Content) -match 'choose new pictures again')
    $suggested = [regex]::Match($page, 'name="Input.SuggestedNumber" value="([^"]*)"').Groups[1].Value
    $p = @(ReferenceForm 61 'x' @{ 'Input.Number' = $suggested; 'Input.SuggestedNumber' = $suggested })
    $r = SaveFiles '/SalesInvoice/Create' $p
    Check "the suggested number left as shown is kept in the box after the error ($suggested)" ($suggested -ne '' -and $r.Content -match "id=`"Input_Number`" name=`"Input.Number`" value=`"$([regex]::Escape($suggested))`"") (Errors $r)
    $r = SaveFiles '/SalesInvoice/Create' (ReferenceForm 61 'WT-AT0')
    Check 'a typed number is kept in the box after the error' ($r.Content -match 'id="Input_Number" name="Input.Number" value="WT-AT0"')

    # ---------------------------------------------------------------- bad files
    $r = SaveFiles '/SalesInvoice/Create' (ReferenceForm 61 'WT-AT0') @{ 2 = $txt }
    Check 'a file that is not a picture is refused' ((Errors $r) -match 'choose a picture \(JPEG, PNG, GIF or BMP\)' -and (WebHid 'WT-AT0') -eq 0) (Errors $r)
    $r = SaveFiles '/SalesInvoice/Create' (ReferenceForm 61 'WT-AT0') @{ 2 = $big }
    Check 'a picture over 5 MB is refused' ((Errors $r) -match 'larger than 5 MB' -and (WebHid 'WT-AT0') -eq 0) (Errors $r)

    # ---------------------------------------------------------------- saved pictures: bytes as uploaded, placeholder elsewhere
    $r = SaveFiles '/SalesInvoice/Create' (ReferenceForm 61 'WT-AT1') @{ 2 = $png; 4 = $jpg }
    $hid = WebHid 'WT-AT1'
    Check 'invoice with pictures in slots 2 and 4 saved' ($hid -gt 0) (Errors $r)
    $ref = SlotHashes 61; $s = SlotHashes $hid
    Check 'slot 2 holds the PNG byte for byte' ($s[2] -eq (FileHash $png))
    Check 'slot 4 holds the JPEG byte for byte' ($s[4] -eq (FileHash $jpg))
    Check "slots 1, 3, 5 hold the desktop's placeholder (as on reference invoice 61)" ($ref.Count -eq 5 -and $s[1] -eq $ref[1] -and $s[3] -eq $ref[1] -and $s[5] -eq $ref[1])

    # ---------------------------------------------------------------- served back
    $f = Fetch "id=$hid&slot=2"
    Check 'Attachment action serves the picture inline with its type' ($f.Status -eq 200 -and $f.Type -eq 'image/png' -and $f.Hash -eq (FileHash $png) -and $f.Disposition -eq '') "status $($f.Status) type $($f.Type) disposition $($f.Disposition)"
    $f = Fetch "id=$hid&slot=4&download=true"
    Check 'Download: attachment named after type, voucher and label' ($f.Status -eq 200 -and $f.Type -eq 'image/jpeg' -and $f.Hash -eq (FileHash $jpg) -and $f.Disposition -match "^attachment; filename=Sales-Invoice-$hid-$([regex]::Escape(((Label 4) -replace ' ', '-')))\.jpg") "status $($f.Status) disposition $($f.Disposition)"
    Check 'an empty (placeholder) slot -> 404' ((Fetch "id=$hid&slot=1").Status -eq 404)
    Check 'slot outside 1-5 -> 404' ((Fetch "id=$hid&slot=6").Status -eq 404)
    Check 'unknown voucher -> 404' ((Fetch 'id=999999&slot=2').Status -eq 404)

    # ---------------------------------------------------------------- details: thumbnails
    $d = (Get "/SalesInvoice/Details/$hid").Content; $g = Gallery $d
    Check 'details: Attachments section with a thumbnail per stored picture' ($d -match '<h2 class="h6">Attachments</h2>' -and ([regex]::Matches($g, '<img ')).Count -eq 2)
    Check 'details: thumbnails of slots 2 and 4 open the full picture' ($g -match "href=`"/SalesInvoice/Attachment/$hid\?slot=2`"[^>]*><img src=`"/SalesInvoice/Attachment/$hid\?slot=2`" alt=`"$(Enc (Label 2))`"" -and $g -match "slot=4`"[^>]*><img [^>]*alt=`"$(Enc (Label 4))`"")
    Check 'details: each thumbnail has a Download link, empty slots are not shown' ($g -match "slot=2&amp;download=true`">Download" -and $g -match "slot=4&amp;download=true`">Download" -and $g -notmatch 'slot=[135]')
    Check 'details of a voucher without pictures: no Attachments section' ((Get '/SalesInvoice/Details/61').Content -notmatch 'id="voucher-attachments"')

    # ---------------------------------------------------------------- edit form shows the stored pictures
    $e = Pane (Get "/SalesInvoice/Edit/$hid").Content
    Check 'edit: stored slots show their picture, Download and Remove' ($e -match "id=`"attachment-preview-2`">\s*<a href=`"/SalesInvoice/Attachment/$hid\?slot=2`"" -and $e -match 'id="remove-attachment-2"' -and $e -match 'id="remove-attachment-4"' -and $e -notmatch 'id="remove-attachment-[135]"')
    Check 'edit: the mandatory slot already holding a picture has no red border' ($e -notmatch 'id="attachment-2"[^>]*class="[^"]*mandatory')

    # ---------------------------------------------------------------- edit without files keeps them; replace, add, remove
    $r = SaveFiles "/SalesInvoice/Edit/$hid" (ReferenceForm 61 'WT-AT1')
    $s2 = SlotHashes $hid
    Check 'edit without files keeps every picture' ($r.Path -eq "/SalesInvoice/Details/$hid" -and $s2[2] -eq (FileHash $png) -and $s2[4] -eq (FileHash $jpg)) (Errors $r)
    $r = SaveFiles "/SalesInvoice/Edit/$hid" (@(ReferenceForm 61 'WT-AT1') + ,@('Input.RemoveAttachments', '4')) @{ 1 = $gif; 2 = $bmpFile }
    $s2 = SlotHashes $hid
    Check 'edit: new picture in slot 1, slot 2 replaced, slot 4 removed back to the placeholder' ($s2[1] -eq (FileHash $gif) -and $s2[2] -eq (FileHash $bmpFile) -and $s2[4] -eq $ref[1] -and $s2[3] -eq $ref[1]) (Errors $r)
    Check 'GIF and BMP served with their types' ((Fetch "id=$hid&slot=1").Type -eq 'image/gif' -and (Fetch "id=$hid&slot=2").Type -eq 'image/bmp')
    $r = SaveFiles "/SalesInvoice/Edit/$hid" (@(ReferenceForm 61 'WT-AT1') + ,@('Input.RemoveAttachments', '2'))
    Check "removing the mandatory picture is refused: $(Label 2) Attachment Mandatory" ((Errors $r) -match ([regex]::Escape("$(Label 2) Attachment Mandatory")) -and (SlotHashes $hid)[2] -eq (FileHash $bmpFile)) (Errors $r)
    $r = SaveFiles "/SalesInvoice/Edit/$hid" (@(ReferenceForm 61 'WT-AT1') + ,@('Input.RemoveAttachments', '2')) @{ 2 = $png }
    Check 'Remove ticked with a new picture chosen: the new picture wins' ((SlotHashes $hid)[2] -eq (FileHash $png)) (Errors $r)

    # ---------------------------------------------------------------- ReadOnly / Hidden slots
    SetView 3 'ReadOnly'; SetView 5 'Hidden'
    $p = Pane (Get "/SalesInvoice/Edit/$hid").Content
    Check 'ReadOnly slot: file input disabled' ($p -match 'id="attachment-3"[^>]*disabled="disabled"')
    Check 'Hidden slot: not on the tab, count drops to 4' ($p -notmatch 'id="attachment-5"' -and (Get "/SalesInvoice/Edit/$hid").Content -match 'Attachment <span class="tab-count">\(4\)</span>')
    $r = SaveFiles "/SalesInvoice/Edit/$hid" (ReferenceForm 61 'WT-AT1') @{ 3 = $jpg; 5 = $jpg }
    $s3 = SlotHashes $hid
    Check 'pictures posted to ReadOnly / Hidden slots are ignored' ($r.Path -eq "/SalesInvoice/Details/$hid" -and $s3[3] -eq $ref[1] -and $s3[5] -eq $ref[1]) (Errors $r)
    Db "update fl_attachheader set fimage5 = @img where fattid = $hid" @{ '@img' = [IO.File]::ReadAllBytes($jpg) } | Out-Null
    Check 'details: a picture in a Hidden slot is not shown' ((Gallery (Get "/SalesInvoice/Details/$hid").Content) -notmatch 'slot=5')
    SetView 2 'ReadOnly and Mandatory'
    $r = SaveFiles '/SalesInvoice/Create' (ReferenceForm 61 'WT-AT0')
    Check "'ReadOnly and Mandatory' slot without a picture still refuses the save" ((Errors $r) -match ([regex]::Escape("$(Label 2) Attachment Mandatory")) -and (WebHid 'WT-AT0') -eq 0) (Errors $r)
    RestoreViews; foreach ($i in 1, 3, 4, 5) { SetView $i 'Normal' }; SetView 2 'Mandatory'

    # ---------------------------------------------------------------- rights
    $pw2 = NewUser 9182 'NoView' 'Purchase Bill,view;'
    UseJar 'attach-noview'; Login 'webtest_noview' $pw2 | Out-Null
    Check 'user without the Sales Invoice view right: picture refused (403)' ((Fetch "id=$hid&slot=2").Status -eq 403)
    SetJar 'attach'

    # ---------------------------------------------------------------- delete takes the attachment row with it
    $t = Token (Get "/SalesInvoice/Delete/$hid").Content
    Post "/SalesInvoice/Delete/$hid" @{ __RequestVerificationToken = $t } | Out-Null
    Check 'deleting the voucher deletes its fl_attachheader row' ([int](Scalar "select count(*) from fl_attachheader where fattid = $hid") -eq 0 -and (WebHid 'WT-AT1') -eq 0)
}
finally {
    RestoreViews
    $now = (Db "select $viewCols from fl_salesinvoicetransactionsettings where fvoucherindex = 3000").Rows[0]
    Check 'attachment settings restored' (@(1..5 | Where-Object { "$($now["fimage${_}View"])" -cne "$($views["fimage${_}View"])" }).Count -eq 0)
    RestoreCustomViews
    $nowC = (Db "select $customCols from fl_salesinvoicetransactionsettings where fvoucherindex = 3000").Rows[0]
    Check 'custom field settings restored' (@(1..30 | Where-Object { "$($nowC["fcustom${_}View"])" -cne "$($customViews["fcustom${_}View"])" }).Count -eq 0)
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'all voucher, bill, archive and user tables identical after cleanup' $same
    Remove-Item $tmp -Recurse -Force -ErrorAction SilentlyContinue
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
