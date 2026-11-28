# Company › New Company and Restore on the web (frm_companydetails compflg 1, frm_restore):
# - New Company makes the next ManisheeNNNNN database, runs only the desktop's TableScript.xml (NewCompany:TableScript) in it,
#   saves the company row and its financial year; its checks (duplicate, name, address) come first.
# - Restore takes an uploaded .bak / Backup's .zip, restores it as the next database; a company whose name exists is
#   refused and its database removed.
# Every database this suite creates is dropped afterwards (with its files); the suite's users are removed.
$V = @{ Vind = 3000; Route = '/SalesInvoice'; Users = 9281..9282 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')
Add-Type -AssemblyName System.IO.Compression.FileSystem

function Master($sql, $params = @{}) {
    $cn = New-Object System.Data.SqlClient.SqlConnection 'Server=.;Database=master;Integrated Security=True'; $cn.Open()
    $c = $cn.CreateCommand(); $c.CommandText = $sql; $c.CommandTimeout = 600
    foreach ($k in $params.Keys) { [void]$c.Parameters.AddWithValue($k, $params[$k]) }
    $a = New-Object System.Data.SqlClient.SqlDataAdapter($c); $t = New-Object System.Data.DataTable; [void]$a.Fill($t); $cn.Close(); ,$t
}
function InDb($db, $sql) {
    $cn = New-Object System.Data.SqlClient.SqlConnection "Server=.;Database=$db;Integrated Security=True"; $cn.Open()
    $c = $cn.CreateCommand(); $c.CommandText = $sql; $c.CommandTimeout = 120
    $a = New-Object System.Data.SqlClient.SqlDataAdapter($c); $t = New-Object System.Data.DataTable; [void]$a.Fill($t); $cn.Close(); ,$t
}
function Feedback($resp) { [regex]::Matches($resp.Content, 'invalid-feedback">([^<]*)<') | ForEach-Object { $_.Groups[1].Value } }
function Databases { @((Master "select name from sys.databases where name like 'Manishee[0-9][0-9][0-9][0-9][0-9]' order by name").Rows | ForEach-Object { $_.name }) }
function Drop($db) {
    [System.Data.SqlClient.SqlConnection]::ClearAllPools()
    Master "if db_id('$db') is not null begin alter database [$db] set single_user with rollback immediate; drop database [$db]; end" | Out-Null
}
function Next($names) { 'Manishee' + ([int](@($names | ForEach-Object { [int]$_.Substring(8) }) + 0 | Measure-Object -Maximum).Maximum + 1).ToString('D5') }
function Upload($file) {
    $t = Token (Get '/Restore').Content
    $out = & curl.exe -sk -c $script:jar -b $script:jar -w "`n@@%{http_code}" -F "__RequestVerificationToken=$t" -F "backup=@$file" "$base/Restore/Create"
    $out = $out -join "`n"; $i = $out.LastIndexOf('@@')
    [pscustomobject]@{ StatusCode = [int]$out.Substring($i + 2); Content = $out.Substring(0, $i) }
}

$before = Databases
$work = Join-Path ([IO.Path]::GetTempPath()) "manishee-newco-test-$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory $work | Out-Null
$stamp = Get-Date -Format 'HHmmss'
$coName = "WebTest Co $stamp"

try {
    Db $cleanup | Out-Null
    $pwAdmin = NewUser 9281 'NewCo' 'New Company,view;Restore,view;'
    $pwNone = NewUser 9282 'NoNewCo' 'Sales Invoice,view;'
    UseJar 'newco'; $login = Login 'webtest_newco' $pwAdmin
    Check 'signed in with the New Company / Restore rights' ($login.Path -ne '/Account/Login')

    $homePage = Get '/'
    Check 'the Company menu offers New Company and Restore' ($homePage.Content -match 'href="/NewCompany"' -and $homePage.Content -match 'href="/Restore"')
    $expected = Next $before
    $page = Get '/NewCompany'
    Check "New Company proposes the next database ($expected), not editable" ($page.StatusCode -eq 200 -and $page.Content -match "id=`"nc-database`" value=`"$expected`"[^>]*readonly") $page.StatusCode

    # btn_save_Click's checks: name, address; a duplicate of an existing company (Manishee00002's name).
    $existing = [string](Scalar "select top 1 fname from fl_companydetails order by fmasterid")
    $t = Token $page.Content
    $r = Post '/NewCompany' @{ 'Input.Name' = ''; 'Input.Address' = 'X'; 'Input.Start' = '2026-04-01'; __RequestVerificationToken = $t }
    Check 'empty name: "Enter Company Name", nothing created' ((Feedback $r) -match 'Enter Company Name' -and (Databases).Count -eq $before.Count) (Feedback $r)
    $r = Post '/NewCompany' @{ 'Input.Name' = $coName; 'Input.Address' = ''; 'Input.Start' = '2026-04-01'; __RequestVerificationToken = $t }
    Check 'empty address: "Enter Address", nothing created' ((Feedback $r) -match 'Enter Address' -and (Databases).Count -eq $before.Count) (Feedback $r)
    $r = Post '/NewCompany' @{ 'Input.Name' = $existing.ToUpperInvariant(); 'Input.Address' = 'X'; 'Input.Start' = '2026-04-01'; __RequestVerificationToken = $t }
    Check 'an existing company name (any case): "Duplicate Company Found"' ((Feedback $r) -match 'Duplicate Company Found' -and (Databases).Count -eq $before.Count) (Feedback $r)

    $r = Post '/NewCompany' @{ 'Input.Name' = $coName; 'Input.Address' = "1 Test Street`nChennai"; 'Input.Start' = '2025-04-01'; __RequestVerificationToken = $t }
    Check 'Create: "Created Sucessfully" with the new database' ($r.Content -match 'Created Sucessfully' -and $r.Content -match $expected) (Errors $r)
    $created = (Databases) | Where-Object { $before -notcontains $_ }
    Check "the database $expected was created" (@($created).Count -eq 1 -and $created -eq $expected) $created

    if ($created -eq $expected) {
        $tables = [int](InDb $expected "select count(*) from sys.tables").Rows[0][0]
        $procs = [int](InDb $expected "select count(*) from sys.procedures").Rows[0][0]
        Check "the table script ran (tables $tables, procedures $procs)" ($tables -gt 100 -and $procs -gt 20)
        $co = (InDb $expected "select fmasterid, fname, fcode, fcompanyaddress, fstatus, datalength(flogo) logo from fl_companydetails").Rows
        Check 'one company row: the name, address, code "1", active, with the logo' ($co.Count -eq 1 -and $co[0].fname -eq $coName -and $co[0].fcompanyaddress -match 'Test Street' -and $co[0].fcode -eq '1' -and $co[0].fstatus -eq 1 -and $co[0].logo -gt 0) ($co | Format-List | Out-String)
        $fy = (InDb $expected "select fname, fcode, fstdate, fenddt from fl_finacialyear where fmasterid <> 0").Rows
        Check 'its financial year: (01/04/2025) - (31/03/2026), code 2025' ($fy.Count -eq 1 -and $fy[0].fname -eq '(01/04/2025) - (31/03/2026)' -and $fy[0].fcode -eq '2025' -and $fy[0].fenddt -eq [datetime]'2026-03-31') ($fy | Format-List | Out-String)
        $admin = (InDb $expected "select fname from fl_user where fmasterid = 1").Rows
        Check 'the script made the Administrator' ($admin.Count -eq 1 -and $admin[0].fname -eq 'Administrator')
        $prints = [int](InDb $expected "select count(*) from fl_printsettings").Rows[0][0]
        $desktopPrints = 1 + @(([xml](Get-Content 'D:\MyManisheeDesktop\Manishee\Report.xml' -Raw)).SelectNodes('//comment()')).Count
        Check "Report.xml's print designs were loaded ($prints rows, script row + $($desktopPrints - 1) designs)" ($prints -eq $desktopPrints)
        $license = [int](InDb 'TFlxy' "select count(*) from sys.tables where name = 'fl_licensedetails'").Rows[0][0]
        Check 'the TFlxy license database and its table exist' ($license -eq 1)
        $ffyear = [int](InDb $expected "select ffyear from fl_companydetails").Rows[0][0]
        Check 'no financial year assigned yet (ffyear 0), as the desktop leaves it' ($ffyear -eq 0)
        $mdf = (InDb $expected "select physical_name from sys.database_files where type = 0").Rows[0].physical_name
        Check 'its files are in NewCompany:DatabaseDirectory' ($mdf -eq "D:\MyManisheeDesktop\Manishee\Database\$expected.mdf") $mdf

        $loginPage = & curl.exe -sk "$base/Account/Login"
        Check 'the new company is offered at login' (($loginPage -join "`n") -match [regex]::Escape($coName))
        $r = Post '/NewCompany' @{ 'Input.Name' = $coName.ToLowerInvariant(); 'Input.Address' = 'X'; 'Input.Start' = '2026-04-01'; __RequestVerificationToken = (Token (Get '/NewCompany').Content) }
        Check 'the same name again: "Duplicate Company Found"' ((Feedback $r) -match 'Duplicate Company Found')

        # frm_login on the new company: no financial year assigned, so Edit Company opens (and nothing else), and the
        # login comes back once it is updated.
        UseJar 'newco-first'
        $first = Post '/Account/Login' @{ Company = $expected; UserName = 'Administrator'; Password = 'tera'; __RequestVerificationToken = (Token (Get '/Account/Login').Content) }
        Check 'first login to the new company opens Edit Company, with the setup notice' ($first.Path -eq '/EditCompany' -and $first.Content -match 'no financial year assigned yet') "$($first.StatusCode) $($first.Path) $(Errors $first)"
        Check '... with no menus and no year button' ($first.Content -notmatch 'class="dropdown-item[^"]*" href="/' -and $first.Content -notmatch 'header-fy')
        $other = Get '/SalesInvoice'
        Check 'any other screen leads back to Edit Company' ($other.Path -eq '/EditCompany') $other.Path
        $loginRows = [int](InDb $expected "select count(*) from fl_logindetails").Rows[0][0]
        Check 'no login recorded for the setup sign-in' ($loginRows -eq 0)
        # Fill the form as a user would: its own values, the first option of each list, the desktop's required fields.
        $form = @{ __RequestVerificationToken = (Token $first.Content) }
        foreach ($m in [regex]::Matches($first.Content, '(?s)<select[^>]*name="(Input\.\w+)"[^>]*>(.*?)</select>')) {
            $opt = [regex]::Matches($m.Groups[2].Value, 'value="([1-9]\d*)"') | Select-Object -First 1
            if ($opt) { $form[$m.Groups[1].Value] = $opt.Groups[1].Value }
        }
        $year = [int](InDb $expected "select fmasterid from fl_finacialyear where fmasterid <> 0").Rows[0][0]
        $form['Input.FinanceTagId'] = "$year"
        $form['Input.Name'] = $coName; $form['Input.Code'] = 'WTC'; $form['Input.Address'] = '1 Test Street'; $form['Input.Pin'] = '600001'
        $form['Input.Gstin'] = '33ABCDE1234F1Z5'; $form['Input.GstDate'] = '2025-04-01'; $form['Input.Turnover'] = '100000'; $form['Input.Pan'] = 'ABCDE1234F'
        $form['Input.Email'] = 'webtest@example.com'; $form['Input.CountryCode'] = '+91'; $form['Input.Mobile'] = '9876543210'; $form['Input.Active'] = 'true'
        $saved = Post '/EditCompany' $form
        Check 'Update: "Updated Sucessfully", signed out, back at the login' ($saved.Path -eq '/Account/Login' -and $saved.Content -match 'Updated Sucessfully') "$($saved.Path) $((Feedback $saved) -join '; ') $(Errors $saved)"
        Check 'the company now has its financial year (ffyear)' ([int](InDb $expected "select ffyear from fl_companydetails").Rows[0][0] -eq $year)
        $again = Post '/Account/Login' @{ Company = $expected; UserName = 'Administrator'; Password = 'tera'; __RequestVerificationToken = (Token (Get '/Account/Login').Content) }
        Check 'login again: the main screen, with the menus and the financial year' ($again.Path -eq '/' -and $again.Content -match 'class="dropdown-item[^"]*" href="/' -and $again.Content -match '\(01/04/2025\) - \(31/03/2026\)') "$($again.Path) $(Errors $again)"
        SetJar 'newco'

        # Restore: a backup of the new company. While its name exists the restore is refused and the database removed.
        $bak = Join-Path $work 'newco.bak'
        Master "backup database [$expected] to disk = @p with init" @{ '@p' = $bak } | Out-Null
        $zip = Join-Path $work 'newco.zip'
        $za = [IO.Compression.ZipFile]::Open($zip, 'Create')
        [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($za, $bak, "WebTestCo_$stamp.bak")
        [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($za, $bak, "WebTestCo_TFlxy_$stamp.bak")
        $za.Dispose()
        $nextRestore = Next (Databases)
        $rp = Get '/Restore'
        Check "Restore proposes the next database ($nextRestore)" ($rp.StatusCode -eq 200 -and $rp.Content -match "value=`"$nextRestore`"") $rp.StatusCode
        $r = Upload $bak
        Check 'restoring a company whose name exists: refused' ($r.StatusCode -eq 409 -and $r.Content -match 'Aleady Exists cannot be restored') $r.Content
        Check '... and its database removed' (@(Databases).Count -eq @($before).Count + 1)

        # Renamed, the original name is free: the .zip (Backup's download) restores, the TFlxy entry is skipped.
        InDb $expected "update fl_companydetails set fname = fname + ' (old)'" | Out-Null
        $r = Upload $zip
        Check 'Restore of Backup''s .zip: "Restored Sucessfully"' ($r.StatusCode -eq 200 -and $r.Content -match 'Restored Sucessfully' -and $r.Content -match $nextRestore) $r.Content
        if (@(Databases) -contains $nextRestore) {
            $rn = (InDb $nextRestore "select fname from fl_companydetails").Rows[0].fname
            Check 'the restored company carries its name' ($rn -eq $coName) $rn
            $files = @((InDb $nextRestore "select physical_name from sys.database_files order by type").Rows | ForEach-Object { $_.physical_name })
            Check 'its files: <db>.mdf and <db>_lg.ldf in the database folder' ($files[0] -eq "D:\MyManisheeDesktop\Manishee\Database\$nextRestore.mdf" -and $files[1] -eq "D:\MyManisheeDesktop\Manishee\Database\$($nextRestore)_lg.ldf") $files
        }
        $junk = Join-Path $work 'junk.bak'; [IO.File]::WriteAllText($junk, 'not a backup')
        $count = @(Databases).Count
        $r = Upload $junk
        Check 'a file that is not a backup: "Restored Failed", nothing left' ($r.StatusCode -eq 409 -and $r.Content -match 'Restored Failed' -and @(Databases).Count -eq $count) $r.Content
        $txt = Join-Path $work 'notes.txt'; [IO.File]::WriteAllText($txt, 'x')
        $r = Upload $txt
        Check 'a file that is not .bak / .zip is refused' ($r.StatusCode -eq 409 -and $r.Content -match 'Select a backup file') $r.Content
    }

    UseJar 'nonewco'; Login 'webtest_nonewco' $pwNone | Out-Null
    $a = Get '/NewCompany'; $b = Get '/Restore'
    Check 'without the rights both screens are refused' (($a.StatusCode -eq 403 -or $a.Path -match 'AccessDenied') -and ($b.StatusCode -eq 403 -or $b.Path -match 'AccessDenied')) "$($a.StatusCode) $($a.Path) / $($b.StatusCode) $($b.Path)"
}
finally {
    foreach ($db in @(Databases | Where-Object { $before -notcontains $_ })) { Drop $db }
    Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue
    Remove-Item (Join-Path $JarDir 'jar-newco*.txt'), (Join-Path $JarDir 'jar-nonewco.txt') -ErrorAction SilentlyContinue
    Db $cleanup | Out-Null
    Check 'every database the suite made is dropped, users removed' ((@(Databases) -join ',') -eq ($before -join ',') -and [int](Scalar "select count(*) from fl_user where fmasterid between 9281 and 9282") -eq 0)
}
"`n$pass passed, $fail failed"
if ($fail) { exit 1 }
