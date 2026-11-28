# Generates account-test.ps1 from shipto-test.ps1 (itself generated from costcenter-test.ps1):
# same framework checks + account rules, against the real chart of accounts in fl_customermaster.
& (Join-Path $PSScriptRoot 'make-shipto-test.ps1') | Out-Null
$src = [IO.File]::ReadAllText((Join-Path $PSScriptRoot 'shipto-test.ps1'), [Text.Encoding]::UTF8)

$extraChecks = @'
    Check 'forged cost center id -> Select Cost Center' ((TryCreate @{ 'Input.CostCenterId' = '99999999' }).Content -match 'Select Cost Center')
    Check 'expense account under a balance-sheet group -> Group Type Mismatch' ((TryCreate @{ 'Input.AccountTypeId' = '14' }).Content -match 'Group Type Mismatch Cannot be Added')
    Check 'invalid email -> Invalid Email' ((TryCreate @{ 'Input.Email' = 'not-an-email' }).Content -match 'Invalid Email')
    function Selected($html, $id) { [regex]::Match([regex]::Match($html, "(?s)<select id=`"$id`".*?</select>").Value, '<option value="(\d+)" selected="selected"').Groups[1].Value }
    $nd = (Get '/AccountMaster/Create?parent=18').Content
    $debtorType = Scalar "select fAccounType from fl_customermaster where fmasterid=18"
    Check "new account under Sundry Debtors: its account type ($debtorType), Normal Tax Payer, B2B" ((Selected $nd 'Input_AccountTypeId') -eq "$debtorType" -and (Selected $nd 'Input_TaxpayerId') -eq '1' -and (Selected $nd 'Input_BusinessTypeId') -eq '1')
    $bar = [regex]::Match($nd, '(?s)<div class="voucher-titlebar.*?</div>\s*</div>').Value
    Check 'Save / Cancel in the title bar (submitting the form), none at the bottom' ($bar -match '<button type="submit" form="tree-form" class="btn btn-primary">Save</button>' -and $bar -match '>Cancel</a>' -and [regex]::Match($nd, '(?s)<form id="tree-form".*?</form>').Value -notmatch 'type="submit"' -and $nd -match '<form id="tree-form"')
    $creditorType = Scalar "select fAccounType from fl_customermaster where fmasterid=9"
    Check "new account under Sundry Creditors: its account type ($creditorType)" ((Selected (Get '/AccountMaster/Create?parent=9').Content 'Input_AccountTypeId') -eq "$creditorType")
    Check 'new group: the parent group''s account type' ((Selected (Get '/AccountMaster/Create?parent=24&group=true').Content 'Input_AccountTypeId') -eq "$(Scalar "select fAccounType from fl_customermaster where fmasterid=24")")
    Check 'new account form carries each group''s type for the group box (and the taxpayer -> business rule)' ($nd -match "id=`"group-account-types`">\{[^<]*`"18`":$debtorType" -and $nd -match 'Input_TaxpayerId')
    $debtors = Scalar "select count(*) from fl_customermaster where fgrpid=18"
    $r = Get '/AccountMaster?group=18'
    $pages = [Math]::Ceiling($debtors / 20)
    Check "Sundry Debtors ($debtors accounts) is paged 20 at a time" ($r.Content -match "1-20 of $debtors" -and $r.Content -match "Page 1 of $pages" -and ([regex]::Matches($r.Content, '<tr class=')).Count -eq 20)
    Check 'Previous disabled on page 1, Next goes to page 2 with the same rows per page' ($r.Content -match 'page-item disabled">\s*<a class="page-link"[^>]*>Previous' -and $r.Content -match 'href="/AccountMaster\?group=18&amp;field=Name&amp;size=20&amp;page=2">Next')
    $p2 = (Get '/AccountMaster?group=18&size=20&page=2').Content
    Check 'page 2: rows 21-40, Previous back to page 1' ($p2 -match "21-40 of $debtors" -and $p2 -match 'size=20&amp;page=1">Previous')
    Check "First / Last: disabled First on page 1, Last goes to page $pages" ($r.Content -match 'page-item disabled">\s*<a class="page-link"[^>]*page=1">First' -and $r.Content -match "size=20&amp;page=$pages`">Last" -and $p2 -match 'page-item ">\s*<a class="page-link"[^>]*page=1">First')
    $pl = (Get "/AccountMaster?group=18&size=20&page=$pages").Content
    $lastFirst = ($pages - 1) * 20 + 1
    Check "last page: rows $lastFirst-$debtors, Next and Last disabled" ($pl -match "$lastFirst-$debtors of $debtors" -and $pl -match 'page-item disabled">\s*<a class="page-link"[^>]*>Next' -and $pl -match 'page-item disabled">\s*<a class="page-link"[^>]*>Last')
    Check 'rows per page offered: 20 / 50 / 100' ($r.Content -match 'id="page-size"' -and $r.Content -match '<option value="20" selected="selected">20</option>' -and $r.Content -match '<option value="50">50</option>' -and $r.Content -match '<option value="100">100</option>')
    $r100 = (Get '/AccountMaster?group=18&size=100').Content
    $last = [Math]::Ceiling($debtors / 100)
    Check '100 rows per page: 1-100, and Next keeps size=100' ($r100 -match "1-100 of $debtors" -and ([regex]::Matches($r100, '<tr class=')).Count -eq 100 -and $r100 -match 'size=100&amp;page=2">Next')
    Check 'last page reachable' ((Get "/AccountMaster?group=18&size=100&page=$last").Content -match "Page $last of $last")
    Check 'a page past the end shows the last page' ((Get "/AccountMaster?group=18&size=100&page=9999").Content -match "Page $last of $last")
    Check 'an unknown rows-per-page value falls back to 20' ((Get '/AccountMaster?group=18&size=7').Content -match "1-20 of $debtors")
'@

$pairs = [ordered]@{
    # frm_account_master (2026) no longer checks the Bank / Cash group; Ship To still does.
    "Check 'bank account outside a bank group -> Select Bank Account Group' ((TryCreate @{ 'Input.AccountTypeId' = '4' }).Content -match 'Select Bank Account Group')" = "`$r = TryCreate @{ 'Input.AccountTypeId' = '4'; 'Input.PaymentTermsId' = '99999999' }`r`n    Check 'bank account outside a bank group -> no Bank group check (stops at the later payment-terms rule)' (`$r.Content -notmatch 'Select Bank Account Group' -and `$r.Content -match 'Select Payment Terms') `$r"
    "Check 'forged customer id -> Select Customer' ((TryCreate @{ 'Input.CustomerId' = '99999999' }).Content -match 'Select Customer')" = $extraChecks
    "order by mid) cust`"" = "order by mid) cust, (select top 1 mid from flview_costcentermaster where GrpChk=0 and mid<>0 order by mid) cc, (select top 1 mid from flview_shiptomaster where GrpChk=0 and mid<>0 order by mid) st`""
    "'Input.CustomerId' = `$lk.cust;" = "'Input.CustomerId' = `$lk.cust; 'Input.CostCenterId' = `$lk.cc; 'Input.ShipToId' = `$lk.st;"
    "-and `$st.fcustid -eq `$lk.cust" = "-and `$st.fcostcenter -eq `$lk.cc -and `$st.fshipto -eq `$lk.st"
    "-match 'All' -and `$r.Content -match '<td>\s*Testing\s*</td>'" = "-match 'CONTROL ACCOUNT' -and `$r.Content -match 'Profit / Loss'"
    "`$g.fGtype -eq -1" = "`$g.fGtype -eq 3"
    "fl_shipTomastersettings" = "fl_customermastersettings"
    "fl_shiptomastercustom" = "fl_customermastercustom"
    "fl_shiptomasterAttach" = "fl_customermasterAttach"
    "fl_shiptoheader" = "fl_customerheader"
    "fl_shiptomaster" = "fl_customermaster"
    "/ShipTo" = "/AccountMaster"
    "Shipto Master" = "Account Master"
    "New Ship To" = "New Account"
    "fshipto = `$rid" = "fdebitacc = `$rid"
    "9051" = "9061"
    "9052" = "9062"
    "webtest_st" = "webtest_ac"
    "WebTest ST" = "WebTest AC"
    "900000005" = "900000006"
}
foreach ($k in $pairs.Keys) {
    if (-not $src.Contains($k)) { throw "pattern not found: $($k.Substring(0, [Math]::Min(70, $k.Length)))" }
    $src = $src.Replace($k, $pairs[$k])
}
# The flview_shiptomaster lookup above must keep its name after the table rename.
$src = $src.Replace('from flview_customermaster where GrpChk', 'from flview_shiptomaster where GrpChk')
[IO.File]::WriteAllText((Join-Path $PSScriptRoot 'account-test.ps1'), $src, (New-Object Text.UTF8Encoding $true))
"generated account-test.ps1"
