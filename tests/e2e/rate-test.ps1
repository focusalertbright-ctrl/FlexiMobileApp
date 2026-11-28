$ErrorActionPreference = 'Stop'
$base = 'https://localhost:7228'
$pass = 0; $fail = 0
function Check($name, $cond, $resp = $null) {
    if ($cond) { $script:pass++; "PASS  $name"; return }
    $script:fail++; "FAIL  $name"
    if ($resp) {
        $pattern = '(?s)class="(?:text-danger field-validation-error|text-danger small field-validation-error|alert alert-danger validation-summary-errors)"[^>]*>(.*?)</(?:span|div)>'
        foreach ($m in [regex]::Matches($resp.Content, $pattern)) { "        error: " + (($m.Groups[1].Value -replace '<[^>]+>', ' ' -replace '\s+', ' ').Trim()) }
        "        status: $($resp.StatusCode) $($resp.Path)"
    }
}
function Token($html) { if ($html -match 'name="__RequestVerificationToken" type="hidden" value="([^"]+)"') { $Matches[1] } else { throw 'no antiforgery token' } }
function UseJar($name) { $script:jar = Join-Path $PSScriptRoot "jar-$name.txt"; Remove-Item $script:jar -ErrorAction SilentlyContinue }
function Http([string[]]$curlArgs) {
    $out = (& curl.exe -sk -L -c $script:jar -b $script:jar -w "`n@@%{http_code} %{url_effective}" @curlArgs) -join "`n"
    $i = $out.LastIndexOf('@@'); $meta = $out.Substring($i + 2).Split(' ')
    [pscustomobject]@{ Content = $out.Substring(0, $i); StatusCode = [int]$meta[0]; Path = ([Uri]$meta[1]).AbsolutePath }
}
function Get($path) { Http @("$base$path") }
function Post($path, $form) { $a = @("$base$path"); foreach ($k in $form.Keys) { $a += @('--data-urlencode', "$k=$($form[$k])") }; Http $a }
function Db($sql, $params = @{}) {
    $cn = New-Object System.Data.SqlClient.SqlConnection 'Server=.;Database=Manishee00002;Integrated Security=True'; $cn.Open()
    $c = $cn.CreateCommand(); $c.CommandText = $sql
    foreach ($k in $params.Keys) { [void]$c.Parameters.AddWithValue($k, $params[$k]) }
    $a = New-Object System.Data.SqlClient.SqlDataAdapter($c); $t = New-Object System.Data.DataTable; [void]$a.Fill($t); $cn.Close(); ,$t
}
function Scalar($sql) { (Db $sql).Rows[0][0] }
function Login($user, $pw) { for ($try = 1; $try -le 3; $try++) { $r = Get '/Account/Login'; $res = Post '/Account/Login' @{ Company = 'Manishee00002'; UserName = $user; Password = $pw; __RequestVerificationToken = (Token $r.Content) }; if ($res.StatusCode -ne 429) { return $res }; Write-Host "      (login rate limit hit, waiting 61s)"; Start-Sleep -Seconds 61 }; $res }
function NewPw { -join ((48..57) + (65..90) + (97..122) | Get-Random -Count 16 | ForEach-Object { [char]$_ }) }

