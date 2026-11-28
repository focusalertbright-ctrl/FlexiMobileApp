param([int]$Vind = 3000)
$cs = if ($env:MANISHEE_TEST_DB) { $env:MANISHEE_TEST_DB } else { "Server=.;Database=Manishee00002;Integrated Security=True" }
$cn = New-Object System.Data.SqlClient.SqlConnection $cs; $cn.Open()
function Q($sql) { $a = New-Object System.Data.SqlClient.SqlDataAdapter($sql, $cn); $t = New-Object System.Data.DataTable; [void]$a.Fill($t); ,$t }
$lines = Q @"
select d.fhid, d.fbid, d.fvoucherno, d.ffirstrowflag, d.fsuspendflg, d.fqty, d.frate, d.fconv, d.fgross, d.fdebitamount, d.fcreditamount,
       s.fdisper, s.fdisval, s.fpackingper, s.fpackingval, s.ffreightper, s.ffrieightval, s.ftaxableval, s.fcgstper, s.fcgstval, s.fsgstper, s.fsgstval,
       s.figstper, s.figstval, s.fcessper, s.fcessval, s.fnettotalval
from fl_data d left join fl_screendata s on s.fscreenid = d.fbid
where d.fvchindex = $Vind and d.ffirstrowflag <> 2 and d.fsuspendflg <> 2 order by d.fhid, d.fseqid
"@
$footer = @{}; foreach ($r in (Q "select * from fl_screenfooter").Rows) { $footer[[int]$r.fscreenid] = $r }
$headers = @{}; foreach ($r in (Q "select hid, fgross, ftaxable, finvoicetot from fl_header where vind = $Vind").Rows) { $headers[[int]$r.hid] = $r }
$roff = @{}; foreach ($r in (Q "select fhid, sum(fcreditamount) a from fl_data where fvchindex=$Vind and ffirstrowflag=2 group by fhid").Rows) { $roff[[int]$r.fhid] = [double]$r.a }
$cn.Close()
function Near($a, $b) { [math]::Abs([double]$a - [double]$b) -lt 0.011 }
$issues = @{}; function Issue($k, $msg) { if (-not $issues[$k]) { $issues[$k] = @() }; $issues[$k] += $msg }
$noScreen = 0; $script:lineNets = @{}
foreach ($l in $lines.Rows) {
    if ($l.ftaxableval -is [DBNull]) { $noScreen++; continue }
    $v = $l.fvoucherno
    if (-not (Near $l.fgross ([double]$l.fqty * [double]$l.frate))) { Issue 'gross = qty*rate' "$v bid=$($l.fbid): $($l.fgross) vs $($l.fqty)*$($l.frate)" }
    if (-not (Near $l.fdisval (-[double]$l.fgross * [double]$l.fdisper / 100))) { Issue 'disval = -gross*disper%' "$v bid=$($l.fbid): $($l.fdisval) per=$($l.fdisper)" }
    $tx = [double]$l.fgross + [double]$l.fdisval + [double]$l.fpackingval + [double]$l.ffrieightval
    if (-not (Near $l.ftaxableval $tx) -and $l.fsuspendflg -ne 3) { Issue 'taxable = gross+dis+packing+freight' "$v bid=$($l.fbid): $($l.ftaxableval) vs $tx" }
    foreach ($t in 'cgst','sgst','igst') { $per = [double]$l."f$($t)per"; $val = [double]$l."f$($t)val"; if (-not (Near $val ([double]$l.ftaxableval * $per / 100))) { Issue "$t val = taxable*per%" "$v bid=$($l.fbid): $val per=$per" } }
    $net = [double]$l.fgross + [double]$l.fdisval + [double]$l.fpackingval + [double]$l.fcgstval + [double]$l.fsgstval + [double]$l.figstval
    $script:lineNets[[int]$l.fbid] = $net
}
$byVoucher = $lines.Rows | Group-Object fhid
foreach ($g in $byVoucher) {
    $hid = [int]$g.Name; $rows = @($g.Group); $v = $rows[0].fvoucherno
    $lineNet = ($rows | ForEach-Object { $x = $script:lineNets[[int]$_.fbid]; if ($null -eq $x) { [double]$_.fgross } else { $x } } | Measure-Object -Sum).Sum
    $f = $footer[$hid]; $foot16 = if ($f) { [double]$f.fscreenvalue16 } else { $null }; $foot15 = if ($f) { [double]$f.fscreenvalue15 } else { 0 }
    $ro = if ($roff.ContainsKey($hid)) { $roff[$hid] } else { 0 }
    $first = $rows | Where-Object { $_.ffirstrowflag -eq 0 } | Select-Object -First 1
    $h = $headers[$hid]
    if ($null -eq $foot16) { Issue 'footer row exists' "$v hid=$hid" }
    else {
        if (-not (Near $foot16 ($lineNet + $ro))) { Issue 'footer net = sum(line net) + roundoff row' "$v hid=$hid foot16=$foot16 lines=$lineNet roff=$ro foot15=$foot15" }
        if ($first -and -not (Near $first.fcreditamount $lineNet)) { Issue 'first-row credit = sum(line net)' "$v hid=$hid first=$($first.fcreditamount) foot16=$foot16" }
        if ($first -and -not (Near $first.fdebitamount (-$foot16))) { Issue 'first-row debit = -footer net' "$v hid=$hid first=$($first.fdebitamount)" }
    }
    if ($h -and $foot16 -ne $null -and -not (Near $h.finvoicetot (-$foot16))) { Issue 'header finvoicetot = -footer net' "$v hid=$hid tot=$($h.finvoicetot) foot16=$foot16" }
    $gross = ($rows | ForEach-Object { [double]$_.fgross } | Measure-Object -Sum).Sum
    if ($h -and -not (Near $h.fgross $lineNet)) { Issue 'header fgross = sum(line net)' "$v hid=$hid header=$($h.fgross) lines=$gross" }
    $taxable = ($rows | ForEach-Object { if ($_.ftaxableval -is [DBNull]) { 0 } else { [double]$_.ftaxableval } } | Measure-Object -Sum).Sum
    if ($h -and -not (Near $h.ftaxable $taxable)) { Issue 'header ftaxable = sum(line taxable)' "$v hid=$hid header=$($h.ftaxable) lines=$taxable" }
}
"vouchers: $($byVoucher.Count)  lines: $($lines.Rows.Count)  lines without screendata: $noScreen"
$rules = 'gross = qty*rate', 'disval = -gross*disper%', 'taxable = gross+dis+packing+freight', 'cgst val = taxable*per%', 'sgst val = taxable*per%', 'igst val = taxable*per%', 'footer row exists', 'footer net = sum(line net) + roundoff row', 'first-row credit = sum(line net)', 'first-row debit = -footer net', 'header finvoicetot = -footer net', 'header fgross = sum(line net)', 'header ftaxable = sum(line taxable)'
foreach ($r in $rules) { $n = @($issues[$r]).Where({ $_ }).Count; "{0,-45} {1}" -f $r, $(if ($n -eq 0) { 'OK' } else { "$n mismatch(es): " + ((@($issues[$r]) | Select-Object -First 3) -join ' | ') }) }
