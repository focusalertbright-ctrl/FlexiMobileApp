$src = [IO.File]::ReadAllText((Join-Path $PSScriptRoot 'costcenter-test.ps1'), [Text.Encoding]::UTF8)
$pairs = [ordered]@{
    # Cost-Center-only assertions
    " -and `$r.Content -match '<td>\s*1\s*</td>')" = ")"
    "(Scalar `"select fseqid from fl_costcentermaster where fmasterid=2`") -eq `$oldSeq2 + 1" = "`$true"
    "`$oldSeq2 = Scalar `"select fseqid from fl_costcentermaster where fmasterid=2`"" = ""
    " -and `$rec.fbudget -eq 1234.5" = ""
    " -and `$rec.fbudget -eq 99" = ""
    # names
    "All Costcenter Master" = "All Warehouse"
    "fl_costcentermastersettings" = "fl_warehousemastersettings"
    "fl_costcentermastercustom" = "fl_warehousemastercustom"
    "fl_costcentermasterAttach" = "fl_warehousemasterAttach"
    "fl_costcenterheader" = "fl_warehouseheader"
    "fl_costcentermaster" = "fl_warehouse"
    "/CostCenter" = "/Warehouse"
    "Costcenter Master" = "Warehouse Master"
    "New Cost Center" = "New Warehouse"
    "fcostcenter = `$rid" = "fwarehouse = `$rid"
    "9031" = "9041"
    "9032" = "9042"
    "webtest_cc" = "webtest_wh"
    "WebTest CC" = "WebTest WH"
    "900000003" = "900000004"
}
foreach ($k in $pairs.Keys) {
    if (-not $src.Contains($k)) { throw "pattern not found: $k" }
    $src = $src.Replace($k, $pairs[$k])
}
[IO.File]::WriteAllText((Join-Path $PSScriptRoot 'warehouse-test.ps1'), $src, (New-Object Text.UTF8Encoding $true))
"generated warehouse-test.ps1"
