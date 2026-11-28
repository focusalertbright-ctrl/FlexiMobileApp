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
# Repeated keys (Input.Rights) need a list of pairs.
function PostPairs($path, $pairs) { $a = @("$base$path"); foreach ($p in $pairs) { $a += @('--data-urlencode', "$($p[0])=$($p[1])") }; Http $a }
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

$snapshotSql = "select (select count(*) from fl_role) r, (select checksum_agg(binary_checksum(*)) from fl_role) rc, (select count(*) from fl_user) u, (select checksum_agg(binary_checksum(fmasterid, fname, RoleId, Block_User)) from fl_user) uc"
$before = Db $snapshotSql
$cleanup = @"
delete from fl_logindetails where fuserid between 9091 and 9094 or froleid in (select froleid from fl_role where frolename like 'WebTest%');
delete from fl_user where fmasterid between 9091 and 9094;
delete from fl_role where froleid between 9091 and 9093 or frolename like 'WebTest%';
"@
Db $cleanup | Out-Null
$pw = @{}; foreach ($n in 9091..9094) { $pw[$n] = NewPw }
Db "insert into fl_role(froleid,frolename,Rights,restricts) values(9091,'WebTest RoleAdmin','Role,add;Role,edit;Role,delete;',''),(9092,'WebTest RoleViewer','Role,view;',''),(9093,'WebTest Nobody','Bank Master,view;','')" | Out-Null
$insertUser = "insert into fl_user(fmasterid,fname,empid,pass,confirm_password,email,email_password,Mobile,Phone,Block_User,fcostcenter,Photo,Signatures,RoleId,fwarehouse) values(@id,@n,0,@p,@p,'','','','',0,0,0x,0x,@r,0)"
Db $insertUser @{ '@id' = 9091; '@n' = 'webtest_roleadmin'; '@p' = $pw[9091]; '@r' = 9091 } | Out-Null
Db $insertUser @{ '@id' = 9092; '@n' = 'webtest_roleviewer'; '@p' = $pw[9092]; '@r' = 9092 } | Out-Null
Db $insertUser @{ '@id' = 9093; '@n' = 'webtest_nobody'; '@p' = $pw[9093]; '@r' = 9093 } | Out-Null
Db $insertUser @{ '@id' = 9094; '@n' = 'webtest_clerk'; '@p' = $pw[9094]; '@r' = 0 } | Out-Null

