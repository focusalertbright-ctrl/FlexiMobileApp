# E_Way Bill / E-Invoice / Export tabs (frm_salinv + TransportTabBuilder) on a Sales Invoice (mapped B2B / B2C / EXP in
# Manishee00002's GST › Voucher Type, both active in GST Configuration), against a fake PeriOne GSP this suite runs on port 7298.
# Start the app with the fake GSP account (nothing reaches PeriOne):
#   $env:PeriOne__BaseUrl = 'http://localhost:7298'; $env:PeriOne__Email = 'wt@example.com'; $env:PeriOne__Username = 'wt'
#   $env:PeriOne__Password = 'wt'; $env:PeriOne__ClientId = 'WTCLIENT'; $env:PeriOne__ClientSecret = 'WTSECRET'; $env:PeriOne__Gstin = '33WTGSTIN0000Z5'
#   dotnet run --project src\Manishee.Web\Manishee.Web.csproj --launch-profile https
# Settings it changes (the invoice's customer view, GST Configuration's e-way bill switch) are restored; its vouchers and their
# fl_ewaybill / fl_einvoice / fl_eexport rows are removed.
$V = @{ Vind = 3000; Route = '/SalesInvoice'; Users = 9271..9271 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')

$fakeDir = Join-Path $JarDir 'fake-perione'
Remove-Item $fakeDir -Recurse -ErrorAction SilentlyContinue; New-Item -ItemType Directory $fakeDir | Out-Null
$failFlag = Join-Path $fakeDir 'fail.flag'; $fakeLog = Join-Path $fakeDir 'requests.log'
$fake = Start-Job -ArgumentList $fakeDir -ScriptBlock {
    param($dir)
    $l = New-Object System.Net.HttpListener; $l.Prefixes.Add('http://localhost:7298/'); $l.Start()
    while ($true) {
        $c = $l.GetContext(); $path = $c.Request.Url.AbsolutePath
        $body = (New-Object IO.StreamReader($c.Request.InputStream, [Text.Encoding]::UTF8)).ReadToEnd()
        $h = $c.Request.Headers
        Add-Content -Path (Join-Path $dir 'requests.log') -Encoding UTF8 -Value ("@@ $($c.Request.HttpMethod) $path token=$($h['auth-token']) gstin=$($h['gstin']) client=$($h['client_id']) user=$($h['username']) query=$($c.Request.Url.Query)`n$body")
        # The e-way bill API (/ewaybillapi/v1.03): its own authenticate, and canewb (refused with HTTP 500 while ewbfail.flag exists).
        $out = if ($path -like '/ewaybillapi/v1.03/authenticate') { '{"status_cd":"1","status_desc":"WT authenticated"}' }
            elseif ($path -like '/ewaybillapi/v1.03/ewayapi/canewb') {
                if (Test-Path (Join-Path $dir 'ewbfail.flag')) { $c.Response.StatusCode = 500; '{"status_cd":"0","status_desc":"WT e-way bill cancel refused"}' }
                else { '{"status_cd":"1","data":{"ewayBillNo":351009999999,"cancelDate":"15/10/2026 10:59:00 AM"}}' } }
            elseif ($path -like '*/authenticate') { '{"status_cd":"Success","data":{"AuthToken":"WTTOKEN"}}' }
            elseif ($path -like '*/GSTNDETAILS/*') { '{"status_cd":"1","data":{}}' }
            elseif ($path -like '*/GENERATE_EWAYBILL/*') { '{"status_cd":"1","data":{"EwbNo":351009999999,"EwbDt":"2026-10-15 10:21:00","EwbValidTill":"2026-10-16 23:59:00"}}' }
            elseif ($path -like '*/GENERATE/*') {
                if (Test-Path (Join-Path $dir 'fail.flag')) { '{"status_cd":"0","status_desc":[{"ErrorCode":"2150","ErrorMessage":"Duplicate IRN"}]}' }
                else { '{"status_cd":"1","data":{"Irn":"WTIRN0000000000000000000000000000000000000000000000000000000001","AckNo":112233445566,"AckDt":"2026-10-15 10:20:30","SignedQRCode":"WTQRJWT"}}' } }
            elseif ($path -like '*/CANCEL/*') { '{"status_cd":"1","data":{"CancelDate":"2026-10-15 11:00:00"}}' }
            else { '{"status_cd":"0","status_desc":"unknown"}' }
        $bytes = [Text.Encoding]::UTF8.GetBytes($out); $c.Response.ContentType = 'application/json'; $c.Response.OutputStream.Write($bytes, 0, $bytes.Length); $c.Response.Close()
    }
}
Start-Sleep -Seconds 2
function Requests { if (Test-Path $fakeLog) { @(((Get-Content $fakeLog -Raw -Encoding UTF8) -replace '^﻿', '') -split '(?m)^@@ ' | Where-Object { $_.Trim() }) } else { @() } }
function Calls($pattern) { @(Requests | Where-Object { ($_ -split "`n")[0] -match $pattern }) }
function BodyOf($request) { ($request -split "`n", 2)[1] | ConvertFrom-Json }

$partyView = Scalar "select fdebitAccview from fl_salesinvoicetransactionsettings where fvoucherindex = 3000"
$ewayActive = Scalar "select fcol2 from fl_gstconfiguration where fmasterid = 1"
$refInv = [int](Scalar "select top 1 h.hid from fl_header h where h.vind = 3000 and exists (select 1 from fl_data d where d.fhid = h.hid and d.fsuspendflg = 0 and d.ffirstrowflag = 0 and d.fdebitacc > 0) and abs(h.finvoicetot) >= 100 order by h.hid desc")
$script:salesAcc = ''
function Form([hashtable]$edoc) {
    $o = @{ 'Input.UpdateStock' = 'false' }; if ($script:salesAcc) { $o['Input.AccountId'] = $script:salesAcc }
    foreach ($k in $edoc.Keys) { $o["Input.EDoc.$k"] = $edoc[$k] }
    ReferenceForm $refInv 'WT-ED' $o
}
function Newest { [int](Scalar "select isnull(max(hid), 0) from fl_header where vind = 3000 and fuserid = 9271") }
# The box after a save (_SaveResultDialog): its lines as "<tick> text" / "<cross> text", none when it is not on the page.
# (The marks by code: Windows PowerShell reads this BOM-less file as ANSI.)
$Tick = [string][char]0x2713; $Cross = [string][char]0x2717
function Popup($r) {
    $box = [regex]::Match($r.Content, '(?s)<div class="modal fade" id="save-result-dialog".*?</ul>').Value
    @([regex]::Matches($box, '(?s)<li[^>]*>\s*<span[^>]*>([^<]+)</span>\s*<span[^>]*>(.*?)</span>') | ForEach-Object { "$([System.Net.WebUtility]::HtmlDecode($_.Groups[1].Value)) $([System.Net.WebUtility]::HtmlDecode($_.Groups[2].Value).Trim())" })
}
# One box with the saved message first (a tick) and no green banner or error box beside it.
function PopupOnly($r, $saved) { $p = @(Popup $r); $p.Count -ge 1 -and $p[0] -like "$Tick $saved*" -and $r.Content -notmatch 'class="alert alert-success"' -and $r.Content -notmatch '(?s)id="error-dialog-body">\s*<(p|ul)' }
function Row($table, $key, $hid) { (Db "select * from $table where $key = $hid").Rows | Select-Object -First 1 }
$edocCleanup = "delete from fl_einvoice where feinvid in (select hid from fl_header where vind = 3000 and fuserid = 9271) or feinvid in (select hid from fl_headerdelete where vind = 3000 and fuserid = 9271);
delete from fl_ewaybill where fewayid in (select hid from fl_header where vind = 3000 and fuserid = 9271) or fewayid in (select hid from fl_headerdelete where vind = 3000 and fuserid = 9271);
delete from fl_eexport where fexpid in (select hid from fl_header where vind = 3000 and fuserid = 9271) or fexpid in (select hid from fl_headerdelete where vind = 3000 and fuserid = 9271);"
$edocCounts = "select (select count(*) from fl_einvoice) + (select count(*) from fl_ewaybill) * 1000 + (select count(*) from fl_eexport) * 1000000"
$before = Db $snapshotSql; $edocBefore = Scalar $edocCounts
Db $edocCleanup | Out-Null; Db $cleanup | Out-Null
$pw = NewUser 9271 'EDoc' 'Sales Invoice,view;Sales Invoice,add;Sales Invoice,edit;Sales Invoice,suspend;'
try {
    Db "update fl_salesinvoicetransactionsettings set fdebitAccview = 0 where fvoucherindex = 3000" | Out-Null
    UseJar 'edoc'; Login 'webtest_edoc' $pw | Out-Null
    $page = (Get '/SalesInvoice/Create').Content
    $script:salesAcc = [regex]::Match([regex]::Match($page, '(?s)<select id="Input_AccountId".*?</select>').Value, '<option value="([1-9]\d*)"').Groups[1].Value
    Check 'form: E_Way Bill, E-Invoice and Export tabs' ($page -match '>E_Way Bill</button>' -and $page -match '>E-Invoice</button>' -and $page -match '>Export</button>')
    Check 'form: the desktop''s lists (transport modes, export types) and the "Select Generation Option" dialog asked on Save / Suspend' ($page -match '<option value="1">Road-Regular</option>' -and $page -match '<option value="3">SEWOP</option>' -and $page -match 'type="hidden" id="edoc-generate" name="Input.EDoc.Generate" value="0"' -and $page -match 'id="edoc-generate-dialog"' -and $page -match 'Select Generation Option:' -and $page -match '>None</option>' -and $page -match '>Both</option>' -and $page -match 'data-both-generated="false"' -and $page -notmatch 'On save, generate')
    Check 'form: IRN and e-way bill number read-only' ($page -match 'id="edoc-irn"[^>]*readonly' -and $page -match 'id="edoc-ewbno"[^>]*readonly' -and $page -notmatch 'name="Input.EDoc.Irn"')

    # ---- generate both: the voucher is saved, then the IRN, then the e-way bill from it; the tabs stored
    $r = Save '/SalesInvoice/Create' (Form @{ Generate = '3'; TransportMode = '1'; Distance = '160'; VehicleNo = 'tn01ab1234'; TransactionType = '1'; ETransType = '1'
        PortCode = 'INMAA1'; ExportType = '1'; ShippingBillNo = 'SB-1'; ShippingBillDate = '2026-10-14'; Destination = 'Dubai' })
    $h1 = Newest
    Check 'saved, IRN and e-way bill generated' ($h1 -gt 0 -and $r.Content -match 'Saved Successfully' -and $r.Content -match 'IRN generated: WTIRN' -and $r.Content -match 'E-Way Bill generated: 351009999999') (@(Errors $r) + "status $($r.StatusCode)")
    $p = @(Popup $r)
    Check 'popup: Saved Successfully, IRN generated, E-Way Bill generated (all ticked), View / print; no banner' ((PopupOnly $r 'Saved Successfully: Sales Invoice') -and $p.Count -eq 3 -and $p[1] -like "$Tick IRN generated: WTIRN*" -and $p[2] -eq "$Tick E-Way Bill generated: 351009999999" -and $r.Content -match '(?s)id="save-result-dialog".*?>View / print</a>') $p
    $einv = Row 'fl_einvoice' 'feinvid' $h1; $ewb = Row 'fl_ewaybill' 'fewayid' $h1; $exp = Row 'fl_eexport' 'fexpid' $h1
    Check 'fl_einvoice: IRN, Ack No, Ack Date, signed QR, transaction type 1' ($einv.firn -like 'WTIRN*' -and $einv.fack_no -eq '112233445566' -and $einv.fack_dt -eq '2026-10-15 10:20:30.000' -and $einv.fsigned_qr_code -eq 'WTQRJWT' -and $einv.fTransactionType -eq 1) "$($einv.firn) $($einv.fack_no) $($einv.fack_dt)"
    Check 'fl_ewaybill: number, generation date, 12-hour validity, mode 1, 160 km, vehicle upper-cased' ($ewb.fewb_no -eq '351009999999' -and $ewb.fewb_gendt -eq '2026-10-15 10:21:00.000' -and $ewb.fewb_valid_till -eq '16/10/2026 11:59:00' -and $ewb.ftransport_mode -eq 1 -and $ewb.fdistance -eq 160 -and $ewb.fvehicle_no -eq 'TN01AB1234' -and $ewb.feTransType -eq 1) "$($ewb.fewb_no) $($ewb.fewb_gendt) $($ewb.fewb_valid_till) $($ewb.fvehicle_no)"
    Check 'fl_eexport: port code, shipping bill, date, destination, export type WOPAY (1)' ($exp.fportcode -eq 'INMAA1' -and $exp.fshippingbillno -eq 'SB-1' -and $exp.fshippingbilldate -eq [datetime]'2026-10-14' -and $exp.fdestination -eq 'Dubai' -and $exp.fexporttype -eq 1)
    $gen = @(Calls '^POST .*/GENERATE/'); $ew = @(Calls 'GENERATE_EWAYBILL')   # @(): a one-item result would come back as a string
    Check 'requests: authenticate (credentials), GSTIN details, GENERATE, GENERATE_EWAYBILL with the auth token and GSTIN' ((Calls '^GET .*/authenticate').Count -ge 2 -and (Calls 'GSTNDETAILS').Count -ge 2 -and $gen.Count -eq 1 -and $ew.Count -eq 1 -and ($gen[0] -split "`n")[0] -match 'token=WTTOKEN gstin=33WTGSTIN0000Z5 client=WTCLIENT') (Requests | ForEach-Object { ($_ -split "`n")[0] })
    $p = BodyOf $gen[0]
    $vno = [string](Scalar "select vno from fl_header where hid = $h1"); $buyerGstin = [string](Scalar "select isnull(c.fGSTIN, '') from fl_customermaster c where c.fmasterid = (select fdebitacc from fl_data where fhid = $h1 and ffirstrowflag = 0)")
    $lines = [int](Scalar "select count(*) from fl_data where fhid = $h1 and ffirstrowflag <> 2")
    Check 'IRN payload: B2B INV with the voucher number and date, company seller, customer buyer, ship = buyer (Regular)' ($p.TranDtls.SupTyp -eq 'B2B' -and $p.DocDtls.Typ -eq 'INV' -and $p.DocDtls.No -eq $vno -and $p.DocDtls.Dt -match '^\d\d/\d\d/\d{4}$' -and $p.SellerDtls.Gstin -eq ([string](Scalar "select fgstin from fl_companydetails")).Trim() -and $p.BuyerDtls.Gstin -eq $buyerGstin.Trim() -and $p.ShipDtls.LglNm -eq $p.BuyerDtls.LglNm)
    $assVal = [double](($p.ItemList | ForEach-Object { [double]$_.AssAmt }) | Measure-Object -Sum).Sum
    Check "IRN payload: one item per line ($lines), AssVal = their taxable values, TotInvVal = taxable + taxes, ExpDtls for export" (@($p.ItemList).Count -eq $lines -and [Math]::Abs($p.ValDtls.AssVal - $assVal) -lt 0.01 -and [Math]::Abs($p.ValDtls.TotInvVal - ($p.ValDtls.AssVal + $p.ValDtls.CgstVal + $p.ValDtls.SgstVal + $p.ValDtls.IgstVal)) -lt 0.01 -and $null -ne $p.ExpDtls)
    $wp = BodyOf $ew[0]
    Check 'e-way bill payload: the IRN, distance "160", mode "1", vehicle, VehType R; no transporter (none typed)' ($wp.Irn -like 'WTIRN*' -and $wp.Distance -eq '160' -and $wp.TransMode -eq '1' -and $wp.VehNo -eq 'TN01AB1234' -and $wp.VehType -eq 'R' -and $null -eq $wp.TransId)

    # ---- edit: both generated -> database only
    $e = (Get "/SalesInvoice/Edit/$h1").Content
    Check 'edit form: the generated IRN / e-way bill shown; Update / Suspend ask "IRN and e-way bill already generated ..." with None (OK / Cancel)' ($e -match 'id="edoc-irn"[^>]*value="WTIRN' -and $e -match 'id="edoc-ewbno"[^>]*value="351009999999"' -and $e -match 'data-both-generated="true"' -and $e -match 'IRN and e-way bill already generated for this document, update in database only' -and $e -match 'id="edoc-generate-message"')
    $count = (Requests).Count
    $r = Save "/SalesInvoice/Edit/$h1" (Form @{ Generate = '3'; TransportMode = '2'; Distance = '200'; PortCode = 'INMAA9'; TransactionType = '1' })
    $ewb = Row 'fl_ewaybill' 'fewayid' $h1; $einv = Row 'fl_einvoice' 'feinvid' $h1
    Check 'update: no GSP request, tabs updated, generated values kept' ($r.Content -match 'Updated Successfully' -and (Requests).Count -eq $count -and $ewb.ftransport_mode -eq 2 -and $ewb.fdistance -eq 200 -and $ewb.fewb_no -eq '351009999999' -and $einv.firn -like 'WTIRN*' -and (Row 'fl_eexport' 'fexpid' $h1).fportcode -eq 'INMAA9') (@(Errors $r))
    Check 'popup: Updated Successfully alone (nothing requested)' ((PopupOnly $r 'Updated Successfully: Sales Invoice') -and @(Popup $r).Count -eq 1) @(Popup $r)
    $d = (Get "/SalesInvoice/Details/$h1").Content
    Check 'details: IRN, Ack No and e-way bill number listed' ($d -match 'id="voucher-edoc"' -and $d -match 'WTIRN' -and $d -match '351009999999')

    # ---- a refused IRN: the voucher stays saved, the GSP's errors shown, nothing generated
    New-Item -ItemType File $failFlag | Out-Null
    # (Transport Mode and Vehicle Number are required while the e-way bill is active.)
    $r = Save '/SalesInvoice/Create' (Form @{ Generate = '1'; TransactionType = '1'; TransportMode = '1'; VehicleNo = 'TN01AB1234' })
    Remove-Item $failFlag
    $h2 = Newest
    Check 'IRN refused: voucher saved, "IRN Generation Failed" with the GSP''s [2150] Duplicate IRN' ($h2 -gt $h1 -and $r.Content -match 'Saved Successfully' -and $r.Content -match 'IRN Generation Failed' -and $r.Content -match '\[2150\] Duplicate IRN' -and (Row 'fl_einvoice' 'feinvid' $h2).firn -eq '') (@(Errors $r))
    $p = @(Popup $r)
    Check 'popup: Saved Successfully (tick), then IRN Generation Failed (cross) with [2150] Duplicate IRN, in one box' ((PopupOnly $r 'Saved Successfully: Sales Invoice') -and $p.Count -eq 2 -and $p[1] -like "$Cross IRN Generation Failed*" -and $p[1] -match '\[2150\] Duplicate IRN' -and $r.Content -match 'text-danger" id="save-result-title"') $p
    Check 'e-Invoice only: no e-way bill requested' ((Calls 'GENERATE_EWAYBILL').Count -eq 1)

    # ---- e-way bill switched off in GST Configuration: choosing it is refused before anything is saved
    Db "update fl_gstconfiguration set fcol2 = 0 where fmasterid = 1" | Out-Null
    $r = Save '/SalesInvoice/Create' (Form @{ Generate = '2'; TransactionType = '1' })
    Check 'e-way bill off: "Gst config e-waybill active is off,please turn on", nothing saved' ($r.Content -match 'Gst config e-waybill active is off,please turn on' -and (Newest) -eq $h2) (@(Errors $r))
    # SaveFunction runs for Suspend as well: the same choice is refused there too.
    $r = Save '/SalesInvoice/Create' (Form @{ Generate = '2'; TransactionType = '1' }) 'suspend'
    Check 'e-way bill off: Suspend refused the same way, nothing saved' ($r.Content -match 'Gst config e-waybill active is off,please turn on' -and (Newest) -eq $h2) (@(Errors $r))
    Check 'e-way bill off: no E_Way Bill tab' ((Get '/SalesInvoice/Create').Content -notmatch '>E_Way Bill</button>')
    Db "update fl_gstconfiguration set fcol2 = @v where fmasterid = 1" @{ '@v' = $ewayActive } | Out-Null

    # ---- suspending a saved voucher cancels its e-way bill (the e-way bill API's canewb), then its IRN (the e-invoice API's
    # CANCEL); its rows stay. First the portal refuses the e-way bill with HTTP 500: its reason is shown and the IRN is not
    # asked (the portal refuses an IRN whose e-way bill is active). Then it is suspended again, with both cancelled.
    $cancelCalls = '^POST .*(/ewayapi/canewb|/CANCEL/)'
    New-Item -ItemType File (Join-Path $fakeDir 'ewbfail.flag') | Out-Null
    $cancelsBefore = (Calls $cancelCalls).Count
    $r = Save "/SalesInvoice/Edit/$h1" (Form @{ TransactionType = '1' }) 'suspend'
    Remove-Item (Join-Path $fakeDir 'ewbfail.flag')
    $sent = @(Calls $cancelCalls | Select-Object -Skip $cancelsBefore)
    Check 'suspend: an e-way bill cancel refused with HTTP 500 shows the portal''s reason, and the IRN is not asked' ($r.Content -match 'E-Way Bill 351009999999 not cancelled' -and $r.Content -match 'HTTP 500 Internal Server Error: WT e-way bill cancel refused' -and $r.Content -match 'IRN not cancelled: its e-way bill must be cancelled first' -and $sent.Count -eq 1 -and $sent[0] -match '/ewayapi/canewb') (@(Errors $r))
    $p = @(Popup $r)
    Check 'popup: Suspended Successfully (tick), the e-way bill cancel and IRN not cancelled (crosses)' ((PopupOnly $r 'Suspended Successfully: Sales Invoice') -and $p.Count -eq 3 -and $p[1] -like "$Cross E-Way Bill 351009999999 not cancelled*" -and $p[2] -like "$Cross IRN not cancelled*") $p
    $cancelsBefore = (Calls $cancelCalls).Count
    $authBefore = (Calls '^GET /ewaybillapi/v1\.03/authenticate').Count
    $r = Save "/SalesInvoice/Edit/$h1" (Form @{ TransactionType = '1' }) 'suspend'
    $sent = @(Calls $cancelCalls | Select-Object -Skip $cancelsBefore)
    $ewbAuth = @(Calls '^GET /ewaybillapi/v1\.03/authenticate' | Select-Object -Skip $authBefore)
    $ewb = if ($sent.Count -ge 1) { BodyOf $sent[0] }; $irn = if ($sent.Count -ge 2) { BodyOf $sent[1] }
    Check 'suspend: the e-way bill API''s authenticate (email, username, password; no auth token), then canewb (ewbNo, reason 2 Order Cancelled), then the IRN''s CANCEL (reason 2)' ($r.Content -match 'Suspended Successfully' -and $ewbAuth.Count -ge 1 -and $ewbAuth[0] -match 'query=\?email=wt%40example\.com&username=wt&password=wt' -and $ewbAuth[0] -match 'gstin=33WTGSTIN0000Z5' -and $sent.Count -eq 2 -and $sent[0] -match '/ewayapi/canewb' -and $sent[0] -match 'token= ' -and $ewb.ewbNo -eq 351009999999 -and $ewb.cancelRsnCode -eq 2 -and $ewb.cancelRmrk -eq 'Order Cancelled' -and $sent[1] -match '/CANCEL/' -and $irn.Irn -like 'WTIRN*' -and $irn.CnlRsn -eq '2') (@(Errors $r))
    Check 'suspend: the stored IRN / e-way bill rows are kept' ((Row 'fl_einvoice' 'feinvid' $h1).firn -like 'WTIRN*' -and (Row 'fl_ewaybill' 'fewayid' $h1).fewb_no -eq '351009999999')
    $edit = (Get "/SalesInvoice/Edit/$h1").Content
    Check 'suspend: the portal''s IRN cancel date is stored and shown read-only in Einvoice Cancel Dt' ((Row 'fl_einvoice' 'feinvid' $h1).feinvoicecanceldt -eq '2026-10-15 11:00:00' -and $edit -match 'id="edoc-einvcanceldt" value="2026-10-15 11:00:00"[^>]*readonly')
    Check 'suspend: the portal''s e-way bill cancel date is stored in EWB Cancel dt' ((Row 'fl_ewaybill' 'fewayid' $h1).fewbcanceldt -eq '15/10/2026 10:59:00 AM' -and $edit -match 'id="edoc-EwbCancelDate"[^>]*value="15/10/2026 10:59:00 AM"')
}
finally {
    Db "update fl_salesinvoicetransactionsettings set fdebitAccview = @v where fvoucherindex = 3000" @{ '@v' = $partyView } | Out-Null
    Db "update fl_gstconfiguration set fcol2 = @v where fmasterid = 1" @{ '@v' = $ewayActive } | Out-Null
    Db $edocCleanup | Out-Null; Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'voucher, bill, archive and user tables identical after cleanup; e-document rows back to before' ($same -and (Scalar $edocCounts) -eq $edocBefore)
    Check 'settings restored (customer view, e-way bill switch)' ("$(Scalar "select fdebitAccview from fl_salesinvoicetransactionsettings where fvoucherindex = 3000")" -eq "$partyView" -and "$(Scalar "select fcol2 from fl_gstconfiguration where fmasterid = 1")" -eq "$ewayActive")
    Stop-Job $fake -ErrorAction SilentlyContinue; Remove-Job $fake -Force -ErrorAction SilentlyContinue
    Remove-Item $fakeDir -Recurse -ErrorAction SilentlyContinue
    Get-ChildItem $JarDir -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
