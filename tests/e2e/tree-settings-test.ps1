# Master "Settings" (desktop frm_accountsearch → frm_accountproperties "Account Settings"): Sort Group By (None / Name /
# Code, groups only, fl_customerpropertyy.fsortgroup) and Inactive (the row and, for a group, everything below it).
# Shared by every tree master; exercised on Cost Center with a temporary group. Everything is removed afterwards.
$ErrorActionPreference = 'Stop'
$base = 'https://localhost:7228'
$pass = 0; $fail = 0
function Check($name, $cond, $detail = $null) {
    if ($cond) { $script:pass++; "PASS  $name"; return }
    $script:fail++; "FAIL  $name"; if ($detail) { foreach ($d in @($detail)) { "        $d" } }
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
function Login($user, $pw) { for ($try = 1; $try -le 3; $try++) { $r = Get '/Account/Login'; $res = Post '/Account/Login' @{ Company = 'Manishee00002'; UserName = $user; Password = $pw; __RequestVerificationToken = (Token $r.Content) }; if ($res.StatusCode -ne 429) { return $res }; Start-Sleep -Seconds 61 }; $res }
function NewPw { -join ((48..57) + (65..90) + (97..122) | Get-Random -Count 16 | ForEach-Object { [char]$_ }) }
function Record($parent, $name, $code) {
    $t = Token (Get "/CostCenter/Create?parent=$parent").Content
    Post '/CostCenter/Create' @{ 'Input.ParentId' = $parent; 'Input.IsGroup' = 'false'; 'Input.Name' = $name; 'Input.Code' = $code; 'Input.CityId' = '0'; 'Input.StateId' = '0'; 'Input.CountryId' = '0'; 'Input.IsActive' = 'true'; __RequestVerificationToken = $t }
}
function SaveSettings($id, $sort, $inactive) {
    $t = Token (Get "/CostCenter/Settings/$id").Content
    Post "/CostCenter/Settings/$id" @{ sortGroup = $sort; inactive = $(if ($inactive) { 'true' } else { 'false' }); __RequestVerificationToken = $t }
}
# Names in the group's list, top to bottom.
function ListOrder($gid) { @([regex]::Matches((Get "/CostCenter?group=$gid&size=100").Content, '(?s)<tr class="[^"]*">\s*(?:<td><input[^>]*/></td>\s*)?<td>\s*(?:<a[^>]*>)?([^<]+?)\s*(?:</a>)?\s*</td>') | ForEach-Object { $_.Groups[1].Value.Trim() }) }
function SeqOrder($gid) { @((Db "select fname from fl_costcentermaster where fgrpid = $gid and fmasterid <> 0 order by fseqid").Rows | ForEach-Object { $_.fname }) }

$index = 4   # TreeMasters.CostCenter.MasterIndex
$snapshot = "select (select count(*) from fl_costcentermaster) m, (select checksum_agg(binary_checksum(*)) from fl_costcentermaster) mc, (select count(*) from fl_costcenterheader) h, (select checksum_agg(binary_checksum(*)) from fl_costcenterheader) hc, (select count(*) from fl_customerpropertyy) p, (select checksum_agg(binary_checksum(*)) from fl_customerpropertyy) pc"
$cleanup = @"
declare @ids table (id int); insert @ids select fmasterid from fl_costcentermaster where fname like 'WebTest Sort%';
delete from fl_customerpropertyy where fmasterindex = $index and fmid in (select id from @ids);
delete from fl_costcentermaster where fmasterid in (select id from @ids);
delete from fl_costcentermastercustom where fcustomid in (select id from @ids);
delete from fl_costcenterheader where fheaderid in (select id from @ids);
delete from fl_costcentermasterAttach where fattid in (select id from @ids);
;WITH s AS (SELECT fseqid, ROW_NUMBER() OVER (ORDER BY fseqid) AS rn FROM fl_costcentermaster WHERE fseqid >= 0 AND fmasterid <> 0) UPDATE s SET fseqid = rn;
delete from fl_logindetails where fuserid between 9211 and 9212; delete from fl_user where fmasterid between 9211 and 9212; delete from fl_role where froleid between 9211 and 9212;
"@
$before = Db $snapshot
Db $cleanup | Out-Null
$insertUser = "insert into fl_user(fmasterid,fname,empid,pass,confirm_password,email,email_password,Mobile,Phone,Block_User,fcostcenter,Photo,Signatures,RoleId,fwarehouse) values(@id,@n,0,@p,@p,'','','','',0,0,0x,0x,@r,0)"
$pwFull = NewPw; $pwView = NewPw
Db "insert into fl_role(froleid,frolename,Rights,restricts) values(9211,'WebTest Sort Full','Costcenter Master,add;Costcenter Master,edit;Costcenter Master,addgrp;Costcenter Master,delete;Costcenter Master,delgrp;Costcenter Master,move;',''),(9212,'WebTest Sort Add','Costcenter Master,add;','')" | Out-Null
Db $insertUser @{ '@id' = 9211; '@n' = 'webtest_sortfull'; '@p' = $pwFull; '@r' = 9211 } | Out-Null
Db $insertUser @{ '@id' = 9212; '@n' = 'webtest_sortadd'; '@p' = $pwView; '@r' = 9212 } | Out-Null

try {
    UseJar 'sortfull'; Login 'webtest_sortfull' $pwFull | Out-Null
    $t = Token (Get '/CostCenter/Create?parent=1&group=true').Content
    Post '/CostCenter/Create' @{ 'Input.ParentId' = '1'; 'Input.IsGroup' = 'true'; 'Input.Name' = 'WebTest Sort Group'; 'Input.Code' = ''; 'Input.IsActive' = 'true'; __RequestVerificationToken = $t } | Out-Null
    $gid = [int](Scalar "select fmasterid from fl_costcentermaster where fname = 'WebTest Sort Group'")
    # Inserted in this order; each new row goes straight after the group, so the list is the reverse.
    Record $gid 'WebTest Sort Zeta' 'C3' | Out-Null
    Record $gid 'WebTest Sort Alpha' 'C10' | Out-Null
    Record $gid 'WebTest Sort Mid' 'C2' | Out-Null
    $zeta = [int](Scalar "select fmasterid from fl_costcentermaster where fname = 'WebTest Sort Zeta'")
    Check 'test group with three rows (unsorted: Mid, Alpha, Zeta)' (((SeqOrder $gid) -join '|') -eq 'WebTest Sort Mid|WebTest Sort Alpha|WebTest Sort Zeta') ((SeqOrder $gid) -join '|')

    # ---------------------------------------------------------------- the settings page
    $list = (Get "/CostCenter?group=$gid").Content
    Check 'list: Group Settings for the open group, no Settings button on the rows' ($list -notmatch "href=`"/CostCenter/Settings/$zeta`"" -and $list -match "href=`"/CostCenter/Settings/$gid`"[^>]*>Group Settings")
    $page = (Get "/CostCenter/Settings/$gid").Content
    Check 'group settings: Sort Group By (None / Name / Code, None by default) and Inactive' ($page -match '<select id="sortGroup" name="sortGroup" class="form-select">' -and $page -match '<option value="None" selected="selected">None</option>' -and $page -match '<option value="Name">Name</option>' -and $page -match '<option value="Code">Code</option>' -and $page -match 'id="inactive"')
    $rec = (Get "/CostCenter/Settings/$zeta").Content
    Check 'record settings: Sort Group By disabled (groups only)' ($rec -match 'id="sortGroup"[^>]*disabled="disabled"' -and $rec -match 'Only groups can be sorted')

    # ---------------------------------------------------------------- sort by name / code, applied at once
    $r = SaveSettings $gid 'Name' $false
    $prop = (Db "select fsortgroup, factive from fl_customerpropertyy where fmid = $gid and fmasterindex = $index").Rows
    Check 'Name: property row stored (fsortgroup Name, factive 0), back on the group page' ($prop.Count -eq 1 -and "$($prop[0].fsortgroup)" -eq 'Name' -and $prop[0].factive -eq 0 -and $r.Path -eq '/CostCenter' -and $r.Content -match 'Saved Successfully')
    Check 'Name: rows re-sorted at once (Alpha, Mid, Zeta), list in the same order' (((SeqOrder $gid) -join '|') -eq 'WebTest Sort Alpha|WebTest Sort Mid|WebTest Sort Zeta' -and ((ListOrder $gid) -join '|') -eq 'WebTest Sort Alpha|WebTest Sort Mid|WebTest Sort Zeta') "$((SeqOrder $gid) -join '|') / $((ListOrder $gid) -join '|')"
    $minSeq = [int](Scalar "select min(fseqid) from fl_costcentermaster where fgrpid = $gid")
    Check 'the rows keep their block right after the group' ($minSeq -eq [int](Scalar "select fseqid from fl_costcentermaster where fmasterid = $gid") + 1)
    Check 'settings page shows the stored choice' ((Get "/CostCenter/Settings/$gid").Content -match '<option value="Name" selected="selected">Name</option>')
    Record $gid 'WebTest Sort Beta' 'C1' | Out-Null
    Check 'a row added later lands in name order (Alpha, Beta, Mid, Zeta)' (((SeqOrder $gid) -join '|') -eq 'WebTest Sort Alpha|WebTest Sort Beta|WebTest Sort Mid|WebTest Sort Zeta') ((SeqOrder $gid) -join '|')
    SaveSettings $gid 'Code' $false | Out-Null
    Check 'Code: natural code order (C1, C2, C3, C10 -> Beta, Mid, Zeta, Alpha)' (((SeqOrder $gid) -join '|') -eq 'WebTest Sort Beta|WebTest Sort Mid|WebTest Sort Zeta|WebTest Sort Alpha') ((SeqOrder $gid) -join '|')
    SaveSettings $gid 'None' $false | Out-Null
    Check 'None: order left as it is, setting stored as None' (((SeqOrder $gid) -join '|') -eq 'WebTest Sort Beta|WebTest Sort Mid|WebTest Sort Zeta|WebTest Sort Alpha' -and "$(Scalar "select fsortgroup from fl_customerpropertyy where fmid = $gid and fmasterindex = $index")" -eq 'None')
    SaveSettings $gid 'Bogus' $false | Out-Null
    Check 'an unknown sort value is stored as None' ("$(Scalar "select fsortgroup from fl_customerpropertyy where fmid = $gid and fmasterindex = $index")" -eq 'None')
    SaveSettings $zeta 'Name' $false | Out-Null
    Check 'a record cannot get a sort (stored as None)' ("$(Scalar "select fsortgroup from fl_customerpropertyy where fmid = $zeta and fmasterindex = $index")" -eq 'None')
    Check 'one property row per node (updated, not duplicated)' ([int](Scalar "select count(*) from fl_customerpropertyy where fmid = $gid and fmasterindex = $index") -eq 1)

    # ---------------------------------------------------------------- inactive
    SaveSettings $gid 'None' $true | Out-Null
    $status = Db "select m.fname, h.fstatus from fl_costcentermaster m join fl_costcenterheader h on h.fheaderid = m.fheaderid where m.fmasterid = $gid or m.fgrpid = $gid"
    Check 'Inactive on the group: the group and all its rows inactive (header fstatus 0), factive 1' (@($status.Rows | Where-Object { $_.fstatus -ne 0 }).Count -eq 0 -and $status.Rows.Count -eq 5 -and [int](Scalar "select factive from fl_customerpropertyy where fmid = $gid and fmasterindex = $index") -eq 1)
    $g = (Get "/CostCenter?group=$gid").Content
    Check 'list shows the rows as Inactive' (([regex]::Matches($g, '>Inactive</span>')).Count -eq 4)
    Check 'settings page shows the switch on' ((Get "/CostCenter/Settings/$gid").Content -match 'id="inactive"[^>]*checked="checked"')
    SaveSettings $gid 'None' $false | Out-Null
    Check 'switched back: all active again' ([int](Scalar "select count(*) from fl_costcentermaster m join fl_costcenterheader h on h.fheaderid = m.fheaderid where (m.fmasterid = $gid or m.fgrpid = $gid) and h.fstatus <> 1") -eq 0)
    SaveSettings $zeta 'None' $true | Out-Null
    Check 'Inactive on one row: only that row' ([int](Scalar "select fstatus from fl_costcenterheader where fheaderid = $zeta") -eq 0 -and [int](Scalar "select count(*) from fl_costcentermaster m join fl_costcenterheader h on h.fheaderid = m.fheaderid where m.fgrpid = $gid and h.fstatus = 0") -eq 1)

    # ---------------------------------------------------------------- move (frm_accountsearch btn_move)
    function MovePost($ids, $target, $from) {
        $tok = Token (Get "/CostCenter?group=$from").Content
        $a = @("$base/CostCenter/Move", '--data-urlencode', "target=$target", '--data-urlencode', "group=$from", '--data-urlencode', 'size=20', '--data-urlencode', "__RequestVerificationToken=$tok")
        foreach ($i in $ids) { $a += @('--data-urlencode', "ids=$i") }
        Http $a
    }
    function Id($name) { [int](Scalar "select fmasterid from fl_costcentermaster where fname = '$name'") }
    function SeqOk { [int](Scalar "select count(*) from (select fseqid, row_number() over (order by fseqid) rn from fl_costcentermaster where fmasterid <> 0 and fseqid >= 0) x where fseqid <> rn") -eq 0 }
    SaveSettings $zeta 'None' $false | Out-Null
    $t = Token (Get '/CostCenter/Create?parent=1&group=true').Content
    Post '/CostCenter/Create' @{ 'Input.ParentId' = '1'; 'Input.IsGroup' = 'true'; 'Input.Name' = 'WebTest Sort Dest'; 'Input.Code' = 'WSD9'; 'Input.IsActive' = 'true'; __RequestVerificationToken = $t } | Out-Null
    $dest = Id 'WebTest Sort Dest'; $mid = Id 'WebTest Sort Mid'

    # ---------------------------------------------------------------- main search: name or code
    $landing = (Get '/CostCenter').Content
    Check 'main search defaults to "Name or Code"' ($landing -match '<option value="NameOrCode" selected="selected">Name or Code</option>')
    $s = (Get '/CostCenter?q=WSD9&field=NameOrCode').Content
    Check 'Name or Code: the code finds the group' ($s -match 'WebTest Sort Dest' -and $s -match '<option value="NameOrCode" selected="selected">')
    Check 'Name or Code: the name finds it too' ((Get '/CostCenter?q=WebTest%20Sort%20Dest&field=NameOrCode').Content -match 'WebTest Sort Dest')
    Check 'Name only: the code does not match' ((Get '/CostCenter?q=WSD9&field=Name').Content -match 'Nothing matches the search')
    Check 'Code only: the code matches, the choice is kept' (((Get '/CostCenter?q=wsd&field=Code').Content) -match 'WebTest Sort Dest' -and ((Get '/CostCenter?q=wsd&field=Code').Content) -match '<option value="Code" selected="selected">')
    $g = (Get "/CostCenter?group=$gid").Content
    Check 'Move box and button start disabled (enabled once a row is ticked)' ($g -match '<input id="move-target-text"[^>]*disabled' -and $g -match '<button type="submit" class="btn btn-outline-primary" id="move-button" disabled')
    Check 'list: a checkbox per row and a searchable "Move selected to" box listing the groups by name and code ("Name (Code)", id on the option, path as hint)' ($g -match "name=`"ids`" value=`"$zeta`" form=`"move-form`"" -and $g -match 'id="move-target-text" name="targetText" list="move-groups"' -and $g -match "<option value=`"WebTest Sort Dest \(WSD9\)`" data-id=`"$dest`" label=`"[^`"]+`">" -and $g -match "<option value=`"WebTest Sort Group`" data-id=`"$gid`" label=`"[^`"]*`">" -and $g -notmatch "value=`"WebTest Sort Group #")
    # The group typed in the search box ("Name #id") is enough when the hidden id is not filled (no script).
    $tok = Token (Get "/CostCenter?group=$gid").Content
    $r = Http @("$base/CostCenter/Move", '--data-urlencode', "ids=$zeta", '--data-urlencode', "ids=$mid", '--data-urlencode', 'target=0', '--data-urlencode', "targetText=WebTest Sort Dest (WSD9)", '--data-urlencode', "group=$gid", '--data-urlencode', "__RequestVerificationToken=$tok")
    $moved = Db "select fname, fgrpid, fGtype, fseqid from fl_costcentermaster where fmasterid in ($zeta, $mid) order by fseqid"
    $destSeq = [int](Scalar "select fseqid from fl_costcentermaster where fmasterid = $dest")
    Check 'move two rows: parent = the group, fGtype = its type, placed right after it in their order' ($moved.Rows.Count -eq 2 -and @($moved.Rows | Where-Object { $_.fgrpid -ne $dest }).Count -eq 0 -and $moved.Rows[0].fseqid -eq $destSeq + 1 -and $moved.Rows[1].fseqid -eq $destSeq + 2 -and $moved.Rows[0].fname -eq 'WebTest Sort Mid' -and $moved.Rows[0].fGtype -eq [int](Scalar "select fAccounType from fl_costcentermaster where fmasterid = $dest"))
    Check 'after the move: "2 selected rows moved", the destination group shown, sequence still 1..n' ($r.Content -match '2 selected rows moved' -and $r.Content -match 'aria-current="page">WebTest Sort Dest' -and (SeqOk))
    Check 'source group keeps the other rows (Beta, Alpha)' (((SeqOrder $gid) -join '|') -eq 'WebTest Sort Beta|WebTest Sort Alpha') ((SeqOrder $gid) -join '|')
    # Only the code typed (no script): resolved too.
    $tok = Token (Get "/CostCenter?group=1").Content
    $codeOnly = Http @("$base/CostCenter/Move", '--data-urlencode', "ids=$(Id 'WebTest Sort Beta')", '--data-urlencode', 'target=0', '--data-urlencode', 'targetText=wsd9', '--data-urlencode', "group=$gid", '--data-urlencode', "__RequestVerificationToken=$tok")
    Check 'the destination typed as its code alone (wsd9) is resolved' ([int](Scalar "select fgrpid from fl_costcentermaster where fmasterid = $(Id 'WebTest Sort Beta')") -eq $dest) "status $($codeOnly.StatusCode)"
    MovePost @((Id 'WebTest Sort Beta')) $gid $dest | Out-Null
    $r = MovePost @($dest) $gid 1
    $order = @((Db "select fname from fl_costcentermaster where fmasterid in ($gid, $dest, $zeta, $mid, $(Id 'WebTest Sort Beta'), $(Id 'WebTest Sort Alpha')) order by fseqid").Rows | ForEach-Object { $_.fname -replace 'WebTest Sort ', '' })
    Check 'move a group: it follows the target group''s rows with everything in it (Group, Alpha, Beta, Dest, Mid, Zeta)' (($order -join '|') -eq 'Group|Alpha|Beta|Dest|Mid|Zeta' -and [int](Scalar "select fgrpid from fl_costcentermaster where fmasterid = $dest") -eq $gid -and (SeqOk)) ($order -join '|')
    $r = MovePost @($gid) $dest 1
    Check 'a group into its own sub-group: refused' ($r.Content -match 'cannot be moved into itself' -and [int](Scalar "select fgrpid from fl_costcentermaster where fmasterid = $gid") -eq 1)
    $r = MovePost @($dest, (Id 'WebTest Sort Beta')) 1 $gid
    Check 'a group and a record together: Cannot Move Group and Child at Same Time' ($r.Content -match 'Cannot Move Group and Child at Same Time')
    $r = MovePost @((Id 'WebTest Sort Beta')) $gid $gid
    Check 'rows already in the group: refused' ($r.Content -match 'already in that group')
    $r = MovePost @() $dest $gid
    Check 'nothing ticked: Select Account to Move' ($r.Content -match 'Select Account to Move')
    $r = MovePost @((Id 'WebTest Sort Beta')) $zeta $gid
    Check 'a record as the destination: refused (groups only)' ($r.Content -match 'Select the group to move to' -and [int](Scalar "select fgrpid from fl_costcentermaster where fmasterid = $(Id 'WebTest Sort Beta')") -eq $gid)

    # ---------------------------------------------------------------- rights, unknown ids
    Check 'unknown id -> 404' ((Get '/CostCenter/Settings/999999').StatusCode -eq 404)
    $token = Token (Get "/CostCenter/Settings/$gid").Content
    UseJar 'sortadd'; Login 'webtest_sortadd' $pwView | Out-Null
    $noEdit = (Get "/CostCenter?group=$gid").Content
    Check 'without the move right: no checkboxes or Move bar, a posted move refused (403)' ($noEdit -notmatch 'id="move-form"' -and $noEdit -notmatch 'class="form-check-input move-select"' -and (Http @("$base/CostCenter/Move", '--data-urlencode', "ids=$zeta", '--data-urlencode', "target=$gid", '--data-urlencode', "__RequestVerificationToken=$(Token (Get "/CostCenter/Settings/$gid").Content)")).StatusCode -eq 403 -and [int](Scalar "select fgrpid from fl_costcentermaster where fmasterid = $zeta") -eq $dest)
    Check 'without the edit right: no Settings buttons, save refused (403)' ($noEdit -notmatch '/CostCenter/Settings/' -and (Post "/CostCenter/Settings/$gid" @{ sortGroup = 'Name'; inactive = 'false'; __RequestVerificationToken = (Token (Get "/CostCenter/Settings/$gid").Content) }).StatusCode -eq 403 -and "$(Scalar "select fsortgroup from fl_customerpropertyy where fmid = $gid and fmasterindex = $index")" -eq 'None')
}
finally {
    Db $cleanup | Out-Null
    $after = Db $snapshot
    $same = $true; foreach ($col in $before.Columns.ColumnName) { if ("$($before.Rows[0][$col])" -ne "$($after.Rows[0][$col])") { $same = $false; "      changed: $col $($before.Rows[0][$col]) -> $($after.Rows[0][$col])" } }
    Check 'cost center, header and property tables identical after cleanup' $same
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
