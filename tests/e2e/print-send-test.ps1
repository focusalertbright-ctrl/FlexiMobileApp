# Print › choose (frm_printsettings_choose) with WhatsApp / Email (Report.btn_send_Click) on a Sales Invoice.
# Needs the app started with a fake Graph API and an unreachable SMTP server, so nothing reaches Meta or Gmail:
#   $env:Sending__GraphApiBase = 'http://localhost:7299/v23.0'; $env:Sending__SmtpHost = '127.0.0.1'; $env:Sending__SmtpPort = '2'
#   dotnet run --project src\Manishee.Web\Manishee.Web.csproj --launch-profile https
# This suite runs the fake Graph API itself (port 7299). Every setting it changes (fl_whatsapp / fl_emailprintsettings rows
# of type 3000, the customer's contact fields, the invoice's send counts) is put back afterwards.
$V = @{ Vind = 3000; Route = '/SalesInvoice'; Users = 9251..9252 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')

$fakeLog = Join-Path $JarDir 'fake-graph.log'
Remove-Item $fakeLog -ErrorAction SilentlyContinue
# The fake Graph API: /media answers a media id, /messages a message id; each request is logged (path, then body).
$fake = Start-Job -ArgumentList $fakeLog -ScriptBlock {
    param($log)
    $l = New-Object System.Net.HttpListener; $l.Prefixes.Add('http://localhost:7299/'); $l.Start()
    while ($true) {
        $c = $l.GetContext()
        $ms = New-Object IO.MemoryStream; $c.Request.InputStream.CopyTo($ms)
        $body = [Text.Encoding]::GetEncoding('ISO-8859-1').GetString($ms.ToArray())
        Add-Content -Path $log -Value ("@@ " + $c.Request.Url.AbsolutePath + " auth=" + $c.Request.Headers['Authorization'] + "`n" + $body) -Encoding UTF8
        $out = if ($c.Request.Url.AbsolutePath -like '*/media') { '{"id":"MEDIA123"}' } else { '{"messages":[{"id":"wamid.X"}]}' }
        $bytes = [Text.Encoding]::UTF8.GetBytes($out); $c.Response.ContentType = 'application/json'
        $c.Response.OutputStream.Write($bytes, 0, $bytes.Length); $c.Response.Close()
    }
}
Start-Sleep -Seconds 2

$inv = [int](Scalar "select top 1 h.hid from fl_header h where h.vind = 3000 and exists (select 1 from fl_data d where d.fhid = h.hid and d.fsuspendflg = 0 and d.ffirstrowflag = 0 and d.fdebitacc > 0) order by h.hid desc")
$party = [int](Scalar "select top 1 fdebitacc from fl_data where fhid = $inv and ffirstrowflag = 0")
$number = [string](Scalar "select vno from fl_header where hid = $inv")
$layout = [int](Scalar "select top 1 fmasterid from fl_printsettings where factive = 1 and fvoucherindex = 3000 order by fsdef desc, fmasterid desc")
$counts = @{}; foreach ($r in (Db "select fbid, faddition4, faddition5 from fl_data where fhid = $inv").Rows) { $counts[[int]$r.fbid] = @($r.faddition4, $r.faddition5) }
$contact = (Db "select fcountrycode, fmobile, femail from fl_customermaster where fmasterid = $party").Rows[0]
function Exists([string]$table) { [int](Scalar "select case when object_id('dbo.$table', 'U') is null then 0 else 1 end") -eq 1 }
$hadWhatsApp = Exists 'fl_whatsapp'
$senderRows = @{}
foreach ($t in 'fl_whatsapp', 'fl_emailprintsettings') {
    if ((Exists $t)) { $senderRows[$t] = Db "select * from $t where fvoucherindex = 3000" }
}
$printed = [int](Scalar "select isprint from fl_header where hid = $inv")
$userCleanup = "delete from fl_logindetails where fuserid between 9251 and 9252; delete from fl_user where fmasterid between 9251 and 9252; delete from fl_role where froleid between 9251 and 9252;"
Db $userCleanup | Out-Null

function SetSender([string]$table, [string]$first, [string]$second, [int]$active) {
    $cols = if ($table -eq 'fl_whatsapp') { 'ftoken', 'fphonenumberid', 'fwhatstype' } else { 'fusername', 'fpassword', 'femailtype' }
    if (-not (Exists $table)) {
        Db "create table dbo.$table (fId int identity(1,1) primary key, fvoucherindex int not null, $($cols[0]) varchar(max) not null, $($cols[1]) varchar(max) not null, factive int not null, $($cols[2]) int not null, fcol1 int not null, fcol2 int not null, fcol3 int not null, fcol4 int not null, fcol5 int not null, fcol6 varchar(max) not null, fcol7 varchar(max) not null, fcol8 varchar(max) not null, fcol9 varchar(max) not null, fcol10 varchar(max) not null)" | Out-Null
    }
    Db "delete from $table where fvoucherindex = 3000; insert into $table (fvoucherindex, $($cols[0]), $($cols[1]), factive, $($cols[2]), fcol1, fcol2, fcol3, fcol4, fcol5, fcol6, fcol7, fcol8, fcol9, fcol10) values (3000, @a, @b, @c, 1, 0, 0, 0, 0, 0, '', '', '', '', '')" @{ '@a' = $first; '@b' = $second; '@c' = $active } | Out-Null
}
function SendForm($token, [hashtable]$fields) { $f = @{ __RequestVerificationToken = $token; layout = $layout }; foreach ($k in $fields.Keys) { $f[$k] = $fields[$k] }; Post "/SalesInvoice/Send/$inv" $f }
function Count([int]$slot) { [int](Scalar "select isnull(faddition$slot, 0) from fl_data where fhid = $inv and ffirstrowflag = 0") }

$pw = NewUser 9251 'Sender' 'Sales Invoice,view;Sales Invoice,edit;Sales Invoice,print;'
$pwView = NewUser 9252 'NoPrintSend' 'Sales Invoice,view;'
try {
    Check 'a sales invoice with a customer and a layout' ($inv -gt 0 -and $party -gt 0 -and $layout -gt 0) "inv $inv party $party layout $layout"
    SetSender 'fl_whatsapp' 'WT-TOKEN' 'WTPHONE' 1
    SetSender 'fl_emailprintsettings' 'wt.sender@example.com' 'wt-secret' 1
    Db "update fl_customermaster set fcountrycode = '91', fmobile = '98765 43210', femail = 'buyer@example.com' where fmasterid = $party" | Out-Null

    UseJar 'sender'; Login 'webtest_sender' $pw | Out-Null
    $page = Get "/SalesInvoice/Details/$inv"
    Check 'Print opens the choose dialog: layout, Printer, WhatsApp, Email' ($page.Content -match 'data-print-choice' -and $page.Content -match 'name="layout"' -and $page.Content -match 'value="printer"' -and $page.Content -match 'value="whatsapp"' -and $page.Content -match 'value="email"')
    Check 'the party''s country code, mobile and email are ready to fill in' ($page.Content -match 'data-cc="91"' -and $page.Content -match 'data-mobile="98765 43210"' -and $page.Content -match 'data-email="buyer@example.com"')
    $edit = Get "/SalesInvoice/Edit/$inv"
    Check 'the edit form has the same dialog' ($edit.Content -match 'data-print-choice' -and $edit.Content -match 'value="whatsapp"')
    $t = Token $page.Content

    # ---- btn_save_Click's checks
    $r = SendForm $t @{ via = 'whatsapp'; countryCode = '91'; mobile = '' }
    Check 'WhatsApp without a mobile: "Please Enter Country Code and Mobile No"' ($r.Content -match 'Please Enter Country Code and Mobile No')
    $r = SendForm $t @{ via = 'email'; email = '' }
    Check 'Email without an address: "Please Enter EmailId"' ($r.Content -match 'Please Enter EmailId')
    $r = Post "/SalesInvoice/Send/$inv" @{ __RequestVerificationToken = $t; layout = 0; via = 'whatsapp'; countryCode = '91'; mobile = '9876543210' }
    Check 'no layout chosen is refused' ($r.Content -match 'Choose a print layout')

    # ---- WhatsApp: the PDF uploaded, then the manishee_invoice template to the number; counted on the voucher
    $before4 = Count 4
    $r = SendForm $t @{ via = 'whatsapp'; countryCode = '+91'; mobile = '98765-43210' }
    $j = $r.Content | ConvertFrom-Json
    Check 'WhatsApp sent' ($j.ok -and $j.message -eq 'WhatsApp Send Successfully' -and $j.whatsApp -eq $before4 + 1) $r.Content
    Check 'WhatsApp count + 1 on every row of the voucher' ([int](Scalar "select count(*) from fl_data where fhid = $inv and isnull(faddition4, 0) <> $($before4 + 1)") -eq 0)
    $log = Get-Content $fakeLog -Raw -ErrorAction SilentlyContinue
    Check 'PDF uploaded to /{phone id}/media with the token' ($log -match '@@ /v23.0/WTPHONE/media auth=Bearer WT-TOKEN' -and $log -match 'application/pdf' -and $log -match '%PDF' -and $log -match 'name=messaging_product')
    $msg = ($log -split '@@ ' | Where-Object { $_ -like '/v23.0/WTPHONE/messages*' } | Select-Object -Last 1)
    $json = if ($msg) { ($msg -split "`n", 2)[1] | ConvertFrom-Json } else { $null }
    Check 'template manishee_invoice to 919876543210 with the PDF, number, amount and company' ($json -and $json.to -eq '919876543210' -and $json.template.name -eq 'manishee_invoice' -and $json.template.language.code -eq 'en_US' `
        -and $json.template.components[0].parameters[0].document.id -eq 'MEDIA123' -and $json.template.components[0].parameters[0].document.filename -like "$($number -replace '[\\/:*?"<>|]', '-')_*.pdf" `
        -and $json.template.components[1].parameters[0].text -eq $number -and $json.template.components[1].parameters[1].text.Length -gt 0 -and $json.template.components[1].parameters[2].text.Length -gt 0) $msg
    $page = Get "/SalesInvoice/Details/$inv"
    Check 'the voucher shows "WhatsApp Print Is"' ($page.Content -match "WhatsApp Print Is: $($before4 + 1)")

    # ---- Email: Gmail unreachable here -> "Send Failed", nothing counted
    $before5 = Count 5
    $r = SendForm $t @{ via = 'email'; email = 'buyer@example.com' }
    $j = $r.Content | ConvertFrom-Json
    Check 'email that cannot be delivered: Send Failed, not counted' (-not $j.ok -and $j.message -match '^Send Failed' -and (Count 5) -eq $before5) $r.Content

    # ---- a sender not active for the type is not offered and is refused
    SetSender 'fl_whatsapp' 'WT-TOKEN' 'WTPHONE' 0
    $page = Get "/SalesInvoice/Details/$inv"
    Check 'WhatsApp inactive: not offered, Email still is' ($page.Content -notmatch 'value="whatsapp"' -and $page.Content -match 'value="email"')
    $r = SendForm $t @{ via = 'whatsapp'; countryCode = '91'; mobile = '9876543210' }
    Check '... and a WhatsApp send is refused' ($r.Content -match 'WhatsApp is not set up')

    # ---- no print right: no button, sending forbidden
    UseJar 'noprint'; Login 'webtest_noprintsend' $pwView | Out-Null
    $page = Get "/SalesInvoice/Details/$inv"
    Check 'without the print right: no Print, sending forbidden' ($page.Content -notmatch 'data-print-choice' -and (Post "/SalesInvoice/Send/$inv" @{ __RequestVerificationToken = (Token $page.Content); layout = $layout; via = 'email'; email = 'a@b.c' }).StatusCode -eq 403)
}
finally {
    foreach ($bid in $counts.Keys) { Db "update fl_data set faddition4 = @a, faddition5 = @b where fbid = $bid" @{ '@a' = $counts[$bid][0]; '@b' = $counts[$bid][1] } | Out-Null }
    Db "update fl_customermaster set fcountrycode = @a, fmobile = @b, femail = @c where fmasterid = $party" @{ '@a' = $contact.fcountrycode; '@b' = $contact.fmobile; '@c' = $contact.femail } | Out-Null
    Db "update fl_header set isprint = $printed where hid = $inv" | Out-Null
    foreach ($t in 'fl_whatsapp', 'fl_emailprintsettings') {
        if (-not (Exists $t)) { continue }
        Db "delete from $t where fvoucherindex = 3000" | Out-Null
        if ($senderRows.ContainsKey($t)) {
            foreach ($row in $senderRows[$t].Rows) {
                $cols = @($senderRows[$t].Columns.ColumnName | Where-Object { $_ -ne 'fId' })
                $p = @{}; foreach ($c in $cols) { $p["@$c"] = $row[$c] }
                Db "set identity_insert $t on; insert into $t (fId, $($cols -join ', ')) values ($($row.fId), $(($cols | ForEach-Object { "@$_" }) -join ', ')); set identity_insert $t off" $p | Out-Null
            }
        }
    }
    if (-not $hadWhatsApp) { Db "drop table dbo.fl_whatsapp" | Out-Null }
    Db $userCleanup | Out-Null
    Stop-Job $fake -ErrorAction SilentlyContinue; Remove-Job $fake -Force -ErrorAction SilentlyContinue
    Get-ChildItem $JarDir -Filter 'jar-*.txt' | Remove-Item
    Remove-Item $fakeLog -ErrorAction SilentlyContinue
}
"`n$pass passed, $fail failed"
