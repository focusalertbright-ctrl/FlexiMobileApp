# E_Way Bill tab › Distance (KM) filled from the PIN codes (/SalesInvoice/Distance): the company's PIN to the customer's,
# the ship to's (Bill to Shipto) or the typed despatch pin (Bill From Ship From), by road through OpenStreetMap
# (Nominatim + OSRM - needs internet). Rights as the form's (add or edit). Nothing is written.
$V = @{ Vind = 3000; Route = '/SalesInvoice'; Users = 9291..9292 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')

$before = Db $snapshotSql
Db $cleanup | Out-Null
$pw = @{}
$pw[9291] = NewUser 9291 'DistanceAdd' 'Sales Invoice,view;Sales Invoice,add;'
$pw[9292] = NewUser 9292 'DistanceView' 'Sales Invoice,view;'
$companyPin = ([string](Scalar "select top 1 cast(fpin as nvarchar(20)) from fl_companydetails")).Trim()
$customer = (Db "select top 1 fmasterid, cast(fpincode as nvarchar(20)) pin from fl_customermaster where len(ltrim(rtrim(cast(fpincode as nvarchar(20))))) = 6 and ltrim(rtrim(cast(fpincode as nvarchar(20)))) <> '$companyPin' order by fmasterid").Rows[0]
$noPin = [int](Scalar "select top 1 fmasterid from fl_customermaster where isnull(ltrim(rtrim(cast(fpincode as nvarchar(20)))), '') = '' and fmasterid > 0 order by fmasterid")

function Json($path) { $r = Get $path; if ($r.StatusCode -eq 200) { $r.Content | ConvertFrom-Json } else { [pscustomobject]@{ status = $r.StatusCode } } }

try {
    UseJar 'add'; Login 'webtest_distanceadd' $pw[9291] | Out-Null
    $page = (Get '/SalesInvoice/Create').Content
    Check 'form: Distance (KM) box with the lookup address and its note' ($page -match 'id="edoc-Distance"[^>]*data-distance-url="/SalesInvoice/Distance"' -and $page -match 'id="edoc-distance-note"')

    $d = Json "/SalesInvoice/Distance?party=$($customer.fmasterid)&shipTo=0&transactionType=1"
    Check "company $companyPin to the customer's $($customer.pin.Trim()): a road distance in whole km" ($d.km -ge 1 -and $d.km -eq [math]::Round($d.km) -and $d.from -eq $companyPin -and $d.to -eq $customer.pin.Trim()) ($d | ConvertTo-Json -Compress)
    $again = Json "/SalesInvoice/Distance?party=$($customer.fmasterid)&shipTo=0&transactionType=1"
    Check 'asked again: the same distance (kept in memory)' ($again.km -eq $d.km)

    $t = Json "/SalesInvoice/Distance?party=$($customer.fmasterid)&shipTo=0&transactionType=3&despatchPin=$companyPin"
    Check 'Bill From Ship From: to the typed despatch pin (same PIN: at least 1 km)' ($t.km -ge 1 -and $t.to -eq $companyPin) ($t | ConvertTo-Json -Compress)
    $t = Json "/SalesInvoice/Distance?party=$($customer.fmasterid)&shipTo=0&transactionType=3&despatchPin=12"
    Check 'Bill From Ship From with a bad despatch pin: "The despatch PIN code is missing"' ($t.error -match 'despatch PIN code is missing') ($t | ConvertTo-Json -Compress)
    $t = Json "/SalesInvoice/Distance?party=$($customer.fmasterid)&shipTo=0&transactionType=2"
    Check 'Bill to Shipto without a ship to: "The ship to PIN code is missing"' ($t.error -match 'ship to PIN code is missing') ($t | ConvertTo-Json -Compress)
    $t = Json "/SalesInvoice/Distance?party=$noPin&shipTo=0&transactionType=1"
    Check 'a customer without a PIN code: "The customer PIN code is missing: type the distance."' ($t.error -match 'customer PIN code is missing: type the distance') ($t | ConvertTo-Json -Compress)

    UseJar 'view'; Login 'webtest_distanceview' $pw[9292] | Out-Null
    Check 'view only (no add / edit): refused' ((Get "/SalesInvoice/Distance?party=$($customer.fmasterid)").StatusCode -eq 403)
}
finally {
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'voucher and user tables identical after cleanup' $same
    Remove-Item (Join-Path $JarDir 'jar-add.txt'), (Join-Path $JarDir 'jar-view.txt') -ErrorAction SilentlyContinue
}
"`n$pass passed, $fail failed"
