# Header custom fields on vouchers (frm_salinv Custom / Custom1 tabs, ICommonFunctions.GetTransactionCustomization) and
# mandatory Unit on lines, and Rate when the grid's Rate column is Mandatory. Uses the Sales Invoice custom fields set up in Manishee00002 (30 fields: Text, Combobox,
# Date, Masked Date, Decimal, Number, Multiline Text) and their combobox values (fl_customcomboboxvoucher).
$V = @{ Vind = 3000; Route = '/SalesInvoice'; Users = 9171..9171 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')

$before = Db $snapshotSql
$settingsRow = Db "select fcustom1View from fl_salesinvoicetransactionsettings where fvoucherindex = 3000"
$view1 = "$($settingsRow.Rows[0].fcustom1View)"
$dgvSettings = "$(Scalar "select fdgvsettings from fl_salesinvoicetransactionsettings where fvoucherindex = 3000")"
Db $cleanup | Out-Null
function Field($slot) { "Input.Custom[$slot]" }
function Pane($html, $id) { [regex]::Match($html, "(?s)<div class=`"tab-pane[^`"]*`" id=`"pane-$id`".*?(?=<div class=`"tab-pane|<datalist id=`"products-list`")").Value }
function Fields($s) { @($s.Rows | ForEach-Object { $_ }) }

try {
    $cfg = Db "select * from fl_salesinvoicetransactionsettings where fvoucherindex = 3000"
    $visible = @(1..30 | Where-Object { "$($cfg.Rows[0]["fcustom${_}Text"])".Trim() -ne '' -and "$($cfg.Rows[0]["fcustom${_}View"])".Trim() -ne 'Hidden' })
    $kind = @{}; foreach ($i in 1..30) { $kind[$i] = "$($cfg.Rows[0]["fcustom${i}dtype"])".Trim() }
    # Fields the company made mandatory (B, D, Q) are never posted empty; Save fills those the test leaves out.
    $required = @(1..30 | Where-Object { "$($cfg.Rows[0]["fcustom${_}View"])" -match 'Mandatory' })
    Check "Sales Invoice has custom fields set up ($($visible.Count) visible)" ($visible.Count -gt 0)
    $pw = NewUser 9171 'Customs' 'Sales Invoice,view;Sales Invoice,add;Sales Invoice,edit;'
    UseJar 'customs'; Login 'webtest_customs' $pw | Out-Null

    # ---------------------------------------------------------------- tabs: Header | Custom (first 15) | Custom1 (rest)
    $page = (Get '/SalesInvoice/Create').Content
    $first = @($visible | Select-Object -First 15); $rest = @($visible | Select-Object -Skip 15)
    Check 'tabs: Header, Custom (+ Custom1 beyond 15 fields)' ($page -match 'id="tab-header"' -and $page -match 'id="tab-custom0"[^>]*>\s*Custom\s' -and (($rest.Count -eq 0) -or $page -match 'id="tab-custom1"[^>]*>\s*Custom1\s'))
    $p0 = Pane $page 'custom0'; $p1 = Pane $page 'custom1'
    Check "Custom tab holds the first 15 visible fields ($($first[0])..$($first[-1]))" (@($first | Where-Object { $p0 -notmatch "id=`"custom-$_`"" }).Count -eq 0 -and @($rest | Where-Object { $p0 -match "id=`"custom-$_`"" }).Count -eq 0)
    if ($rest.Count) { Check "Custom1 tab holds the rest ($($rest[0])..$($rest[-1]))" (@($rest | Where-Object { $p1 -notmatch "id=`"custom-$_`"" }).Count -eq 0) }
    Check 'header fields stay on the Header tab' ((Pane $page 'header') -match 'id="Input_Number"' -and $p0 -notmatch 'id="Input_Number"')

    $combo = @($visible | Where-Object { $kind[$_] -eq 'Combobox' }); $date = @($visible | Where-Object { $kind[$_] -eq 'Date' }); $masked = @($visible | Where-Object { $kind[$_] -eq 'Masked Date' })
    $dec = @($visible | Where-Object { $kind[$_] -eq 'Decimal' }); $num = @($visible | Where-Object { $kind[$_] -eq 'Number' }); $multi = @($visible | Where-Object { $kind[$_] -eq 'Multiline Text' })
    $today = (Get-Date).ToString('yyyy-MM-dd')
    foreach ($s in $combo) {
        $opts = Db "select fmasterid, fname from fl_customcomboboxvoucher where fvoucherindex = '3000' and fcolumnindex = '$s' and fmasterid <> 0 and isnull(fview, '') <> 'Hidden'"
        $sel = [regex]::Match($page, "(?s)<select id=`"custom-$s`".*?</select>").Value
        Check "combobox field $s lists its $($opts.Rows.Count) values" ($sel -ne '' -and @($opts.Rows | Where-Object { $sel -notmatch ">$([regex]::Escape($_.fname))</option>" }).Count -eq 0)
    }
    foreach ($s in $date) { Check "date field $s is a date picker showing today" ($page -match "id=`"custom-$s`"[^>]*value=`"$today`"[^>]*type=`"date`"") }
    foreach ($s in $masked) { Check "masked date field $s is an empty date box" ($page -match "id=`"custom-$s`"[^>]*value=`"`"[^>]*type=`"date`"") }
    foreach ($s in $dec) { Check "decimal field $s takes decimals" ($page -match "id=`"custom-$s`"[^>]*inputmode=`"decimal`"") }
    foreach ($s in $num) { Check "number field $s takes whole numbers" ($page -match "id=`"custom-$s`"[^>]*inputmode=`"numeric`"") }
    foreach ($s in $multi) { Check "multiline field $s is a text area" ($page -match "<textarea id=`"custom-$s`"") }

    # ---------------------------------------------------------------- saving typed values
    $values = @{}
    $text = @($visible | Where-Object { $kind[$_] -eq 'Text' })
    if ($text.Count) { $values[$text[0]] = 'DN-77' }
    if ($combo.Count) { $values[$combo[0]] = "$(Scalar "select min(fmasterid) + 1 from fl_customcomboboxvoucher where fvoucherindex = '3000' and fcolumnindex = '$($combo[0])' and fmasterid <> 0")" }
    if ($date.Count) { $values[$date[0]] = '2026-10-02' }
    if ($masked.Count) { $values[$masked[0]] = '2026-10-03' }
    if ($dec.Count) { $values[$dec[0]] = '12.5' }
    if ($num.Count) { $values[$num[0]] = '7' }
    if ($multi.Count) { $values[$multi[0]] = "line one`nline two" }
    $form = @{}; foreach ($k in $values.Keys) { $form[(Field $k)] = $values[$k] }
    $emptyMasked = @($masked | Select-Object -Skip 1 | Where-Object { $required -notcontains $_ })
    foreach ($s in $emptyMasked) { $form[(Field $s)] = '' }
    $r = Save '/SalesInvoice/Create' (ReferenceForm 61 'WT-CF1' $form)
    $hid = WebHid 'WT-CF1'
    Check 'invoice with custom values saved' ($hid -gt 0) (Errors $r)
    if ($hid -gt 0) {
        $row = (Db "select * from fl_customheader3000 where fcustomid = $hid").Rows[0]
        foreach ($k in $values.Keys) {
            $stored = $row["fcustom$k"]
            $ok = switch ($kind[$k]) {
                { $_ -in 'Date', 'Masked Date' } { ([datetime]$stored).ToString('yyyy-MM-dd') -eq $values[$k] }
                'Decimal' { [double]$stored -eq [double]$values[$k] }
                { $_ -in 'Number', 'Combobox' } { [long]$stored -eq [long]$values[$k] }
                default { "$stored" -eq $values[$k] }
            }
            Check "slot $k ($($kind[$k])) stored as typed: $($values[$k] -replace "`n", ' / ')" $ok "stored '$stored'"
        }
        foreach ($s in $emptyMasked) { Check "empty masked date $s stored as 1950-01-01 (the desktop's marker)" (([datetime]$row["fcustom$s"]).Year -eq 1950) }
        foreach ($s in $num + $dec | Where-Object { -not $values.ContainsKey($_) }) { Check "empty number/decimal $s stored as 0" ([double]$row["fcustom$s"] -eq 0) }

        $e = (Get "/SalesInvoice/Edit/$hid").Content
        $reload = @($values.Keys | Where-Object {
            $k = $_; $want = $values[$k]
            switch ($kind[$k]) {
                'Combobox' { $e -notmatch "(?s)<select id=`"custom-$k`".*?<option value=`"$want`" selected=`"selected`"" }
                'Multiline Text' { [System.Net.WebUtility]::HtmlDecode([regex]::Match($e, "<textarea id=`"custom-$k`"[^>]*>([^<]*)</textarea>").Groups[1].Value) -ne $want }
                default { $e -notmatch "id=`"custom-$k`"[^>]*value=`"$([regex]::Escape($want))`"" }
            } })
        Check 'edit form reloads every typed value' ($reload.Count -eq 0) "not reloaded: $($reload -join ', ')"

        $d = (Get "/SalesInvoice/Details/$hid").Content
        if ($combo.Count) {
            $name = [System.Net.WebUtility]::HtmlEncode([string](Scalar "select fname from fl_customcomboboxvoucher where fmasterid = $($values[$combo[0]])"))
            Check "details show the combobox value's name ($name), not its id" ($d.Contains(">$name<"))
        }
        if ($date.Count) { Check 'details show dates as dd-MM-yyyy' ($d -match '02-10-2026') }
    }

    # ---------------------------------------------------------------- an empty date picker is today (it always holds a date)
    if ($date.Count) {
        $r = Save '/SalesInvoice/Create' (ReferenceForm 61 'WT-CF2' @{ (Field $date[0]) = '' })
        $h2 = WebHid 'WT-CF2'
        Check "empty date picker $($date[0]) saved as today" ($h2 -gt 0 -and ([datetime](Scalar "select fcustom$($date[0]) from fl_customheader3000 where fcustomid = $h2")).ToString('yyyy-MM-dd') -eq $today) (Errors $r)
    }

    # ---------------------------------------------------------------- validation, and the tab with the error opens
    if ($num.Count) {
        $r = Save '/SalesInvoice/Create' (ReferenceForm 61 'WT-CFBAD' @{ (Field $num[0]) = 'abc' })
        $tab = if ($first -contains $num[0]) { 'custom0' } else { 'custom1' }
        Check "number field refuses text, and its tab ($tab) opens marked" ((Errors $r) -match 'enter a whole number' -and $r.Content -match "class=`"tab-pane fade show active`" id=`"pane-$tab`"" -and $r.Content -match "id=`"tab-$tab`"[^>]*>[^<]*<span[^>]*>[^<]*</span>\s*<span class=`"visually-hidden`">\(has errors\)" -and (WebHid 'WT-CFBAD') -eq 0) (Errors $r)
    }
    if ($dec.Count) {
        $r = Save '/SalesInvoice/Create' (ReferenceForm 61 'WT-CFBAD' @{ (Field $dec[0]) = '1,2,3' })
        Check 'decimal field refuses non-numbers' ((Errors $r) -match 'enter a number' -and (WebHid 'WT-CFBAD') -eq 0) (Errors $r)
    }
    if ($combo.Count) {
        $r = Save '/SalesInvoice/Create' (ReferenceForm 61 'WT-CFBAD' @{ (Field $combo[0]) = '999999' })
        Check "combobox refuses a value that is not one of its own" ((Errors $r) -match 'select one of its values' -and (WebHid 'WT-CFBAD') -eq 0) (Errors $r)
    }

    # ---------------------------------------------------------------- Mandatory view: label *, red border, "Enter <field>"
    Db "update fl_salesinvoicetransactionsettings set fcustom1View = 'Mandatory' where fvoucherindex = 3000" | Out-Null
    $label = "$($cfg.Rows[0].fcustom1Text)".Trim()
    $m = (Get '/SalesInvoice/Create').Content
    Check "mandatory custom field: label * and red border ($label)" ($m -match "for=`"custom-1`"[^>]*>$([regex]::Escape([System.Net.WebUtility]::HtmlEncode($label))) \*<" -and $m -match 'id="custom-1"[^>]*class="[^"]*mandatory')
    $r = Save '/SalesInvoice/Create' (ReferenceForm 61 'WT-CFBAD')
    Check "empty mandatory custom field refused: Enter $label" ((Errors $r) -match ([regex]::Escape("Enter $label")) -and (WebHid 'WT-CFBAD') -eq 0) (Errors $r)
    Db "update fl_salesinvoicetransactionsettings set fcustom1View = @v where fvoucherindex = 3000" @{ '@v' = $view1 } | Out-Null

    # ---------------------------------------------------------------- lines: Unit is mandatory; Rate as the Rate column's view
    Check 'grid: Unit * with a red border' ($page -match '>Unit \*<' -and $page -match 'unit mandatory')
    $r = Save '/SalesInvoice/Create' (ReferenceForm 61 'WT-CFBAD' @{ 'Input.Lines[0].UnitId' = '0' })
    Check 'line without a unit refused' ((Errors $r) -match 'select the unit' -and (WebHid 'WT-CFBAD') -eq 0) (Errors $r)
    # The Rate column (frate in fdgvsettings) Normal: no *, no red border; Mandatory: Rate *, and a rate of 0 is refused.
    # Its preload is cleared for the run so the posted 0 is not replaced from Rate Master. ($V is the library's: PowerShell
    # names are case-insensitive, so the loop variable is $rv.)
    function RateView($rv) { ($dgvSettings -replace "(?s)(DBname(\d+)=frate,.*?view\2=)[^,]*", "`${1}$rv") -replace "(?s)(DBname(\d+)=frate,.*?preload\2=)[^,]*", '$1' }
    foreach ($rv in 'Normal', 'Mandatory') {
        Db "update fl_salesinvoicetransactionsettings set fdgvsettings = @s where fvoucherindex = 3000" @{ '@s' = (RateView $rv) } | Out-Null
        $m = (Get '/SalesInvoice/Create').Content
        if ($rv -eq 'Normal') { Check 'Rate column Normal: Rate without * or red border' ($m -match '>\s*Rate\s*<' -and $m -notmatch 'rate mandatory') }
        else {
            Check 'Rate column Mandatory: Rate * with a red border' ($m -match '>\s*Rate \*\s*<' -and $m -match 'rate mandatory')
            $r = Save '/SalesInvoice/Create' (ReferenceForm 61 'WT-CFBAD' @{ 'Input.Lines[0].Rate' = '0' })
            Check 'Rate column Mandatory: line with rate 0 refused' ((Errors $r) -match 'enter the rate' -and (WebHid 'WT-CFBAD') -eq 0) (Errors $r)
        }
    }
}
finally {
    Db "update fl_salesinvoicetransactionsettings set fcustom1View = @v where fvoucherindex = 3000" @{ '@v' = $view1 } | Out-Null
    Db "update fl_salesinvoicetransactionsettings set fdgvsettings = @s where fvoucherindex = 3000" @{ '@s' = $dgvSettings } | Out-Null
    Check 'grid setting restored' ("$(Scalar "select fdgvsettings from fl_salesinvoicetransactionsettings where fvoucherindex = 3000")" -ceq $dgvSettings)
    Check 'custom field setting restored' ("$(Scalar "select fcustom1View from fl_salesinvoicetransactionsettings where fvoucherindex = 3000")" -ceq $view1)
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'all voucher, bill, archive and user tables identical after cleanup' $same
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
