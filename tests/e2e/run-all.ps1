# Runs every end-to-end suite against a running Manishee.Web (https://localhost:7228) and the local
# Demo Company database (Manishee00002). Each suite creates its own WebTest* users/rows and removes them,
# then checks that the tables it touched are byte-identical to before (counts + checksums).
param([switch]$SkipAuth)  # auth-test.ps1 waits ~2 minutes for the rights cache to expire

$ErrorActionPreference = 'Stop'
# Regenerate the derived suites from costcenter-test.ps1
& (Join-Path $PSScriptRoot 'make-warehouse-test.ps1') | Out-Null
& (Join-Path $PSScriptRoot 'make-shipto-test.ps1') | Out-Null
& (Join-Path $PSScriptRoot 'make-account-test.ps1') | Out-Null
& (Join-Path $PSScriptRoot 'make-product-test.ps1') | Out-Null

$suites = 'masters-test', 'new-masters-test', 'costcenter-test', 'warehouse-test', 'shipto-test', 'account-test', 'product-test', 'rate-test', 'role-test', 'users-test', 'sales-invoice-view-test', 'sales-invoice-save-test', 'purchase-bill-view-test', 'purchase-bill-save-test', 'sales-return-save-test', 'purchase-return-save-test', 'receipt-save-test', 'payment-save-test', 'journal-save-test', 'journal-billwise-test', 'print-test', 'dashboard-test', 'numbering-test', 'shipto-voucher-test', 'custom-fields-test', 'attachment-test', 'footer-test', 'footer-roundoff-test', 'edoc-test', 'report-test', 'tree-settings-test', 'master-popup-test'
if (-not $SkipAuth) { $suites = @('auth-test') + $suites }

$failed = 0
foreach ($suite in $suites) {
    "== $suite"
    try {
        $out = & (Join-Path $PSScriptRoot "$suite.ps1")
        $out | Where-Object { $_ -match '^FAIL|error:|status:|changed:' }
        $summary = $out | Where-Object { $_ -match 'passed, \d+ failed' } | Select-Object -Last 1
        $summary
        if ($summary -notmatch ', 0 failed') { $failed++ }
    }
    catch {
        "EXCEPTION: $($_.Exception.Message) (line $($_.InvocationInfo.ScriptLineNumber))"
        $failed++
    }
}
if ($failed -gt 0) { "`n$failed suite(s) failed"; exit 1 }
"`nAll suites passed"
