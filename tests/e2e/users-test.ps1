$ErrorActionPreference = 'Stop'
$base = 'https://localhost:7228'
$pass = 0; $fail = 0
function Check($name, $cond, $resp = $null) {
    if ($cond) { $script:pass++; "PASS  $name"; return }
    $script:fail++; "FAIL  $name"
    if ($resp) {
        $pattern = '(?s)class="(?:text-danger field-validation-error|alert alert-danger validation-summary-errors)"[^>]*>(.*?)</(?:span|div)>'
        foreach ($m in [regex]::Matches($resp.Content, $pattern)) { "        error: " + (($m.Groups[1].Value -replace '<[^>]+>', ' ' -replace '\s+', ' ').Trim()) }
        "        status: $($resp.StatusCode) $($resp.Path)"
    }
}
function Token($html) { if ($html -match 'name="__RequestVerificationToken" type="hidden" value="([^"]+)"') { $Matches[1] } else { throw 'no antiforgery token' } }
function UseJar($name) { $script:jar = Join-Path $PSScriptRoot "jar-$name.txt"; Remove-Item $script:jar -ErrorAction SilentlyContinue }
function SetJar($name) { $script:jar = Join-Path $PSScriptRoot "jar-$name.txt" }
function Http([string[]]$curlArgs) {
    $out = (& curl.exe -sk -L -c $script:jar -b $script:jar -w "`n@@%{http_code} %{url_effective}" @curlArgs) -join "`n"
    $i = $out.LastIndexOf('@@'); $meta = $out.Substring($i + 2).Split(' ')
    [pscustomobject]@{ Content = $out.Substring(0, $i); StatusCode = [int]$meta[0]; Path = ([Uri]$meta[1]).AbsolutePath }
}
function Get($path) { Http @("$base$path") }
function Post($path, $form) { $a = @("$base$path"); foreach ($k in $form.Keys) { $a += @('--data-urlencode', "$k=$($form[$k])") }; Http $a }
# multipart: text fields via --form-string (no @/< interpretation), files as @{ Photo = 'path' }
function PostMulti($path, $form, $files = @{}) {
    $a = @("$base$path"); foreach ($k in $form.Keys) { $a += @('--form-string', "$k=$($form[$k])") }
    foreach ($k in $files.Keys) { $a += @('-F', "$k=@$($files[$k])") }; Http $a
}
function Db($sql, $params = @{}) {
    $cn = New-Object System.Data.SqlClient.SqlConnection 'Server=.;Database=Manishee00002;Integrated Security=True'; $cn.Open()
    $c = $cn.CreateCommand(); $c.CommandText = $sql
    foreach ($k in $params.Keys) { [void]$c.Parameters.AddWithValue($k, $params[$k]) }
    $a = New-Object System.Data.SqlClient.SqlDataAdapter($c); $t = New-Object System.Data.DataTable; [void]$a.Fill($t); $cn.Close(); ,$t
}
function Scalar($sql) { (Db $sql).Rows[0][0] }
function Login($user, $pw) { for ($try = 1; $try -le 3; $try++) { $r = Get '/Account/Login'; $res = Post '/Account/Login' @{ Company = 'Manishee00002'; UserName = $user; Password = $pw; __RequestVerificationToken = (Token $r.Content) }; if ($res.StatusCode -ne 429) { return $res }; Write-Host "      (login rate limit hit, waiting 61s)"; Start-Sleep -Seconds 61 }; $res }
function SignedIn($resp) { $resp.Path -ne '/Account/Login' }
function NewPw { -join ((48..57) + (65..90) + (97..122) | Get-Random -Count 16 | ForEach-Object { [char]$_ }) }
# Safe columns only; passwords are never selected.
function UserRow($name) { ,@((Db "select u.fmasterid, u.RoleId, u.Block_User, u.email, u.Mobile, u.fcountrycode, u.fcostcenter, case when u.email_password<>'' then 1 else 0 end haspw, datalength(u.Photo) photo, datalength(u.Signatures) sig, d.fdashboard from fl_user u left join fl_userdashboard d on d.fuserid=u.fmasterid where u.fname=@n" @{ '@n' = $name }).Rows) }

$image = Resolve-Path (Join-Path $PSScriptRoot '..\..\src\Manishee.Data\TreeMasters\placeholder-image.bin')
$notImage = Resolve-Path (Join-Path $PSScriptRoot 'README.md')
$snapshotSql = @"
select (select count(*) from fl_user) u, (select checksum_agg(binary_checksum(*)) from fl_user) uc,
       (select count(*) from fl_userdashboard) d, (select checksum_agg(binary_checksum(*)) from fl_userdashboard) dc,
       (select count(*) from fl_role) r, (select checksum_agg(binary_checksum(*)) from fl_role) rc,
       (select binary_checksum(*) from fl_user where fmasterid=1) admin
