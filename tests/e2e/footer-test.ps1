# Voucher footer inputs (ICommonFunctions.GetCustomizationForFooter / FooterCalculation, frm_salinv footer validation and
# save): a Decimal box per named slot, its amount from the formula type / formula, add-to-net amounts in the net with a
# posting row each, fl_screenfooter fscreenperN / fscreenvalueN / fscreenAccpostN. Uses the Sales Invoice footer set up
# in Manishee00002 (F1-F3, Percentage, not added to net); other footer settings are changed for a test and restored.
$V = @{ Vind = 3000; Route = '/SalesInvoice'; Users = 9191..9191 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')

$before = Db $snapshotSql
$footCols = @(foreach ($i in 1..3) { "finput${i}Text", "finput${i}dbname", "finput${i}dtype", "finput${i}View", "fformula$i", "fformulatype$i", "faddtonet$i", "faccountposting$i" }) +
    @(foreach ($i in 13..15) { "finput${i}Text", "finput${i}View", "finput${i}dbname", "finput${i}dtype", "fformula$i", "fformulatype$i", "faddtonet$i", "faccountposting$i" })
$footSaved = (Db "select $($footCols -join ', ') from fl_salesinvoicefootersettings where fvoucherindex = 3000").Rows[0]
function SetFooter($values) {
    $p = @{}; $sets = foreach ($k in $values.Keys) { $p["@$k"] = $values[$k]; "$k = @$k" }
    Db "update fl_salesinvoicefootersettings set $($sets -join ', ') where fvoucherindex = 3000" $p | Out-Null
}
function RestoreFooter { $v = @{}; foreach ($c in $footCols) { $v[$c] = if ($footSaved[$c] -is [DBNull]) { '' } else { "$($footSaved[$c])" } }; SetFooter $v }
# Mandatory custom fields (custom-fields-test covers them) are relaxed while this suite runs: its posts fill none.
$customCols = (1..30 | ForEach-Object { "fcustom${_}View" }) -join ', '
$customViews = (Db "select $customCols from fl_salesinvoicetransactionsettings where fvoucherindex = 3000").Rows[0]
function RestoreCustomViews { $p = @{}; foreach ($i in 1..30) { $p["@c$i"] = "$($customViews["fcustom${i}View"])" }; Db "update fl_salesinvoicetransactionsettings set $((1..30 | ForEach-Object { "fcustom${_}View = @c$_" }) -join ', ') where fvoucherindex = 3000" $p | Out-Null }
# The customer box (fdebitAccview): the posts fill the header customer, so it is on the header while the suite runs
# (Manishee00002 has it per line - "Body" - at times).
$partyView = Scalar "select fdebitAccview from fl_salesinvoicetransactionsettings where fvoucherindex = 3000"
# The net checks expect the automatic round-off (froundoffauto 1); the setting is switched on for the run and put back.
$roundAuto = Scalar "select froundoffauto from fl_salesinvoicetransactionsettings where fvoucherindex = 3000"
# The invoice numbering series ignores a posted 'WT-…' number: a test voucher is the suite user's newest invoice not seen
# before (0 when the last save wrote nothing), remembered under the name the suite gives it.
$script:named = @{}
function WebHid([string]$name) {
    if ($script:named.ContainsKey($name)) { return $script:named[$name] }
    $seen = @($script:named.Values) + 0
    $hid = [int](Scalar "select isnull(max(hid), 0) from fl_header where vind = 3000 and fuserid = 9191 and hid not in ($($seen -join ','))")
    if ($hid -gt 0) { $script:named[$name] = $hid }
    $hid
}
Db $cleanup | Out-Null

function Foot($hid) { (Db "select * from fl_screenfooter where fscreenid = $hid").Rows[0] }
function Gross($hid) { [double](Scalar "select isnull(sum(d.fgross), 0) from fl_data d where d.fhid = $hid and d.ffirstrowflag <> 2") }
function Posting($hid) { @((Db "select fdebitacc, fcreditacc, fdebitamount, fcreditamount, frate, fpricebookid, fseqid from fl_data where fhid = $hid and ffirstrowflag = 2 order by fbid").Rows) }
function R2($v) { [Math]::Round([double]$v, 2, [MidpointRounding]::AwayFromZero) }
function Near($a, $b) { [Math]::Abs([double]$a - [double]$b) -lt 0.006 }
function FooterBox($html, $slot) { [regex]::Match($html, "<input id=`"footer-$slot`"[^>]*>").Value }
# The invoice the posts copy (the company's vouchers change over time): the latest approved one with a customer and a net
# of 100 or more (room for the -12.35 charge). Saved without Update Stock, so serial-number tracking, when switched on,
# does not come into it (serial-number-test covers it), and with a Sales A/c the form offers now ($script:salesAcc, read
# from the form once signed in).
$refInv = [int](Scalar "select top 1 h.hid from fl_header h where h.vind = 3000 and exists (select 1 from fl_data d where d.fhid = h.hid and d.fsuspendflg = 0 and d.ffirstrowflag = 0 and d.fdebitacc > 0) and abs(h.finvoicetot) >= 100 order by h.hid desc")
$script:salesAcc = ''
function RefForm([string]$number, $overrides = @{}) {
    $o = @{ 'Input.UpdateStock' = 'false' }; if ($script:salesAcc) { $o['Input.AccountId'] = $script:salesAcc }
    foreach ($k in $overrides.Keys) { $o[$k] = $overrides[$k] }; ReferenceForm $refInv $number $o
}

try {
    Db "update fl_salesinvoicetransactionsettings set $((1..30 | ForEach-Object { "fcustom${_}View = case when fcustom${_}View like '%Mandatory%' then 'Normal' else fcustom${_}View end" }) -join ', ') where fvoucherindex = 3000" | Out-Null
    Db "update fl_salesinvoicetransactionsettings set fdebitAccview = 0, froundoffauto = 1 where fvoucherindex = 3000" | Out-Null
    # F1-F3 in slots 0-2 (the company's own footer setup changes over time), and slots 13-15 unnamed until the special boxes' part.
    RestoreFooter; SetFooter @{ finput1Text = 'F1'; finput2Text = 'F2'; finput3Text = 'F3'; finput1dbname = 'input0'; finput2dbname = 'input1'; finput3dbname = 'input2'
        finput1dtype = 'Decimal'; finput2dtype = 'Decimal'; finput3dtype = 'Decimal'; finput13Text = ''; finput14Text = ''; finput15Text = ''
        finput1View = 'Normal'; finput2View = 'Normal'; finput3View = 'Normal'; fformula1 = ''; fformula2 = ''; fformula3 = ''; fformulatype1 = 'Percentage'; fformulatype2 = 'Percentage'; fformulatype3 = 'Percentage'; faddtonet1 = 'No'; faddtonet2 = 'No'; faddtonet3 = 'No'; faccountposting1 = '0'; faccountposting2 = '0'; faccountposting3 = '0' }
    $pw = NewUser 9191 'Footer' 'Sales Invoice,view;Sales Invoice,add;Sales Invoice,edit;Sales Invoice,delete;'
    UseJar 'footer'; Login 'webtest_footer' $pw | Out-Null

    # ---------------------------------------------------------------- the boxes
    $page = (Get '/SalesInvoice/Create').Content
    $script:salesAcc = [regex]::Match([regex]::Match($page, '(?s)<select id="Input_AccountId".*?</select>').Value, '<option value="([1-9]\d*)"').Groups[1].Value
    Check 'form: Footer section with a box per named, visible slot (F1-F3)' ($page -match 'id="footer-inputs"' -and @(0..2 | Where-Object { (FooterBox $page $_) -notmatch "name=`"Input.Footer\[$_\]`"" }).Count -eq 0 -and $page -notmatch 'id="footer-3"')
    Check 'form: each box shows its type (%) and an amount beside it' ($page -match 'id="footer-0"[\s\S]*?<span class="input-group-text">%</span>\s*<span class="input-group-text[^"]*footer-amount" id="footer-amount-0"')
    Check 'form: footer settings reach the live preview' ($page -match '"footers":\[\{"slot":0,"label":"F1"')

    # ---------------------------------------------------------------- the demo setup: Percentage, no formula, not added to net
    $ref = RefForm 'WT-FT1' @{ 'Input.Footer[0]' = '10'; 'Input.Footer[1]' = '2.555'; 'Input.Footer[2]' = '' }
    $r = Save '/SalesInvoice/Create' $ref
    $h1 = WebHid 'WT-FT1'
    Check 'invoice with footer inputs saved' ($h1 -gt 0) (Errors $r)
    # Body = the add-to-net line columns (gross, discount, taxes, ...); without add-to-net footers it is fl_header.fgross.
    $f = Foot $h1; $body = [double](Scalar "select fgross from fl_header where hid = $h1")
    Check 'fscreenper = the inputs as typed, rounded (10, 2.56, 0)' ($f.fscreenper0 -eq 10 -and $f.fscreenper1 -eq 2.56 -and $f.fscreenper2 -eq 0) "$($f.fscreenper0) $($f.fscreenper1) $($f.fscreenper2)"
    Check 'Percentage without a formula: amount 0, as the desktop (its line sum is 0)' ($f.fscreenvalue0 -eq 0 -and $f.fscreenvalue1 -eq 0)
    Check 'not added to net: no posting row, net = body + round-off, account 0' ((Posting $h1 | Where-Object { $_.fcreditacc -ne $null -and [double]$_.frate -ne [double]$f.fscreenvalue15 }).Count -eq 0 -and (Near $f.fscreenvalue16 ($body + $f.fscreenvalue15)) -and $f.fscreenAccpost0 -eq 0)
    Check 'unnamed slots 3-14 stay 0' (@(3..14 | Where-Object { [double]$f["fscreenper$_"] -ne 0 -or [double]$f["fscreenvalue$_"] -ne 0 }).Count -eq 0)
    $e = (Get "/SalesInvoice/Edit/$h1").Content
    Check 'edit form reloads the inputs' ((FooterBox $e 0) -match 'value="10"' -and (FooterBox $e 1) -match 'value="2.56"' -and (FooterBox $e 2) -match 'value=""')
    $d = (Get "/SalesInvoice/Details/$h1").Content
    Check 'details: inputs not added to net listed under Footer (F1 10%)' ($d -match '(?s)id="voucher-footer".*?F1</dt>\s*<dd[^>]*>10%</dd>')

    # ---------------------------------------------------------------- formulas, add to net, posting accounts
    $postAcc = [int](Scalar "select top 1 fcreditacc from fl_data where fvchindex = 3000 and ffirstrowflag = 0 and fcreditacc > 0 order by fbid")
    $other = [int](Scalar "select top 1 fdebitacc from fl_data where fdebitacc > 0 and fdebitacc <> $postAcc order by fbid")
    SetFooter @{ fformula1 = 'fgross'; faddtonet1 = 'Yes'; fformulatype2 = 'Value'; fformula2 = '-'; faddtonet2 = 'Yes'; faccountposting2 = "$other"; fformulatype3 = 'Value'; faddtonet3 = 'No'; faccountposting3 = "$other" }
    $r = Save '/SalesInvoice/Create' (RefForm 'WT-FT2' @{ 'Input.Footer[0]' = '5'; 'Input.Footer[1]' = '12.345'; 'Input.Footer[2]' = '7' })
    $h2 = WebHid 'WT-FT2'
    Check 'invoice with add-to-net footers saved' ($h2 -gt 0) (Errors $r)
    $f = Foot $h2; $gross = Gross $h2   # same lines as WT-FT1: same body
    $f1 = R2 ($gross * 5 / 100); $f2 = -12.35
    Check "F1 Percentage of fgross: $gross x 5% = $f1" (Near $f.fscreenvalue0 $f1) "stored $($f.fscreenvalue0)"
    Check 'F2 Value with formula "-": -12.35' (Near $f.fscreenvalue1 $f2) "stored $($f.fscreenvalue1)"
    Check 'F3 Value not added to net: amount 7, its posting account kept' ((Near $f.fscreenvalue2 7) -and $f.fscreenAccpost2 -eq $other)
    $total = $body + $f1 + $f2; $net = [Math]::Round($total, [MidpointRounding]::ToEven)
    Check "net = body + add-to-net footers, then rounded ($net)" ((Near $f.fscreenvalue16 $net) -and (Near $f.fscreenvalue15 ($net - $total))) "net $($f.fscreenvalue16) roff $($f.fscreenvalue15)"
    $acc = [int](Scalar "select fcreditacc from fl_data where fhid = $h2 and ffirstrowflag = 0")
    Check 'F1 without a posting account posts to the sales account; F2 to its own' ($f.fscreenAccpost0 -eq $acc -and $f.fscreenAccpost1 -eq $other)
    $posts = Posting $h2
    $p1 = @($posts | Where-Object { $_.fcreditacc -eq $acc -and (Near $_.fcreditamount $f1) }); $p2 = @($posts | Where-Object { $_.fcreditacc -eq $other -and (Near $_.fcreditamount $f2) })
    Check 'a posting row per add-to-net footer: party debit side, footer account credit side, sales sign (+)' ($p1.Count -eq 1 -and $p2.Count -eq 1 -and $p1[0].fdebitacc -eq [int](Scalar "select fdebitacc from fl_data where fhid = $h2 and ffirstrowflag = 0") -and (Near $p1[0].frate $f1) -and $p1[0].fpricebookid -eq 0 -and $p1[0].fdebitamount -eq 0) ($posts | ForEach-Object { "$($_.fdebitacc) $($_.fcreditacc) $($_.fcreditamount)" })
    Check 'no posting row for the footer not added to net' (@($posts | Where-Object { Near $_.fcreditamount 7 }).Count -eq 0)
    $first = (Db "select fdebitamount, fcreditamount from fl_data where fhid = $h2 and ffirstrowflag = 0").Rows[0]
    Check 'first row: party debited the net, sales account credited the body only' ((Near $first.fdebitamount (-$net)) -and (Near $first.fcreditamount $body)) "$($first.fdebitamount) / $($first.fcreditamount)"
    Check 'double entry balances (all rows sum to 0)' (Near (Scalar "select sum(fdebitamount + fcreditamount) from fl_data where fhid = $h2") 0)
    Check 'header: fgross = body, finvoicetot = -net' ((Near (Scalar "select fgross from fl_header where hid = $h2") $body) -and (Near (Scalar "select finvoicetot from fl_header where hid = $h2") (-$net)))
    Check 'the bill (new reference) carries the full net' (Near (Scalar "select sum(abs(b.fAmount)) from fl_billadjust b join fl_data d on d.fbid = b.fRefId where d.fhid = $h2") $net)
    $d = (Get "/SalesInvoice/Details/$h2").Content
    Check 'details: add-to-net footers in the totals (F1 with its %)' ($d -match "(?s)aria-label=`"Totals`".*?F1 \(5%\)</th><td class=`"text-end`">$([regex]::Escape((R2 $f1).ToString('#,0.00', [Globalization.CultureInfo]'en-IN')))<" -and $d -match '(?s)aria-label="Totals".*?F2</th>')
    Check 'details: stored totals consistent (no warning)' ($d -notmatch 'does not equal the line totals')

    # ---------------------------------------------------------------- edit: change and remove; posting rows replaced
    $r = Save "/SalesInvoice/Edit/$h2" (RefForm 'WT-FT2' @{ 'Input.Footer[0]' = '10'; 'Input.Footer[1]' = ''; 'Input.Footer[2]' = '7' })
    $f = Foot $h2
    Check 'edit: F1 recalculated, F2 cleared, one posting row left' ((Near $f.fscreenvalue0 (R2 ($gross * 10 / 100))) -and $f.fscreenvalue1 -eq 0 -and $f.fscreenper1 -eq 0 -and @(Posting $h2 | Where-Object { $_.fcreditacc -eq $acc -or $_.fcreditacc -eq $other } | Where-Object { -not (Near $_.frate $f.fscreenvalue15) }).Count -eq 1) (Errors $r)
    Check 'edit: double entry still balances' (Near (Scalar "select sum(fdebitamount + fcreditamount) from fl_data where fhid = $h2") 0)

    # ---------------------------------------------------------------- validation
    $r = Save '/SalesInvoice/Create' (RefForm 'WT-FTBAD' @{ 'Input.Footer[0]' = 'abc' })
    Check 'a footer box refuses text: F1: enter a number' ((Errors $r) -match 'F1: enter a number' -and (WebHid 'WT-FTBAD') -eq 0) (Errors $r)
    Check 'after an error the typed footer values come back' ((FooterBox $r.Content 0) -match 'value="abc"')
    SetFooter @{ finput1View = 'Mandatory' }
    $m = (Get '/SalesInvoice/Create').Content
    Check 'mandatory footer: label * and red border' ($m -match 'for="footer-0"[^>]*>F1 \*<' -and (FooterBox $m 0) -match 'class="[^"]*mandatory')
    $r = Save '/SalesInvoice/Create' (RefForm 'WT-FTBAD' @{ 'Input.Footer[0]' = '' })
    Check 'empty mandatory footer refused: Enter F1' ((Errors $r) -match 'Enter F1' -and (WebHid 'WT-FTBAD') -eq 0) (Errors $r)
    $r = Save '/SalesInvoice/Create' (RefForm 'WT-FTBAD' @{ 'Input.Footer[0]' = '0' })
    Check 'mandatory footer with 0 refused too (the desktop checks the value)' ((Errors $r) -match 'Enter F1' -and (WebHid 'WT-FTBAD') -eq 0) (Errors $r)

    # ---------------------------------------------------------------- read-only and hidden boxes keep the stored value
    SetFooter @{ finput1View = 'ReadOnly'; finput3View = 'Hidden' }
    $e = (Get "/SalesInvoice/Edit/$h2").Content
    Check 'ReadOnly footer: box disabled, showing the stored input' ((FooterBox $e 0) -match 'disabled="disabled"' -and (FooterBox $e 0) -match 'value="10"' -and $e -notmatch 'id="footer-2"')
    $r = Save "/SalesInvoice/Edit/$h2" (RefForm 'WT-FT2' @{ 'Input.Footer[0]' = '99'; 'Input.Footer[2]' = '99' })
    $f = Foot $h2
    Check 'posted values for ReadOnly / Hidden boxes are ignored; their stored inputs are kept' ($f.fscreenper0 -eq 10 -and $f.fscreenper2 -eq 7) "$($f.fscreenper0) $($f.fscreenper2) $(Errors $r)"
    $r = Save '/SalesInvoice/Create' (RefForm 'WT-FT3' @{ 'Input.Footer[0]' = '99' })
    $f = Foot (WebHid 'WT-FT3')
    Check 'new invoice: ReadOnly box saved as 0' ($f -ne $null -and $f.fscreenper0 -eq 0) (Errors $r)

    # ---------------------------------------------------------------- TCS / overall discount / overall freight (input12-14)
    # FooterCalculationForTCSDisFreight: Percentage of the formula's line sum; a Value type gets no amount. Saved in slots
    # 12-14 and posted like the other footers. The boxes stay editable when ReadOnly (only Hidden hides them).
    SetFooter @{ finput1View = 'Hidden'; finput2View = 'Hidden'; finput3View = 'Hidden'
        finput13Text = 'TCS%'; finput13View = 'ReadOnly'; finput13dbname = 'input12'; finput13dtype = 'Decimal'; fformula13 = 'fgross'; fformulatype13 = 'Percentage'; faddtonet13 = 'Yes'; faccountposting13 = "$other"
        finput14Text = 'Overall Dis'; finput14View = 'Normal'; finput14dbname = 'input13'; finput14dtype = 'Decimal'; fformula14 = '-fgross'; fformulatype14 = 'Percentage'; faddtonet14 = 'Yes'; faccountposting14 = '0'
        finput15Text = 'Overall Freight'; finput15View = 'Mandatory'; finput15dbname = 'input14'; finput15dtype = 'Decimal'; fformula15 = ''; fformulatype15 = 'Value'; faddtonet15 = 'Yes'; faccountposting15 = '0' }
    $page = (Get '/SalesInvoice/Create').Content
    Check 'form: TCS% (editable although ReadOnly), Overall Dis, Overall Freight * boxes' ((FooterBox $page 12) -match 'name="Input.Footer\[12\]"' -and (FooterBox $page 12) -notmatch 'disabled' -and (FooterBox $page 13) -match 'name="Input.Footer\[13\]"' -and $page -match 'for="footer-14"[^>]*>Overall Freight \*<')
    Check 'form: the preview knows the special boxes' ($page -match '"slot":12,"label":"TCS%"[^}]*"special":true')
    $r = Save '/SalesInvoice/Create' (RefForm 'WT-FT4' @{ 'Input.Footer[12]' = '1'; 'Input.Footer[13]' = '10' })
    Check 'Overall Freight mandatory: Enter Overall Freight' ((Errors $r) -match 'Enter Overall Freight' -and (WebHid 'WT-FT4') -eq 0) (Errors $r)
    $r = Save '/SalesInvoice/Create' (RefForm 'WT-FT4' @{ 'Input.Footer[12]' = '1'; 'Input.Footer[13]' = '10'; 'Input.Footer[14]' = '50' })
    $h4 = WebHid 'WT-FT4'
    Check 'invoice with TCS / overall discount / overall freight saved' ($h4 -gt 0) (Errors $r)
    $f = Foot $h4; $gross = Gross $h4; $body = [double](Scalar "select fgross from fl_header where hid = $h4")
    $tcs = R2 ($gross * 1 / 100); $dis = R2 (-$gross * 10 / 100)
    Check "TCS 1% of fgross ($tcs), overall discount -10% ($dis), freight Value 50 -> 0" ($f.fscreenper12 -eq 1 -and (Near $f.fscreenvalue12 $tcs) -and $f.fscreenper13 -eq 10 -and (Near $f.fscreenvalue13 $dis) -and $f.fscreenper14 -eq 50 -and $f.fscreenvalue14 -eq 0) "$($f.fscreenvalue12) $($f.fscreenvalue13) $($f.fscreenvalue14)"
    $total = $body + $tcs + $dis; $net = [Math]::Round($total, [MidpointRounding]::ToEven)
    Check "net = body + TCS + discount, rounded ($net)" ((Near $f.fscreenvalue16 $net) -and (Near $f.fscreenvalue15 ($net - $total))) "net $($f.fscreenvalue16) roff $($f.fscreenvalue15)"
    $acc = [int](Scalar "select fcreditacc from fl_data where fhid = $h4 and ffirstrowflag = 0")
    $posts = Posting $h4
    Check 'TCS posts to its account, the discount to the sales account, no row for the 0 freight' (@($posts | Where-Object { $_.fcreditacc -eq $other -and (Near $_.fcreditamount $tcs) }).Count -eq 1 -and @($posts | Where-Object { $_.fcreditacc -eq $acc -and (Near $_.fcreditamount $dis) }).Count -eq 1 -and $f.fscreenAccpost12 -eq $other -and $f.fscreenAccpost13 -eq $acc) ($posts | ForEach-Object { "$($_.fdebitacc) $($_.fcreditacc) $($_.fcreditamount)" })
    Check 'double entry balances with the special footers' (Near (Scalar "select sum(fdebitamount + fcreditamount) from fl_data where fhid = $h4") 0)
    $e = (Get "/SalesInvoice/Edit/$h4").Content
    Check 'edit form reloads TCS 1, discount 10, freight 50' ((FooterBox $e 12) -match 'value="1"' -and (FooterBox $e 13) -match 'value="10"' -and (FooterBox $e 14) -match 'value="50"')
}
finally {
    RestoreFooter
    $now = (Db "select $($footCols -join ', ') from fl_salesinvoicefootersettings where fvoucherindex = 3000").Rows[0]
    Check 'footer settings restored' (@($footCols | Where-Object { "$($now[$_])" -cne "$($footSaved[$_])" }).Count -eq 0)
    RestoreCustomViews
    Db "update fl_salesinvoicetransactionsettings set fdebitAccview = @v, froundoffauto = @r where fvoucherindex = 3000" @{ '@v' = $partyView; '@r' = $roundAuto } | Out-Null
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'all voucher, bill, archive and user tables identical after cleanup' $same
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