try {
    # ---------------- no Role rights
    UseJar 'nobody'; $r = Login 'webtest_nobody' $pw[9093]
    Check 'no Admin menu without Role rights' ($r.Content -notmatch '>Roles</a>')
    $r = Get '/Role'
    Check 'role screen refused (403 access denied page)' ($r.Path -eq '/Account/AccessDenied' -and $r.StatusCode -eq 403 -and $r.Content -match 'Access denied')

    # ---------------- create
    UseJar 'admin'; $r = Login 'webtest_roleadmin' $pw[9091]
    Check 'Admin menu with Roles link' ($r.Content -match '>Roles</a>')
    $page = Get '/Role/Create'
    Check 'create page shows the rights matrix (sections and tree-master options)' ($page.Content -match 'Costcenter Master: Add Group' -and $page.Content -match 'Sales Invoice: Allow Negative Stock' -and $page.Content -match 'Ledger Report: View' -and $page.Content -notmatch 'Bank Master: Add Group')
    $t = Token $page.Content
    $r = PostPairs '/Role/Create' @(@('Input.Name', ''), @('__RequestVerificationToken', $t))
    Check 'blank name -> Enter Name' ($r.Content -match 'Enter Name')
    $t = Token (Get '/Role/Create').Content
    $r = PostPairs '/Role/Create' @(@('Input.Name', ' WebTest Clerk '), @('Input.Rights', 'Bank Master,add'), @('Input.Rights', 'Bank Master,edit'), @('Input.Rights', 'Costcenter Master,addgrp'), @('Input.Rights', 'Hacker,root'), @('__RequestVerificationToken', $t))
    $role = (Db "select * from fl_role where frolename='WebTest Clerk'").Rows
    Check 'role saved; rights string in catalog order, unknown posted entry ignored' ($r.Content -match 'Saved Successfully' -and $role.Count -eq 1 -and $role[0].Rights -eq 'Costcenter Master,addgrp;Bank Master,add;Bank Master,edit;' -and $role[0].restricts -eq '') $r
    $rid = $role[0].froleid
    $t = Token (Get '/Role/Create').Content
    Check 'duplicate name rejected' ((PostPairs '/Role/Create' @(@('Input.Name', 'WebTest Clerk'), @('__RequestVerificationToken', $t))).Content -match 'Duplicate Name Found')
    $edit = Get "/Role/Edit/$rid"
    Check 'edit page ticks the granted rights' ($edit.Content -match 'value="Bank Master,add"\s+checked="checked"' -and $edit.Content -notmatch 'value="Bank Master,delete"\s+checked="checked"')

    # ---------------- effect on a signed-in user (and immediate refresh)
    Db "update fl_user set RoleId=$rid where fmasterid=9094" | Out-Null
    UseJar 'clerk'; Login 'webtest_clerk' $pw[9094] | Out-Null
    Check 'user with the role can add banks' ((Get '/BankMaster').Content -match 'New Bank')
    SetJar 'admin'
    Db "update fl_role set Rights = Rights + 'Legacy Thing,view;', restricts = 'kept' where froleid=$rid" | Out-Null
    $t = Token (Get "/Role/Edit/$rid").Content
    $r = PostPairs "/Role/Edit/$rid" @(@('Input.Name', 'WebTest Clerk'), @('Input.Rights', 'Bank Master,edit'), @('__RequestVerificationToken', $t))
    $role = (Db "select * from fl_role where froleid=$rid").Rows[0]
    Check 'edit saved; unknown stored entry and restricts kept' ($r.Content -match 'Updated Successfully' -and $role.Rights -eq 'Bank Master,edit;Legacy Thing,view;' -and $role.restricts -eq 'kept') $r
    SetJar 'clerk'
    Check 'removed right takes effect immediately for the signed-in user (cache cleared)' ((Get '/BankMaster').Content -notmatch 'New Bank')

    # ---------------- delete
    SetJar 'admin'
    $t = Token (Get "/Role/Delete/$rid").Content
    $r = Post "/Role/Delete/$rid" @{ __RequestVerificationToken = $t }
    Check 'role with users cannot be deleted (desktop would orphan them)' ($r.Content -match 'assigned to 1 user' -and (Scalar "select count(*) from fl_role where froleid=$rid") -eq 1)
    Db "update fl_user set RoleId=0 where fmasterid=9094" | Out-Null
    $t = Token (Get "/Role/Delete/$rid").Content
    $r = Post "/Role/Delete/$rid" @{ __RequestVerificationToken = $t }
    Check 'role used to sign in (fl_logindetails references it) is refused with a reason, not a 500' ($r.StatusCode -eq 200 -and $r.Content -match 'appears in the login history' -and (Scalar "select count(*) from fl_role where froleid=$rid") -eq 1) $r
    $t = Token (Get '/Role/Create').Content
    PostPairs '/Role/Create' @(@('Input.Name', 'WebTest Unused'), @('Input.Rights', 'City Master,view'), @('__RequestVerificationToken', $t)) | Out-Null
    $unused = Scalar "select froleid from fl_role where frolename='WebTest Unused'"
    $t = Token (Get "/Role/Delete/$unused").Content
    $r = Post "/Role/Delete/$unused" @{ __RequestVerificationToken = $t }
    Check 'never-used role deleted' ($r.Content -match 'Deleted Successfully' -and (Scalar "select count(*) from fl_role where froleid=$unused") -eq 0) $r

    # ---------------- view only
    UseJar 'viewer'; Login 'webtest_roleviewer' $pw[9092] | Out-Null
    $r = Get '/Role/Edit/9091'
    Check 'view-only: role visible, boxes disabled, no Save' ($r.Content -match 'value="Role,add"[^>]*disabled' -and $r.Content -notmatch '>Update</button>')
    $t = Token (Get '/Role/Create').Content
    $r = PostPairs '/Role/Create' @(@('Input.Name', 'WebTest Sneaky'), @('__RequestVerificationToken', $t))
    Check 'view-only: create refused server-side' ($r.Content -match 'rights to save' -and (Scalar "select count(*) from fl_role where frolename='WebTest Sneaky'") -eq 0)
}
finally {
    Db $cleanup | Out-Null
    $after = Db $snapshotSql
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'fl_role and fl_user identical after cleanup' $same
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