"@
$before = Db $snapshotSql
$cleanup = @"
delete from fl_logindetails where fuserid in (select fmasterid from fl_user where fname like 'webtest%');
delete from fl_userdashboard where fuserid in (select fmasterid from fl_user where fname like 'webtest%');
delete from fl_user where fname like 'webtest%';
delete from fl_role where froleid in (9095, 9096);
"@
Db $cleanup | Out-Null
$pwAdmin = NewPw; $pwPlain = NewPw; $pwNew = NewPw; $pwNew2 = NewPw
Db "insert into fl_role(froleid,frolename,Rights,restricts) values(9095,'WebTest UsersAdmin','Users,view;',''),(9096,'WebTest Plain','Bank Master,view;','')" | Out-Null
$insertUser = "insert into fl_user(fmasterid,fname,empid,pass,confirm_password,email,email_password,Mobile,Phone,Block_User,fcostcenter,Photo,Signatures,RoleId,fwarehouse) values(@id,@n,0,@p,@p,'','','','',0,0,0x,0x,@r,0)"
Db $insertUser @{ '@id' = 9095; '@n' = 'webtest_usersadmin'; '@p' = $pwAdmin; '@r' = 9095 } | Out-Null
Db $insertUser @{ '@id' = 9096; '@n' = 'webtest_plain'; '@p' = $pwPlain; '@r' = 9096 } | Out-Null

