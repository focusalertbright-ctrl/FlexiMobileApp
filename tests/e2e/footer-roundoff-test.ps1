# Footer charges on a Receipt and round-off on cash and stock vouchers, as frm_salinv saves them:
# - a receipt's add-to-net footer posts on its own row with the party and the footer account swapped (voucherfdflg 15-17:
#   footer account on the debit side, the party on the credit side, frate 0);
# - froundoffauto 1 rounds the net of every voucher (the box is hidden on cash and stock vouchers, the rounding is not);
# - the round-off row posts to Transaction Settings' Round Off Account (froundoffaccpost) when one is set.
# Receipt 4103 and Opening Stock 4158 (Manishee00002) are the templates. Settings changed here are restored afterwards.
$V = @{ Vind = 201; Route = '/OpeningStock'; Users = 9261..9261 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')
$cleanupStock = $cleanup -replace '(?s)delete from fl_logindetails.*$', ''; $snapshotStock = $snapshotSql
$V = @{ Vind = 701; Route = '/Receipt'; Users = 9261..9261 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')

$footCols = 'finput1Text', 'finput1View', 'finput1dbname', 'finput1dtype', 'fformula1', 'fformulatype1', 'faddtonet1', 'faccountposting1'
$footSaved = (Db "select $($footCols -join ', ') from fl_salesinvoicefootersettings where fvoucherindex = 701").Rows[0]
$roffSaved = @{}; foreach ($t in 701, 201) { $roffSaved[$t] = (Db "select froundoffauto, froundoffaccpost from fl_salesinvoicetransactionsettings where fvoucherindex = $t").Rows[0] }
function SetFooter($values) { $p = @{}; $sets = foreach ($k in $values.Keys) { $p["@$k"] = $values[$k]; "$k = @$k" }; Db "update fl_salesinvoicefootersettings set $($sets -join ', ') where fvoucherindex = 701" $p | Out-Null }
function SetRoundOff([int]$type, $auto, $account) { Db "update fl_salesinvoicetransactionsettings set froundoffauto = @a, froundoffaccpost = @b where fvoucherindex = $type" @{ '@a' = "$auto"; '@b' = "$account" } | Out-Null }
function Near($a, $b) { [Math]::Abs([double]$a - [double]$b) -lt 0.006 }
function Foot($hid) { (Db "select * from fl_screenfooter where fscreenid = $hid").Rows[0] }
function MyHid($vind) { [int](Scalar "select isnull(max(hid), 0) from fl_header where vind = $vind and fuserid = 9261") }

$charges = 29; $roundAcc = 27   # two ledger accounts the journal suite also uses
# Inventory Settings' "Enable Serial No" (the user switches it while trying features): off for this suite's opening stock
# (serial numbers are serial-number-test's subject), put back afterwards.
$serialSaved = Scalar "select fenableserialno from fl_inventorysettings where fmasterid = 0"
$before = Db $snapshotSql; $beforeStock = Db $snapshotStock
Db $cleanupStock | Out-Null; Db $cleanup | Out-Null
$pw = NewUser 9261 'FooterRoff' 'Receipt,view;Receipt,add;Receipt,edit;Receipt,delete;Opening Stock,view;Opening Stock,add;Opening Stock,edit;Opening Stock,delete;'
try {
    UseJar 'footerroff'; Login 'webtest_footerroff' $pw | Out-Null

    # ---------------------------------------------------------------- receipt: footer charge + automatic round-off
    SetFooter @{ finput1Text = 'Bank Charges'; finput1View = 'Normal'; finput1dbname = 'input0'; finput1dtype = 'Decimal'; fformula1 = ''; fformulatype1 = 'Value'; faddtonet1 = 'Yes'; faccountposting1 = "$charges" }
    SetRoundOff 701 1 $roundAcc
    $page = (Get '/Receipt/Create').Content
    Check 'receipt form: the footer box and a totals preview' ($page -match 'name="Input.Footer\[0\]"' -and $page -match 'for="footer-0"[^>]*>Bank Charges<' -and $page -match 'id="totals"' -and $page -match '"autoRoundOff":true')
    $form = @(CashReferenceForm 4103 'WT-RF1' @{ 'Input.Date' = (Get-Date).ToString('yyyy-MM-dd'); 'Input.Amount' = '1000.5'; 'Input.Footer[0]' = '10'; 'Input.RemainderOnAccount' = 'true' } | Where-Object { $_[0] -notlike 'Input.Adjustments*' })
    $r = Save '/Receipt/Create' $form
    $rc = MyHid 701
    Check 'receipt with a footer charge saved (no longer refused)' ($rc -gt 0 -and $r.Content -match 'Saved Successfully') (@(Errors $r) + "status $($r.StatusCode)")
    $f = Foot $rc
    Check 'footer: input 10, amount 10, account Bank Charges; net 1010.5 rounded to 1010 (banker''s), round-off -0.5 to the Round Off Account' ($f.fscreenper0 -eq 10 -and (Near $f.fscreenvalue0 10) -and $f.fscreenAccpost0 -eq $charges -and (Near $f.fscreenvalue16 1010) -and (Near $f.fscreenvalue15 -0.5) -and $f.fscreenAccpost15 -eq $roundAcc) "per $($f.fscreenper0) val $($f.fscreenvalue0) net $($f.fscreenvalue16) roff $($f.fscreenvalue15) acc $($f.fscreenAccpost15)"
    $party = [int](Scalar "select fcreditacc from fl_data where fhid = $rc and ffirstrowflag = 0")
    $rows = @((Db "select fdebitacc, fcreditacc, fcreditamount, frate from fl_data where fhid = $rc and ffirstrowflag = 2 order by fbid").Rows)
    $fr = @($rows | Where-Object { $_.fdebitacc -eq $charges }); $rr = @($rows | Where-Object { $_.fdebitacc -eq $roundAcc })
    Check 'footer row: Bank Charges debit side, the party credit side, 10, frate 0 (the desktop''s swap)' ($fr.Count -eq 1 -and $fr[0].fcreditacc -eq $party -and (Near ([Math]::Abs($fr[0].fcreditamount)) 10) -and $fr[0].frate -eq 0) ($rows | ForEach-Object { "$($_.fdebitacc) $($_.fcreditacc) $($_.fcreditamount) $($_.frate)" })
    Check 'round-off row: the Round Off Account, 0.5, frate 0' ($rr.Count -eq 1 -and $rr[0].fcreditacc -eq $party -and (Near ([Math]::Abs($rr[0].fcreditamount)) 0.5) -and $rr[0].frate -eq 0)
    Check 'double entry balances' (Near (Scalar "select sum(fdebitamount + fcreditamount) from fl_data where fhid = $rc") 0)
    Check 'the bill (on account) is the net, 1010' (Near (Scalar "select sum(abs(b.fAmount)) from fl_billadjust b join fl_data d on d.fbid = b.fRefId where d.fhid = $rc and b.freftype = 2") 1010)
    $e = (Get "/Receipt/Edit/$rc").Content
    Check 'edit form reloads the footer input' ($e -match '<input id="footer-0"[^>]*value="10"')

    # ---------------------------------------------------------------- opening stock: automatic round-off although the box is hidden
    $V.Vind = 201
    SetRoundOff 201 1 $roundAcc
    Db "update fl_inventorysettings set fenableserialno = 0 where fmasterid = 0" | Out-Null
    $qty = [double](Scalar "select top 1 fqty from fl_data where fhid = 4158 and ffirstrowflag = 0")
    $r = Save '/OpeningStock/Create' (ReferenceForm 4158 'WT-OS1' @{ 'Input.Lines[0].Rate' = '10.33' })
    $V.Vind = 701
    $os = MyHid 201
    Check 'opening stock saved' ($os -gt 0 -and $r.Content -match 'Saved Successfully') (@(Errors $r) + "status $($r.StatusCode)")
    $f = Foot $os; $total = [double](Scalar "select fgross from fl_header where hid = $os"); $net = [Math]::Round($total, [MidpointRounding]::ToEven)
    Check "opening stock net $total rounded to $net, round-off $([Math]::Round($net - $total, 2)) stored" ((Near $f.fscreenvalue16 $net) -and (Near $f.fscreenvalue15 ($net - $total)) -and [Math]::Abs($net - $total) -ge 0.005) "qty $qty total $total net $($f.fscreenvalue16) roff $($f.fscreenvalue15)"
    Check 'opening stock: a round-off row to the Round Off Account' (@((Db "select fcreditacc, fcreditamount from fl_data where fhid = $os and ffirstrowflag = 2").Rows | Where-Object { $_.fcreditacc -eq $roundAcc -and (Near ([Math]::Abs($_.fcreditamount)) ([Math]::Abs($net - $total))) }).Count -eq 1)
    $page = (Get '/OpeningStock/Create').Content
    Check 'opening stock form: no round-off box, the rounding shown in the preview' ($page -notmatch 'name="Input.RoundOff"' -and $page -match '"autoRoundOff":true')
}
finally {
    Db "update fl_inventorysettings set fenableserialno = @s where fmasterid = 0" @{ '@s' = $serialSaved } | Out-Null
    $p = @{}; $sets = foreach ($c in $footCols) { $p["@$c"] = if ($footSaved[$c] -is [DBNull]) { [DBNull]::Value } else { $footSaved[$c] }; "$c = @$c" }
    Db "update fl_salesinvoicefootersettings set $($sets -join ', ') where fvoucherindex = 701" $p | Out-Null
    foreach ($t in 701, 201) { Db "update fl_salesinvoicetransactionsettings set froundoffauto = @a, froundoffaccpost = @b where fvoucherindex = $t" @{ '@a' = $roffSaved[$t].froundoffauto; '@b' = $roffSaved[$t].froundoffaccpost } | Out-Null }
    Db $cleanupStock | Out-Null; Db $cleanup | Out-Null
    $same = $true
    foreach ($pair in @(@($before, (Db $snapshotSql)), @($beforeStock, (Db $snapshotStock)))) {
        foreach ($col in $pair[0].Columns.ColumnName) { if ("$($pair[0].Rows[0][$col])" -ne "$($pair[1].Rows[0][$col])") { $same = $false; "      changed: $col $($pair[0].Rows[0][$col]) -> $($pair[1].Rows[0][$col])" } }
    }
    Check 'all voucher, bill, archive, stock and user tables identical after cleanup' $same
    $now = (Db "select $($footCols -join ', ') from fl_salesinvoicefootersettings where fvoucherindex = 701").Rows[0]
    Check 'receipt footer and round-off settings restored' (@($footCols | Where-Object { "$($now[$_])" -cne "$($footSaved[$_])" }).Count -eq 0 -and "$(Scalar "select froundoffauto from fl_salesinvoicetransactionsettings where fvoucherindex = 201")" -eq "$($roffSaved[201].froundoffauto)")
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
