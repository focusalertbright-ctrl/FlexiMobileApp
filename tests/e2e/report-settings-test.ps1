# Report › Setting (frm_reportsetting_report.lbl_setting → frm_setting_reportform): the Administrator edits a voucher
# report view's columns (fl_reportvchcolumn) and its Where / Group by / Order by (fl_reportconditionsetting); others
# get neither the button nor the page. Sales Invoice (3000) voucher-wise: reorder, rename, add a text column (HSN code)
# with a width, delete a column, then the report shows it so. The settings and the Administrator's password are
# restored exactly afterwards.
$V = @{ Vind = 3000; Route = '/SalesInvoice'; Users = 9261..9261 }
. (Join-Path $PSScriptRoot 'lib\voucher-parity.ps1')
Db $cleanup | Out-Null

function Table($html) {
    $t = [regex]::Match($html, '(?s)<table[^>]*id="report".*?</table>').Value
    $head = @([regex]::Matches([regex]::Match($t, '(?s)<thead.*?</thead>').Value, '(?s)<th[^>]*>(.*?)</th>') | ForEach-Object { [System.Net.WebUtility]::HtmlDecode(($_.Groups[1].Value -replace '<[^>]+>', '').Trim()) })
    [pscustomobject]@{ Head = @($head | Select-Object -Skip 1); Html = $t }
}
$rowsSql = "select freportid, freportcolumn, faggregate, fconvertion, fquery, fdecimal, fwidth, findex, ftotal, fvisible, falies, fflg, fcolquery, fcol1, fcol2 from fl_reportvchcolumn where fflg = '3000' order by freportid"
$savedRows = Db $rowsSql
$savedCond = Db "select fflg, fwhere, fgroupby, forderby, typewise from fl_reportconditionsetting where fflg = 3000"
$admin = (Db "select pass, confirm_password from fl_user where fmasterid = 1").Rows[0]
$temp = NewPw
$view = (Db "select freportid, freportcolumn, falies from fl_reportvchcolumn where fflg = '3000' and fcol2 = 'voucherwise' order by freportid").Rows

# The settings form as posted: one row per column, in order.
function SettingsPairs($rows, $token, $where = '', $group = '', $order = '') {
    $pairs = @(@('__RequestVerificationToken', $token), @('Input.Mode', 'Voucher'), @('Input.Where', $where), @('Input.GroupBy', $group), @('Input.OrderBy', $order), @('returnUrl', '/Reports/SalesInvoice'))
    for ($i = 0; $i -lt $rows.Count; $i++) {
        $r = $rows[$i]
        foreach ($k in 'Id', 'Column', 'Aggregate', 'Conversion', 'Query', 'Decimal', 'Width', 'Alias', 'Total', 'Visible') { $pairs += , @("Input.Rows[$i].$k", "$($r[$k])") }
    }
    $pairs
}

