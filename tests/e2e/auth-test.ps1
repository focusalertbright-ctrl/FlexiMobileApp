$ErrorActionPreference = 'Stop'
$base = 'https://localhost:7228'
$pass = 0; $fail = 0
function Check($name, $cond) { if ($cond) { $script:pass++; "PASS  $name" } else { $script:fail++; "FAIL  $name" } }
function Token($html) { if ($html -match 'name="__RequestVerificationToken" type="hidden" value="([^"]+)"') { $Matches[1] } else { throw 'no antiforgery token' } }
function UseJar($name) { $script:jar = Join-Path $PSScriptRoot "jar-$name.txt"; Remove-Item $script:jar -ErrorAction SilentlyContinue }
function Http([string[]]$curlArgs) {
    $out = (& curl.exe -sk -L -c $script:jar -b $script:jar -w "`n@@%{http_code} %{url_effective}" @curlArgs) -join "`n"
    $i = $out.LastIndexOf('@@'); $meta = $out.Substring($i + 2).Split(' ')
    [pscustomobject]@{ Content = $out.Substring(0, $i); StatusCode = [int]$meta[0]; Path = ([Uri]$meta[1]).AbsolutePath }
}
function Get($path) { Http @("$base$path") }
function Post($path, $form) {
    $a = @("$base$path"); foreach ($k in $form.Keys) { $a += @('--data-urlencode', "$k=$($form[$k])") }
    Http $a
}
function Db($sql, $params = @{}) {
    $cn = New-Object System.Data.SqlClient.SqlConnection 'Server=.;Database=Manishee00002;Integrated Security=True'; $cn.Open()
    $c = $cn.CreateCommand(); $c.CommandText = $sql
    foreach ($k in $params.Keys) { [void]$c.Parameters.AddWithValue($k, $params[$k]) }
    $a = New-Object System.Data.SqlClient.SqlDataAdapter($c); $t = New-Object System.Data.DataTable; [void]$a.Fill($t); $cn.Close(); ,$t
}
function Login($company, $user, $pw) {
    $r = Get '/Account/Login'
    Post '/Account/Login' @{ Company = $company; UserName = $user; Password = $pw; __RequestVerificationToken = (Token $r.Content) }
}
function NewPw { -join ((48..57) + (65..90) + (97..122) | Get-Random -Count 16 | ForEach-Object { [char]$_ }) }

$pwFull = NewPw; $pwAdd = NewPw; $pwBlocked = NewPw; $pwLock = NewPw

$cleanup = @"
delete from fl_bankmaster where fname like 'WebTest%';
delete from fl_logindetails where fuserid between 9001 and 9004;
delete from fl_user where fmasterid between 9001 and 9004;
delete from fl_role where froleid between 9001 and 9002;
"@
Db $cleanup | Out-Null
$insertUser = "insert into fl_user(fmasterid,fname,empid,pass,confirm_password,email,email_password,Mobile,Phone,Block_User,fcostcenter,Photo,Signatures,RoleId,fwarehouse) values(@id,@n,0,@p,@p,'','','','',@b,0,0x,0x,@r,0)"
Db "insert into fl_role(froleid,frolename,Rights,restricts) values(9001,'WebTest Full','Bank Master,add;Bank Master,edit;Bank Master,delete;',''),(9002,'WebTest AddOnly','Bank Master,add;','')" | Out-Null
Db $insertUser @{ '@id' = 9001; '@n' = 'webtest_full';    '@p' = $pwFull;    '@b' = 0; '@r' = 9001 } | Out-Null
Db $insertUser @{ '@id' = 9002; '@n' = 'webtest_add';     '@p' = $pwAdd;     '@b' = 0; '@r' = 9002 } | Out-Null
Db $insertUser @{ '@id' = 9003; '@n' = 'webtest_blocked'; '@p' = $pwBlocked; '@b' = 1; '@r' = 9001 } | Out-Null
Db $insertUser @{ '@id' = 9004; '@n' = 'webtest_lock';    '@p' = $pwLock;    '@b' = 0; '@r' = 9001 } | Out-Null