try {
    # ---------------- access
    UseJar 'plain'; $r = Login 'webtest_plain' $pwPlain
    Check 'no Users link without Users,view' ($r.Content -notmatch '>Users</a>')
    $r = Get '/Users'
    Check 'Users screen refused without Users,view' ($r.StatusCode -eq 403 -and $r.Path -eq '/Account/AccessDenied')

    UseJar 'uadmin'; $r = Login 'webtest_usersadmin' $pwAdmin
    Check 'Admin menu shows Users (and not Roles) for Users,view' ($r.Content -match '>Users</a>' -and $r.Content -notmatch '>Roles</a>')
    $r = Get '/Users'
    Check 'list shows users with role and status, Administrator has no Delete' ($r.Content -match 'webtest_plain' -and $r.Content -match 'WebTest Plain' -and $r.Content -match 'Administrator' -and $r.Content -notmatch '/Users/Delete/1"')
    $s = (Get '/Users?q=webtest_pl').Content
    Check 'search filters by name prefix' ($s -match '/Users/Edit/9096"' -and $s -notmatch '/Users/Edit/9095"')

    # ---------------- validation
    function Form($overrides) {
        $f = [ordered]@{ 'Input.Name' = 'webtest_new'; 'Input.Password' = $pwNew; 'Input.ConfirmPassword' = $pwNew; 'Input.Email' = 'new@example.com'; 'Input.EmailPassword' = 'mailsecret';
            'Input.CountryCode' = '+91'; 'Input.Mobile' = '9876543210'; 'Input.Extn' = ''; 'Input.Phone' = ''; 'Input.RoleId' = '9096'; 'Input.CostCenterId' = '0'; 'Input.WarehouseId' = '0';
            'Input.Active' = 'true'; 'Input.ShowDashboard' = 'true' }
        foreach ($k in $overrides.Keys) { $f[$k] = $overrides[$k] }
        $f['__RequestVerificationToken'] = Token (Get '/Users/Create').Content
        $f
    }
    $cases = @(
        @{ n = 'blank name'; o = @{ 'Input.Name' = '' }; e = 'Enter Name' },
        @{ n = 'duplicate name (Administrator)'; o = @{ 'Input.Name' = 'Administrator' }; e = 'Duplicate Name Found' },
        @{ n = 'no password'; o = @{ 'Input.Password' = ''; 'Input.ConfirmPassword' = '' }; e = 'Enter Password' },
        @{ n = 'no confirm'; o = @{ 'Input.ConfirmPassword' = '' }; e = 'Enter Confirm Password' },
        @{ n = 'mismatch'; o = @{ 'Input.ConfirmPassword' = 'other' }; e = 'Password and Confirm Password Not Match' },
        @{ n = 'bad email'; o = @{ 'Input.Email' = 'nope' }; e = 'Invalid Email' },
        @{ n = 'mobile without country code'; o = @{ 'Input.CountryCode' = '' }; e = 'Please Enter CountryCode And Mobile Number' },
        @{ n = 'short mobile'; o = @{ 'Input.Mobile' = '98765' }; e = 'Invalid Mobile Number' },
        @{ n = 'extn without phone'; o = @{ 'Input.Extn' = '22' }; e = 'Please Enter Extn and Phone Number' },
        @{ n = 'tampered role id'; o = @{ 'Input.RoleId' = '99999' }; e = 'Select a valid Role' },
        @{ n = 'tampered warehouse id'; o = @{ 'Input.WarehouseId' = '99999' }; e = 'Select a valid Warehouse' }
    )
    foreach ($case in $cases) {
        $r = PostMulti '/Users/Create' (Form $case.o)
        Check "create: $($case.n) -> $($case.e)" ($r.Content -match [regex]::Escape($case.e) -and (UserRow 'webtest_new').Count -eq 0) $r
    }
    $r = PostMulti '/Users/Create' (Form @{}) @{ Photo = $notImage }
    Check 'create: non-image photo rejected' ($r.Content -match 'only JPG, PNG, GIF or BMP' -and (UserRow 'webtest_new').Count -eq 0) $r
    Check 'form never echoes the typed password back' ($r.Content -notmatch [regex]::Escape($pwNew) -and $r.Content -notmatch 'mailsecret')

    # ---------------- create
    $r = PostMulti '/Users/Create' (Form @{}) @{ Photo = $image }
    $u = UserRow 'webtest_new'
    Check 'user created via InsertUser with role, contact, mail password, photo and dashboard row' ($r.Content -match 'Saved Successfully' -and $u.Count -eq 1 -and $u[0].RoleId -eq 9096 -and $u[0].Block_User -eq 0 -and $u[0].email -eq 'new@example.com' -and $u[0].fcountrycode -eq '+91' -and $u[0].haspw -eq 1 -and $u[0].photo -eq 1425 -and $u[0].sig -eq 0 -and $u[0].fdashboard -eq 1) $r
    $newId = $u[0].fmasterid
    $img = Get "/Users/Image/$newId`?kind=photo"
    Check 'photo served to the users admin' ($img.StatusCode -eq 200)
    UseJar 'new'
    Check 'new user can sign in with the password set on the web' (SignedIn (Login 'webtest_new' $pwNew))
    Check 'new user has the role rights (Bank Master list visible)' ((Get '/BankMaster').StatusCode -eq 200)

    # ---------------- edit
    SetJar 'uadmin'
    $edit = Get "/Users/Edit/$newId"
    Check 'edit page: name read-only, no password values in the page' ($edit.Content -match 'name="Input.Name" value="webtest_new"[^>]*readonly' -and $edit.Content -notmatch [regex]::Escape($pwNew) -and $edit.Content -notmatch 'mailsecret' -and $edit.Content -match 'A password is stored')
    $t = Token $edit.Content
    $base2 = [ordered]@{ 'Input.Name' = 'webtest_new'; 'Input.Password' = ''; 'Input.ConfirmPassword' = ''; 'Input.Email' = 'changed@example.com'; 'Input.EmailPassword' = '';
        'Input.CountryCode' = ''; 'Input.Mobile' = ''; 'Input.Extn' = ''; 'Input.Phone' = ''; 'Input.RoleId' = '9096'; 'Input.CostCenterId' = '0'; 'Input.WarehouseId' = '0';
        'Input.Active' = 'false'; 'Input.ShowDashboard' = 'false'; '__RequestVerificationToken' = $t }
    $rename = [ordered]@{}; foreach ($k in $base2.Keys) { $rename[$k] = $base2[$k] }; $rename['Input.Name'] = 'webtest_renamed'
    $r = PostMulti "/Users/Edit/$newId" $rename
    Check 'rename refused: Name Update is Not Allowed' ($r.Content -match 'Name Update is Not Allowed' -and (UserRow 'webtest_renamed').Count -eq 0) $r
    $keep = [ordered]@{}; foreach ($k in $base2.Keys) { $keep[$k] = $base2[$k] }; $keep['Input.Active'] = 'true'; $keep['RemovePhoto'] = 'true'; $keep['__RequestVerificationToken'] = Token (Get "/Users/Edit/$newId").Content
    $r = PostMulti "/Users/Edit/$newId" $keep @{ Signature = $image }
    $u = UserRow 'webtest_new'
    Check 'edit saved: email changed, mobile cleared, dashboard off, photo removed, signature added, mail password kept' ($r.Content -match 'Updated Successfully' -and $u[0].email -eq 'changed@example.com' -and $u[0].Mobile -eq '' -and $u[0].fdashboard -eq 0 -and $u[0].photo -eq 0 -and $u[0].sig -eq 1425 -and $u[0].haspw -eq 1) $r
    UseJar 'new2'
    Check 'blank password on edit kept the old password' (SignedIn (Login 'webtest_new' $pwNew))

    SetJar 'uadmin'
    $chg = [ordered]@{}; foreach ($k in $base2.Keys) { $chg[$k] = $base2[$k] }; $chg['Input.Active'] = 'true'; $chg['Input.Password'] = $pwNew2; $chg['Input.ConfirmPassword'] = $pwNew2; $chg['Input.ClearEmailPassword'] = 'true'; $chg['__RequestVerificationToken'] = Token (Get "/Users/Edit/$newId").Content
    $r = PostMulti "/Users/Edit/$newId" $chg
    Check 'password changed and mail password removed' ($r.Content -match 'Updated Successfully' -and (UserRow 'webtest_new')[0].haspw -eq 0) $r
    UseJar 'old'
    Check 'old password no longer works' (-not (SignedIn (Login 'webtest_new' $pwNew)))
    UseJar 'new'
    Check 'new password works' (SignedIn (Login 'webtest_new' $pwNew2))

    # ---------------- block takes effect immediately
    SetJar 'uadmin'
    $blk = [ordered]@{}; foreach ($k in $base2.Keys) { $blk[$k] = $base2[$k] }; $blk['__RequestVerificationToken'] = Token (Get "/Users/Edit/$newId").Content
    $r = PostMulti "/Users/Edit/$newId" $blk
    Check 'user blocked' ($r.Content -match 'Updated Successfully' -and (UserRow 'webtest_new')[0].Block_User -eq 1) $r
    SetJar 'new'
    Check 'blocked user is signed out on the next request' ((Get '/BankMaster').Path -eq '/Account/Login')

    # ---------------- self / Administrator protection
    SetJar 'uadmin'
    $selfId = 9095
    $self = [ordered]@{}; foreach ($k in $base2.Keys) { $self[$k] = $base2[$k] }; $self['Input.Name'] = 'webtest_usersadmin'; $self['Input.RoleId'] = '9095'; $self['__RequestVerificationToken'] = Token (Get "/Users/Edit/$selfId").Content
    $r = PostMulti "/Users/Edit/$selfId" $self
    Check 'cannot block yourself' ($r.Content -match 'You cannot block yourself' -and (UserRow 'webtest_usersadmin')[0].Block_User -eq 0) $r
    $r = Post "/Users/Delete/$selfId" @{ __RequestVerificationToken = (Token (Get "/Users/Delete/$selfId").Content) }
    Check 'cannot delete yourself' ($r.Content -match 'cannot delete the user you are signed in as' -and (UserRow 'webtest_usersadmin').Count -eq 1)
    $a = Get '/Users/Edit/1'
    Check 'Administrator is view-only for other users' ($a.Content -notmatch '>Update</button>' -and $a.Content -match '<fieldset disabled')
    $adm = [ordered]@{}; foreach ($k in $base2.Keys) { $adm[$k] = $base2[$k] }; $adm['Input.Name'] = 'Administrator'; $adm['__RequestVerificationToken'] = Token $a.Content
    $r = PostMulti '/Users/Edit/1' $adm
    Check 'POST to change the Administrator refused' ($r.StatusCode -eq 403)
    $r = Post '/Users/Delete/1' @{ __RequestVerificationToken = (Token (Get '/Users/Delete/1').Content) }
    Check 'Administrator cannot be deleted' ($r.Content -match 'Administrator user cannot be deleted')

    # ---------------- delete
    $r = Post "/Users/Delete/$newId" @{ __RequestVerificationToken = (Token (Get "/Users/Delete/$newId").Content) }
    Check 'user with login history cannot be deleted (suggests blocking), no 500' ($r.StatusCode -eq 200 -and $r.Content -match 'Block the user instead' -and (UserRow 'webtest_new').Count -eq 1) $r
    $f = Form @{ 'Input.Name' = 'webtest_unused'; 'Input.Mobile' = ''; 'Input.CountryCode' = '' }
    PostMulti '/Users/Create' $f | Out-Null
    $unusedId = (UserRow 'webtest_unused')[0].fmasterid
    $r = Post "/Users/Delete/$unusedId" @{ __RequestVerificationToken = (Token (Get "/Users/Delete/$unusedId").Content) }
    Check 'never-used user deleted with its dashboard row' ($r.Content -match 'Deleted Successfully' -and (UserRow 'webtest_unused').Count -eq 0 -and (Scalar "select count(*) from fl_userdashboard where fuserid=$unusedId") -eq 0) $r
}
finally {
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col" } }
    Check 'fl_user (incl. Administrator), fl_userdashboard and fl_role identical after cleanup' $same
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