try {
    $pw = NewUser 9261 'ReportSet' 'Sales Report,view;'
    UseJar 'user'; Login 'webtest_reportset' $pw | Out-Null
    $page = (Get '/Reports/SalesInvoice').Content
    Check 'a user with the report right: the report, no Setting button' ($page -match 'id="report"' -and $page -notmatch '/Reports/SalesInvoice/Settings')
    Check 'a user: the Setting page is refused' ((Get '/Reports/SalesInvoice/Settings').StatusCode -eq 403)

    Db "update fl_user set pass = @p, confirm_password = @p where fmasterid = 1" @{ '@p' = $temp } | Out-Null
    UseJar 'admin'; $login = Login 'Administrator' $temp
    Check 'signed in as the Administrator' ($login.Path -ne '/Account/Login')
    $page = (Get '/Reports/SalesInvoice').Content
    Check 'Administrator: the report has the Setting button' ($page -match 'href="/Reports/SalesInvoice/Settings\?mode=Voucher')
    $set = Get '/Reports/SalesInvoice/Settings?mode=Voucher&returnUrl=%2FReports%2FSalesInvoice'
    $ids = @([regex]::Matches($set.Content, 'name="Input\.Rows\[\d+\]\.Id" value="(\d+)"') | ForEach-Object { [int]$_.Groups[1].Value })
    Check "Setting lists the view's $($view.Count) columns in freportid order" ($set.StatusCode -eq 200 -and ($ids -join ',') -eq (($view | ForEach-Object { $_.freportid }) -join ','))
    Check 'Setting offers the custom header / extra body and view columns' ($set.Content -match 'value="fHSNCode"' -and $set.Content -match 'value="fcustom1"' -and $set.Content -match 'value="fextra1"' -and $set.Content -notmatch '<option value="fbid"')
    Check 'Setting has the Setting2 tab (Where / Group by / Order by)' ($set.Content -match 'name="Input.Where"' -and $set.Content -match 'name="Input.GroupBy"' -and $set.Content -match 'name="Input.OrderBy"')

    # Edit: the last column (Net Amount) first, the second renamed, Roff (fscreenvalue15) deleted, HSN code added at the end.
    $stored = Db "select freportid, freportcolumn, faggregate, fconvertion, isnull(fquery, '') fquery, fdecimal, fwidth, falies, ftotal, fvisible from fl_reportvchcolumn where fflg = '3000' and fcol2 = 'voucherwise' order by freportid"
    $rows = @($stored.Rows | ForEach-Object { @{ Id = $_.freportid; Column = $_.freportcolumn; Aggregate = $_.faggregate; Conversion = $_.fconvertion; Query = $_.fquery; Decimal = $_.fdecimal; Width = $_.fwidth; Alias = $_.falies; Total = $_.ftotal; Visible = $_.fvisible } })
    $roff = $rows | Where-Object { $_.Column -eq 'fscreenvalue15' } | Select-Object -First 1
    $kept = @($rows | Where-Object { $_ -ne $roff })
    $kept = @($kept[-1]) + @($kept[0..($kept.Count - 2)])
    $kept[2].Alias = 'Invoice Number WT'
    $hsn = @{ Id = ''; Column = 'fHSNCode'; Aggregate = 'max'; Conversion = 'false'; Query = ''; Decimal = ''; Width = '150'; Alias = 'HSN WT'; Total = 'yes'; Visible = 'true' }
    $edited = @($kept + , $hsn)

    # Invalid first: a duplicate alias and sum on a text column; nothing changes.
    $bad = @($edited | ForEach-Object { $_.Clone() }); $bad[1].Alias = $bad[0].Alias; $bad[-1].Aggregate = 'sum'
    $r = PostPairs '/Reports/SalesInvoice/Settings' (SettingsPairs $bad (Token $set.Content))
    Check 'a duplicate alias and sum on a text column are refused' ($r.Content -match 'Duplicate data found in Alias column' -and $r.Content -match 'valid Aggregation value') (Errors $r)
    Check 'refused: the settings are unchanged' ([int](Scalar "select count(*) from fl_reportvchcolumn where fflg = '3000' and fcol2 = 'voucherwise'") -eq $view.Count -and [int](Scalar "select count(*) from fl_reportvchcolumn where fflg = '3000' and falies = 'HSN WT'") -eq 0)
    $detailGroup = PostPairs '/Reports/SalesInvoice/Settings' ((SettingsPairs $edited (Token $set.Content) -group 'fprodid') | ForEach-Object { if ($_[0] -eq 'Input.Mode') { , @('Input.Mode', 'Detail') } else { , $_ } })
    Check 'the detail view takes no Group by' ($detailGroup.Content -match 'does not accept Group by') (Errors $detailGroup)

    $r = PostPairs '/Reports/SalesInvoice/Settings' (SettingsPairs $edited (Token $set.Content) -where " and 1 = 1" -order " , InvoiceNo")
    Check 'Save: Updated, back on the Setting page' ($r.Content -match 'Updated' -and $r.Path -match '/Reports/SalesInvoice/Settings') (Errors $r)
    $after = Db "select freportid, freportcolumn, falies, findex, fwidth, fcol1, fcolquery from fl_reportvchcolumn where fflg = '3000' and fcol2 = 'voucherwise' order by freportid"
    $oldIds = @($stored.Rows | ForEach-Object { [int]$_.freportid } | Where-Object { $_ -ne [int]$roff.Id })
    Check 'the rows kept keep their ids in order (lowest first), Roff deleted' ((@($after.Rows | Select-Object -First $oldIds.Count | ForEach-Object { [int]$_.freportid }) -join ',') -eq ($oldIds -join ',') -and [int](Scalar "select count(*) from fl_reportvchcolumn where freportid = $($roff.Id)") -eq 0)
    Check 'the columns are in the new order with findex 1..n' ((@($after.Rows | ForEach-Object { $_.freportcolumn }) -join ',') -eq (@($edited | ForEach-Object { $_.Column }) -join ',') -and (@($after.Rows | ForEach-Object { $_.findex }) -join ',') -eq ((1..$edited.Count) -join ','))
    $new = $after.Rows[$after.Rows.Count - 1]
    Check 'the new column: a new id, String type, fcolquery, width 150' ([int]$new.freportid -gt [int](($oldIds | Measure-Object -Maximum).Maximum) -and $new.fcol1 -eq 'String' -and $new.fcolquery -eq 'fHSNCode' -and $new.fwidth -eq '150' -and $new.falies -eq 'HSN WT')
    $cond = (Db "select fwhere, fgroupby, forderby from fl_reportconditionsetting where fflg = 3000 and typewise = 'voucherwise'").Rows[0]
    Check 'Setting2: Where / Order by saved' ($cond.fwhere -eq 'and 1 = 1' -and $cond.forderby -eq ', InvoiceNo' -and $cond.fgroupby -eq '')

    $report = Table (Get '/Reports/SalesInvoice').Content
    Check 'the report: the new order, the new caption, Roff gone, HSN last' ($report.Head[0] -eq $edited[0].Alias -and $report.Head -contains 'Invoice Number WT' -and $report.Head -notcontains $roff.Alias -and $report.Head[-1] -eq 'HSN WT') ($report.Head -join ' | ')
    Check 'the report: the width applies' ($report.Html -match 'style="min-width:150px">HSN WT')
    # A text column of flview_datareport: each invoice's HSN code (its lines share one here), as the view has it.
    $firstHsn = "$(Scalar "select top 1 fHSNCode from flview_datareport where fvchindex = 3000 and isnull(fHSNCode, '') <> '' order by fbid")".Trim()
    $csv = (Get '/Reports/SalesInvoice/Export?mode=Voucher&format=csv').Content
    Check 'the report (every row, as exported): the HSN column shows the codes' ($firstHsn -ne '' -and $csv -match 'HSN WT' -and $csv -match [regex]::Escape($firstHsn)) $firstHsn
    $detail = (Get '/Reports/SalesInvoice?mode=Detail').Content
    Check 'the report runs in its other views' ($detail -match 'id="report"')
}
finally {
    Db "delete from fl_reportvchcolumn where fflg = '3000'" | Out-Null
    foreach ($row in $savedRows.Rows) {
        $p = @{}; foreach ($c in $savedRows.Columns.ColumnName) { $p["@$c"] = $row[$c] }
        Db "insert into fl_reportvchcolumn (freportid, freportcolumn, faggregate, fconvertion, fquery, fdecimal, fwidth, findex, ftotal, fvisible, falies, fflg, fcolquery, fcol1, fcol2) values (@freportid, @freportcolumn, @faggregate, @fconvertion, @fquery, @fdecimal, @fwidth, @findex, @ftotal, @fvisible, @falies, @fflg, @fcolquery, @fcol1, @fcol2)" $p | Out-Null
    }
    Db "delete from fl_reportconditionsetting where fflg = 3000" | Out-Null
    foreach ($row in $savedCond.Rows) {
        Db "insert into fl_reportconditionsetting (fflg, fwhere, fgroupby, forderby, typewise) values (@a, @b, @c, @d, @e)" @{ '@a' = $row.fflg; '@b' = $row.fwhere; '@c' = $row.fgroupby; '@d' = $row.forderby; '@e' = $row.typewise } | Out-Null
    }
    $now = Db $rowsSql
    $same = $now.Rows.Count -eq $savedRows.Rows.Count
    for ($i = 0; $same -and $i -lt $now.Rows.Count; $i++) { foreach ($c in $now.Columns.ColumnName) { if ("$($now.Rows[$i][$c])" -cne "$($savedRows.Rows[$i][$c])") { $same = $false } } }
    Check 'report settings restored exactly' ($same -and [int](Scalar "select count(*) from fl_reportconditionsetting where fflg = 3000") -eq $savedCond.Rows.Count)
    Db "update fl_user set pass = @p, confirm_password = @c where fmasterid = 1" @{ '@p' = $admin.pass; '@c' = $admin.confirm_password } | Out-Null
    $restored = (Db "select pass, confirm_password from fl_user where fmasterid = 1").Rows[0]
    Check 'Administrator password restored exactly' ($restored.pass -ceq $admin.pass -and $restored.confirm_password -ceq $admin.confirm_password)
    Db $cleanup | Out-Null
    Get-ChildItem $PSScriptRoot -Filter 'jar-*.txt' | Remove-Item
}
"`n$pass passed, $fail failed"
