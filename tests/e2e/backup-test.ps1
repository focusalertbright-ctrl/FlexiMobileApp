# Company › Backup: Backup downloads the backup straight to the browser as one zip (the company's .bak and the license
# database's), with no folder to choose or list; the staged .bak files are not left on the server. A user without the
# Backup right is refused. Nothing in the company is changed; the suite's users are removed afterwards.
$V = @{ Vind = 3000; Route = '/SalesInvoice'; Users = 9271..9272 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')
Add-Type -AssemblyName System.IO.Compression.FileSystem

Db $cleanup | Out-Null
$pwBackup = NewUser 9271 'Backup' 'Backup,view;'
$pwNone = NewUser 9272 'NoBackup' 'Sales Invoice,view;'
$staging = [string](Scalar "select cast(serverproperty('InstanceDefaultBackupPath') as nvarchar(4000))")
$stagedBefore = @(Get-ChildItem $staging -Filter 'Manishee00002_*.bak' -ErrorAction SilentlyContinue).Count
$work = Join-Path ([IO.Path]::GetTempPath()) "manishee-backup-test-$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory $work | Out-Null

function Download($outFile) {
    $t = Token (Get '/Backup').Content
    $headers = Join-Path $work 'headers.txt'
    $code = & curl.exe -sk -c $script:jar -b $script:jar -D $headers -o $outFile -w '%{http_code}' --data-urlencode "__RequestVerificationToken=$t" "$base/Backup/Create"
    [pscustomobject]@{ StatusCode = [int]$code; Headers = (Get-Content $headers -Raw) }
}

try {
    UseJar 'backup'; $login = Login 'webtest_backup' $pwBackup
    Check 'signed in with the Backup right' ($login.Path -ne '/Account/Login')
    $page = Get '/Backup'
    Check 'the Backup screen opens' ($page.StatusCode -eq 200 -and $page.Content -match 'id="backup-button"') $page.StatusCode
    Check 'no folder is shown or chosen, and no server backup list' ($page.Content -notmatch 'Backup folder' -and $page.Content -notmatch 'Backups of this company' -and $page.Content -notmatch 'type="file"')

    $zipFile = Join-Path $work 'download.zip'
    $r = Download $zipFile
    Check 'Backup answers 200 with a zip attachment' ($r.StatusCode -eq 200 -and $r.Headers -match '(?i)content-type:\s*application/zip' -and $r.Headers -match '(?i)content-disposition:\s*attachment;\s*filename=[^\r\n]*\.zip') $r.Headers
    $entries = @()
    try { $zip = [IO.Compression.ZipFile]::OpenRead($zipFile); $entries = @($zip.Entries | ForEach-Object { [pscustomobject]@{ Name = $_.FullName; Length = $_.Length } }); $zip.Dispose() } catch { }
    Check 'the zip holds two .bak files: the company and the license database (TFlxy)' ($entries.Count -eq 2 -and @($entries | Where-Object { $_.Name -like '*.bak' }).Count -eq 2 -and @($entries | Where-Object { $_.Name -like '*_TFlxy_*' }).Count -eq 1) ($entries | ForEach-Object { "$($_.Name) $($_.Length)" })
    Check 'the entries carry no folder path' (@($entries | Where-Object { $_.Name -match '[\\/]' }).Count -eq 0)
    $company = $entries | Where-Object { $_.Name -notlike '*_TFlxy_*' } | Select-Object -First 1
    $restore = if ($company) {
        $bak = Join-Path $work 'company.bak'
        $zip = [IO.Compression.ZipFile]::OpenRead($zipFile); [IO.Compression.ZipFileExtensions]::ExtractToFile(($zip.Entries | Where-Object FullName -eq $company.Name), $bak); $zip.Dispose()
        # SQL Server reads the header of the downloaded .bak: it is a backup of Manishee00002.
        try { Db "restore headeronly from disk = @p" @{ '@p' = $bak } } catch { $null }
    }
    Check 'the company .bak is a SQL Server backup of Manishee00002' ($restore -and $restore.Rows.Count -ge 1 -and $restore.Rows[0].DatabaseName -eq 'Manishee00002') $(if ($restore) { $restore.Rows[0].DatabaseName })
    $stagedAfter = @(Get-ChildItem $staging -Filter 'Manishee00002_*.bak' -ErrorAction SilentlyContinue).Count
    Check 'no .bak files are left in the staging folder' ($stagedAfter -le $stagedBefore) "$stagedBefore before, $stagedAfter after in $staging"

    UseJar 'nobackup'; Login 'webtest_nobackup' $pwNone | Out-Null
    $denied = Get '/Backup'
    Check 'without the Backup right the screen is refused' ($denied.StatusCode -eq 403 -or $denied.Path -match 'AccessDenied') "$($denied.StatusCode) $($denied.Path)"
}
finally {
    Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue
    Db $cleanup | Out-Null
    Check 'test users removed' ([int](Scalar "select count(*) from fl_user where fmasterid between 9271 and 9272") -eq 0)
}
"`n$pass passed, $fail failed"
if ($fail) { exit 1 }