try {
    # --- Phase A (6 login POSTs) ---
    UseJar 'anon'
    $r = Get '/'
    Check 'login page has user name + password fields' ($r.Content -match 'name="UserName"' -and $r.Content -match 'type="password"')
    $r = Post '/Account/Login' @{ Company = 'Manishee00002'; __RequestVerificationToken = (Token $r.Content) }
    Check 'company-only (old dev sign-in) no longer works' ($r.Path -eq '/Account/Login' -and $r.Content -match 'Enter User Name')

    $r = Login 'Manishee00002' 'webtest_full' 'wrong-password'
    Check 'wrong password rejected' ($r.Content -match 'Invalid Username or Password')
    Check 'password not echoed back' ($r.Content -notmatch 'wrong-password')

    $r = Login 'Manishee00002' 'WEBTEST_FULL' $pwFull
    Check 'user name is case-sensitive (as desktop)' ($r.Content -match 'Invalid Username or Password')

    $r = Login 'Manishee00002' 'webtest_blocked' $pwBlocked
    Check 'blocked user refused' ($r.Content -match 'This user has been blocked')

    UseJar 'full'
    $r = Login 'Manishee00002' 'webtest_full' $pwFull
    Check 'full user signs in to Home' ($r.Path -in '/', '/Home' -and $r.Content -match 'Welcome to Manishee|>Dashboard</h1>')
    Check 'header shows user, role, financial year' ($r.Content -match 'webtest_full' -and $r.Content -match 'WebTest Full')
    $r = Get '/BankMaster'
    Check 'full user sees New/Edit/Delete' ($r.Content -match 'New Bank')
    $log = (Db "select floginmode, fcompanycode, fsystemname from fl_logindetails where fuserid=9001").Rows
    Check 'fl_logindetails audit row (mode Web)' ($log.Count -eq 1 -and $log[0].floginmode -eq 'Web' -and $log[0].fcompanycode -eq 'Manishee00002')
    $c = Get '/BankMaster/Create'
    $r = Post '/BankMaster/Create' @{ Name = 'WebTest Bank'; IfscCode = 'TEST0000001'; BankName = 'Test'; BankBranch = 'Main'; __RequestVerificationToken = (Token $c.Content) }
    Check 'full user can create' ($r.Content -match 'Saved Successfully')
    $id = (Db "select fmasterid from fl_bankmaster where fname='WebTest Bank'").Rows[0].fmasterid
    Check 'bank row records user id 9001' ((Db "select fuser from fl_bankmaster where fmasterid=$id").Rows[0].fuser -eq 9001)

    UseJar 'add'
    $r = Login 'Manishee00002' 'webtest_add' $pwAdd
    Check 'add-only user signs in' ($r.Path -in '/', '/Home' -and $r.Content -match 'Welcome to Manishee|>Dashboard</h1>')
    $r = Get '/BankMaster'
    Check 'add-only user sees New but no Edit/Delete buttons' ($r.Content -match 'New Bank' -and $r.Content -notmatch "/BankMaster/Edit/$id")
    $e = Get "/BankMaster/Edit/$id"
    $r = Post "/BankMaster/Edit/$id" @{ Id = $id; Name = 'WebTest Bank'; IfscCode = 'X'; BankName = 'X'; BankBranch = 'Hacked'; __RequestVerificationToken = (Token $e.Content) }
    Check 'add-only user cannot edit (server-side)' ($r.Content -match "have rights to edit this Name")
    $d = Get "/BankMaster/Delete/$id"
    $r = Post "/BankMaster/Delete/$id" @{ __RequestVerificationToken = (Token $d.Content) }
    Check 'add-only user cannot delete (server-side)' ($r.Content -match "have rights to delete this Name")
    Check 'row unchanged after refused edit/delete' ((Db "select fbkbranch from fl_bankmaster where fmasterid=$id").Rows[0].fbkbranch -eq 'Main')

    # --- Rights change applies without re-login (after cache expiry), blocking signs out ---
    Db "update fl_role set Rights='Bank Master,add;Bank Master,edit;' where froleid=9002; update fl_user set Block_User=1 where fmasterid=9001" | Out-Null
    "      (waiting 125s for the 2-minute access cache and the login rate-limit window...)"
    Start-Sleep -Seconds 125
    $script:jar = Join-Path $PSScriptRoot 'jar-add.txt'
    Check 'rights change picked up without re-login' ((Get '/BankMaster').Content -match "/BankMaster/Edit/$id")
    $script:jar = Join-Path $PSScriptRoot 'jar-full.txt'
    Check 'blocked while signed in -> sent to login' ((Get '/BankMaster').Path -eq '/Account/Login')

    # --- Phase B: lockout (6 POSTs) then per-IP rate limit ---
    UseJar 'lock'
    1..5 | ForEach-Object { Login 'Manishee00002' 'webtest_lock' 'bad' | Out-Null }
    $r = Login 'Manishee00002' 'webtest_lock' $pwLock
    Check 'locked out after 5 failures even with correct password' ($r.Content -match 'Too many failed attempts')
    $codes = 1..5 | ForEach-Object { (Login 'Manishee00002' 'webtest_lock' 'bad').StatusCode }
    Check 'per-IP rate limit returns 429' ($codes -contains 429)
}
finally {
    Db $cleanup | Out-Null
    $left = (Db "select (select count(*) from fl_user where fmasterid between 9001 and 9004) + (select count(*) from fl_role where froleid between 9001 and 9002) + (select count(*) from fl_bankmaster where fname like 'WebTest%') + (select count(*) from fl_logindetails where fuserid between 9001 and 9004) n").Rows[0].n
    Check 'test users/roles/rows cleaned up' ($left -eq 0)
    Remove-Item (Join-Path $PSScriptRoot 'jar-*.txt') -ErrorAction SilentlyContinue
}
"`n$pass passed, $fail failed"

