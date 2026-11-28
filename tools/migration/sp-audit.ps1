param([string]$Root = "E:\Softwares\Tera Coding\Manishee\Manishee", [string]$Out)

$sigRx   = '^\s*(public|private|protected|internal)\s+(static\s+)?(async\s+)?[\w<>\[\],\s]+?\s+(\w+)\s*\('
$rows = New-Object System.Collections.Generic.List[object]

foreach ($f in Get-ChildItem $Root -Filter *.cs | Where-Object { $_.Name -notmatch '\.Designer\.cs$' }) {
    $lines = [System.IO.File]::ReadAllLines($f.FullName)
    for ($i = 0; $i -lt $lines.Length; $i++) {
        if ($lines[$i] -notmatch 'CommandType\.StoredProcedure') { continue }
        if ($lines[$i].TrimStart().StartsWith('//')) { continue }

        # enclosing method
        $method = '?'
        for ($j = $i; $j -ge 0; $j--) { if ($lines[$j] -match $sigRx) { $method = $Matches[4]; break } }

        # scan forward to execution
        $sp = $null; $params = [ordered]@{}; $exec = '?'
        for ($b = $i; $b -ge [Math]::Max(0, $i - 6); $b--) {
            if ($lines[$b] -match 'new SqlCommand\(\s*"\[?(?:dbo\]?\.\[?)?(\w+)\]?"\s*,') { $sp = $Matches[1]; break }
        }
        for ($k = $i; $k -lt [Math]::Min($i + 800, $lines.Length); $k++) {
            $l = $lines[$k]
            if ($l.TrimStart().StartsWith('//')) { continue }
            if (-not $sp -and $l -match 'CommandText\s*=\s*(.+);') {
                $t = $Matches[1].Trim()
                if ($t -match '^"\[?dbo\]?\.?\[?(\w+)\]?"$') { $sp = $Matches[1] }
                elseif ($t -match '^"\[dbo\]\.\[(\w+)([^\]]+)\]"$') { $sp = "$($Matches[1]) !! malformed name '$($Matches[1])$($Matches[2])'" }
                else { $sp = "(dynamic) " + ($t -replace '"', '') }
            }
            if ($l -match 'Parameters\.AddWithValue\(\s*"(@\w+)"') { if (-not $params.Contains($Matches[1])) { $params[$Matches[1]] = 'in' } }
            if ($l -match 'Parameters\.Add\(\s*"(@\w+)"\s*,\s*(?:System\.Data\.)?SqlDbType\.(\w+)(\s*,\s*(-?\d+))?') {
                $n = $Matches[1]; $ty = $Matches[2]; if ($Matches[4]) { $ty += "($($Matches[4]))" }
                if (-not $params.Contains($n)) { $params[$n] = "in:$ty" }
                if ($l -match '\)\.Direction\s*=\s*(?:System\.Data\.)?ParameterDirection\.(\w+)') {
                    $params[$n] = ($Matches[1].ToLower() -replace 'returnvalue','return') + ":$ty"
                }
            }
            if ($l -match '"(@\w+)"\]\.Direction\s*=\s*ParameterDirection\.(\w+)') {
                $n = $Matches[1]; $d = $Matches[2].ToLower() -replace 'returnvalue','return'
                $ty = if ($params.Contains($n)) { ($params[$n] -split ':')[1] } else { $null }
                $params[$n] = if ($ty) { "${d}:$ty" } else { $d }
            }
            if ($l -match '(\w+)\.Direction\s*=\s*ParameterDirection\.ReturnValue') { $params['(return)'] = 'return' }
            if ($l -match '\.(ExecuteNonQuery|ExecuteReader|ExecuteScalar)\(|\.Fill\(') {
                $exec = if ($Matches[1]) { $Matches[1] } else { 'Fill' }; break
            }
        }
        $pstr = ($params.GetEnumerator() | ForEach-Object { if ($_.Value -eq 'in') { $_.Key } else { "$($_.Key) [$($_.Value)]" } }) -join ', '
        $rows.Add([pscustomobject]@{ File = $f.Name; Line = $i + 1; Method = $method; SP = $sp; Exec = $exec; Params = $pstr })
    }
}

# inline SQL stats per file
$inline = foreach ($f in Get-ChildItem $Root -Filter *.cs | Where-Object { $_.Name -notmatch '\.Designer\.cs$' }) {
    $txt = [System.IO.File]::ReadAllLines($f.FullName) | Where-Object { -not $_.TrimStart().StartsWith('//') }
    $q   = @($txt | Where-Object { $_ -match '"\s*(select|insert|update|delete|exec|truncate|alter|create|drop)\s' -and $_ -notmatch 'MessageBox' })
    $cat = @($q | Where-Object { $_ -match '"\s*\+\s*\w|\w\s*\+\s*"' })
    if ($q.Count) { [pscustomobject]@{ File = $f.Name; InlineSql = $q.Count; Concatenated = $cat.Count } }
}

$rows   | Export-Csv "$Out\sp-calls.csv" -NoTypeInformation -Encoding UTF8
$inline | Sort-Object InlineSql -Descending | Export-Csv "$Out\inline-sql.csv" -NoTypeInformation -Encoding UTF8
"SP rows: $($rows.Count)  distinct named: $(($rows | Where-Object { $_.SP -and $_.SP -notlike '(dynamic)*' } | Select-Object -Unique SP).Count)  dynamic: $(($rows | Where-Object { $_.SP -like '(dynamic)*' }).Count)  noname: $(($rows | Where-Object { -not $_.SP }).Count)"
"Inline SQL lines: $(($inline | Measure-Object InlineSql -Sum).Sum)  concatenated: $(($inline | Measure-Object Concatenated -Sum).Sum)"