$day = '2099-01-01'   # no real rate row uses this date; everything on it is test data
$k = (Db @"
select (select top 1 fmasterid from fl_productmaster where fratetype=1 and fIsGrp=0 and fmasterid<>0 order by fmasterid) acct,
       (select top 1 fmasterid from fl_productmaster where fratetype=1 and fIsGrp=0 and fmasterid<>0 order by fmasterid desc) cc,
       (select top 1 fmasterid from fl_productmaster where fratetype=0 and fIsGrp=0 and fmasterid<>0 order by fmasterid) overall,
       (select top 1 Id from flview_productpricebook where Id<>0 order by Id) book,
       (select top 1 mid from flview_accountmaster where GrpChk=0 and mid<>0 order by mid) a1,
       (select top 1 mid from flview_accountmaster where GrpChk=0 and mid<>0 order by mid desc) a2,
       (select top 1 mid from flview_costcentermaster where GrpChk=0 and mid<>0 order by mid) c1,
       (select top 1 Id from flview_taxmaster where Id<>0 order by Id) tax,
       (select top 1 fmasterid from fl_ratemaster where fdate<>'$day' order by fmasterid) foreignRate
"@).Rows[0]
$snapshotSql = "select (select count(*) from fl_ratemaster) r, (select checksum_agg(binary_checksum(*)) from fl_ratemaster) rc, (select checksum_agg(binary_checksum(fmasterid, fratetype)) from fl_productmaster) pc"
$before = Db $snapshotSql
$cleanup = @"
delete from fl_ratemaster where fdate = '$day';
update fl_productmaster set fratetype = 1 where fmasterid = $($k.cc);
delete from fl_logindetails where fuserid between 9081 and 9082;
delete from fl_user where fmasterid between 9081 and 9082;
delete from fl_role where froleid between 9081 and 9082;
"@
Db $cleanup | Out-Null
$pwEdit = NewPw; $pwView = NewPw
Db "insert into fl_role(froleid,frolename,Rights,restricts) values(9081,'WebTest Rate Edit','Product Master,edit;',''),(9082,'WebTest Rate View','',''); insert into fl_user(fmasterid,fname,empid,pass,confirm_password,email,email_password,Mobile,Phone,Block_User,fcostcenter,Photo,Signatures,RoleId,fwarehouse) values(9081,'webtest_rateedit',0,@p1,@p1,'','','','',0,0,0x,0x,9081,0),(9082,'webtest_rateview',0,@p2,@p2,'','','','',0,0,0x,0x,9082,0)" @{ '@p1' = $pwEdit; '@p2' = $pwView } | Out-Null

function SheetForm($product, $rows, $extra = @{}) {
    $t = Token (Get "/ProductMaster/Rates/$product`?book=$($k.book)&date=$day").Content
    $f = [ordered]@{ 'Sheet.PriceBookId' = $k.book; 'Sheet.Date' = $day; 'Sheet.SalesTaxId' = $k.tax; 'Sheet.PurchaseTaxId' = '0'; __RequestVerificationToken = $t }
    foreach ($key in $rows.Keys) { $f[$key] = $rows[$key] }
    foreach ($key in $extra.Keys) { $f[$key] = $extra[$key] }
    $f
}
function RateRows($product, $kind) { Db "select fmasterid, faccountid, fcostcenterid, frate, frate1, frate8, fsalestax, fpricebookid from fl_ratemaster where fprodid=$product and fdate='$day' and faccounttype=$kind order by fmasterid" }

try {
    UseJar 'rateedit'; Login 'webtest_rateedit' $pwEdit | Out-Null
    $acct = $k.acct

    # ---------------- account wise
    $r = Get "/ProductMaster/Rates/$acct`?book=$($k.book)&date=$day"
    Check 'account-wise sheet: type shown, type-to-search account list, 5 blank rows' ($r.Content -match 'Account wise' -and $r.Content -match '<datalist id="accounts-list">' -and ([regex]::Matches($r.Content, 'name="Sheet\.Selling\[\d\]\.PartyText"')).Count -eq 5)
    # All nine columns, as the form posts them (list binding stops at the first missing index).
    $row0 = [ordered]@{ 'Sheet.Selling[0].PartyText' = "Test #$($k.a1)" }
    foreach ($c in 0..8) { $row0["Sheet.Selling[0].Rates[$c]"] = @('10', '11', '', '', '', '', '', '', '18')[$c] }
    $f = SheetForm $acct $row0
    foreach ($kv in ([ordered]@{
        'Sheet.Selling[1].PartyText' = "#$($k.a2)"; 'Sheet.Selling[1].Rates[0]' = '20';
        'Sheet.Buying[0].PartyText' = "#$($k.a1)"; 'Sheet.Buying[0].Rates[0]' = '7' }).GetEnumerator()) { $f[$kv.Key] = $kv.Value }
    $r = Post "/ProductMaster/Rates/$acct" $f
    $sell = RateRows $acct 1; $buy = RateRows $acct 2
    Check 'saved: two selling account rows + one buying row, with price book and tax' ($r.Content -match 'Rates saved' -and $sell.Rows.Count -eq 2 -and $sell.Rows[0].faccountid -eq $k.a1 -and $sell.Rows[0].frate -eq 10 -and $sell.Rows[0].frate8 -eq 18 -and $sell.Rows[0].fsalestax -eq $k.tax -and $sell.Rows[0].fpricebookid -eq $k.book -and $buy.Rows.Count -eq 1 -and $buy.Rows[0].frate -eq 7) $r
    $sid1 = $sell.Rows[0].fmasterid; $sid2 = $sell.Rows[1].fmasterid
    $r = Get "/ProductMaster/Rates/$acct`?book=$($k.book)&date=$day"
    Check 'reload shows saved rows' ($r.Content -match "value=""$sid1""" -and $r.Content -match 'name="Sheet.Selling\[0\].Rates\[0\]" type="number" min="0" step="any" value="10"')

    Check 'same account twice -> Already Selected' ((Post "/ProductMaster/Rates/$acct" (SheetForm $acct @{ 'Sheet.Selling[0].PartyText' = "#$($k.a1)"; 'Sheet.Selling[0].Rates[0]' = '1'; 'Sheet.Selling[1].PartyText' = "#$($k.a1)"; 'Sheet.Selling[1].Rates[0]' = '2' })).Content -match 'Already Selected')
    Check 'rates without an account -> Select Account' ((Post "/ProductMaster/Rates/$acct" (SheetForm $acct @{ 'Sheet.Selling[0].PartyText' = ''; 'Sheet.Selling[0].Rates[0]' = '5' })).Content -match 'Select Account')
    Check 'text that is not a list entry -> Select Account' ((Post "/ProductMaster/Rates/$acct" (SheetForm $acct @{ 'Sheet.Selling[0].PartyText' = 'nobody'; 'Sheet.Selling[0].Rates[0]' = '5' })).Content -match 'Select Account')
    Check 'negative rate rejected' ((Post "/ProductMaster/Rates/$acct" (SheetForm $acct @{ 'Sheet.Selling[0].PartyText' = "#$($k.a1)"; 'Sheet.Selling[0].Rates[0]' = '-1' })).Content -match 'Rates cannot be negative')
    Check 'missing date -> Enter date' ((Post "/ProductMaster/Rates/$acct" (SheetForm $acct @{} @{ 'Sheet.Date' = '' })).Content -match 'Enter date')
    $r = Post "/ProductMaster/Rates/$acct" (SheetForm $acct @{ 'Sheet.Selling[0].MasterId' = $k.foreignRate; 'Sheet.Selling[0].PartyText' = "#$($k.a1)"; 'Sheet.Selling[0].Rates[0]' = '999' })
    Check "another product's rate row id is rejected, nothing changed" ($r.Content -match 'changed or removed by someone else' -and (Scalar "select count(*) from fl_ratemaster where frate=999") -eq 0)

    # Edit row 1 in place, drop row 2 (zeroed and hidden, as on the desktop), keep buying row
    $r = Post "/ProductMaster/Rates/$acct" (SheetForm $acct @{ 'Sheet.Selling[0].MasterId' = $sid1; 'Sheet.Selling[0].PartyText' = "#$($k.a1)"; 'Sheet.Selling[0].Rates[0]' = '12';
        'Sheet.Buying[0].MasterId' = $buy.Rows[0].fmasterid; 'Sheet.Buying[0].PartyText' = "#$($k.a1)"; 'Sheet.Buying[0].Rates[0]' = '7' })
    $sell = RateRows $acct 1
    Check 'edited row updated in place; dropped row zeroed (not deleted)' ($r.Content -match 'Rates saved' -and $sell.Rows.Count -eq 2 -and ($sell.Rows | Where-Object { $_.fmasterid -eq $sid1 }).frate -eq 12 -and ($sell.Rows | Where-Object { $_.fmasterid -eq $sid2 }).frate -eq 0) $r
    Check 'zeroed row hidden on reload' ((Get "/ProductMaster/Rates/$acct`?book=$($k.book)&date=$day").Content -notmatch "value=""$sid2""")

    # ---------------- cost center wise
    Db "update fl_productmaster set fratetype = 2 where fmasterid = $($k.cc)" | Out-Null
    $r = Get "/ProductMaster/Rates/$($k.cc)`?book=$($k.book)&date=$day"
    Check 'cost-center-wise sheet uses a cost center dropdown' ($r.Content -match 'Cost center wise' -and $r.Content -match 'name="Sheet.Selling\[0\].PartyId"')
    $r = Post "/ProductMaster/Rates/$($k.cc)" (SheetForm $k.cc @{ 'Sheet.Selling[0].PartyId' = $k.c1; 'Sheet.Selling[0].Rates[0]' = '33' })
    $cc = RateRows $k.cc 1
    Check 'cost center rate saved with fcostcenterid, no account' ($r.Content -match 'Rates saved' -and $cc.Rows.Count -eq 1 -and $cc.Rows[0].fcostcenterid -eq $k.c1 -and $cc.Rows[0].faccountid -eq 0 -and $cc.Rows[0].frate -eq 33) $r

    # ---------------- overall
    $ov = $k.overall
    $r = Get "/ProductMaster/Rates/$ov`?book=$($k.book)&date=$day"
    Check 'overall sheet: one row per grid, no party column' ($r.Content -match 'Overall' -and ([regex]::Matches($r.Content, 'name="Sheet\.Selling\[\d\]\.Rates\[0\]"')).Count -eq 1 -and $r.Content -notmatch 'PartyText|PartyId')
    $r = Post "/ProductMaster/Rates/$ov" (SheetForm $ov @{ 'Sheet.Selling[0].Rates[0]' = '44'; 'Sheet.Selling[1].Rates[0]' = '55'; 'Sheet.Buying[0].Rates[0]' = '40' })
    $o = RateRows $ov 1
    Check 'overall: single row saved (extra rows ignored as on the desktop)' ($r.Content -match 'Rates saved' -and $o.Rows.Count -eq 1 -and $o.Rows[0].frate -eq 44 -and $o.Rows[0].faccountid -eq 0 -and $o.Rows[0].fcostcenterid -eq 0 -and (RateRows $ov 2).Rows.Count -eq 1) $r
    Check 'product edit form links to the Rate Master' ((Get "/ProductMaster/Edit/$ov").Content -match "/ProductMaster/Rates/$ov")

    # ---------------- rights
    UseJar 'rateview'; Login 'webtest_rateview' $pwView | Out-Null
    $r = Get "/ProductMaster/Rates/$ov`?book=$($k.book)&date=$day"
    Check 'view-only user sees rates without a Save button' ($r.Content -match 'name="Sheet.Selling\[0\].Rates\[0\]" type="number" min="0" step="any" value="44"' -and $r.Content -notmatch 'Save Rates')
    $r = Post "/ProductMaster/Rates/$ov" (SheetForm $ov @{ 'Sheet.Selling[0].MasterId' = $o.Rows[0].fmasterid; 'Sheet.Selling[0].Rates[0]' = '1' })
    Check 'view-only user cannot save (server-side)' ($r.Content -match 'rights to edit' -and (Scalar "select frate from fl_ratemaster where fmasterid=$($o.Rows[0].fmasterid)") -eq 44)
}
finally {
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'fl_ratemaster and product rate types identical after cleanup' $same
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
