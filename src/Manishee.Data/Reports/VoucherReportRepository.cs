using System.Data.Common;
using System.Globalization;
using Dapper;
using Manishee.Data.Common;
using Manishee.Data.Connections;
using Manishee.Domain.Masters;
using Manishee.Domain.Reports;
using Manishee.Domain.Vouchers;

namespace Manishee.Data.Reports;

/// <summary>A master offered as a report filter; groups are listed too (a group includes everything below it).</summary>
public sealed record ReportFilterOption(int Id, string Name, bool IsGroup);

/// <summary>Read side of the desktop's voucher report (frm_reportsetting_report, Ireportvchcolumn).</summary>
public interface IVoucherReportRepository
{
    /// <summary>The columns of one view of a voucher type's report (fl_reportvchcolumn, fflg = type, fcol2 = view).</summary>
    Task<IReadOnlyList<VoucherReportColumn>> ColumnsAsync(int voucherIndex, VoucherReportMode mode, CancellationToken ct = default);

    /// <summary>
    /// The lines reported on: the rows flview_datareport gives the desktop (product lines with their screen data and
    /// the voucher's footer), approved (or only suspended, <see cref="VoucherReportFilter.SuspendedOnly"/>), dated within
    /// the range unless <paramref name="allDates"/>. <paramref name="texts"/> are further text columns to read (from
    /// <see cref="SourceColumnsAsync"/>) into <see cref="VoucherReportLine.Texts"/>.
    /// </summary>
    Task<IReadOnlyList<VoucherReportLine>> LinesAsync(VoucherDefinition type, VoucherReportFilter filter, bool allDates, CancellationToken ct = default,
        IReadOnlyList<ReportSourceColumn>? texts = null);

    /// <summary>
    /// The columns a voucher type's report can show (the Column Name list of frm_setting_reportform): flview_datareport
    /// joined to fl_customheaderN and fl_extrabodyN, without the ids the desktop leaves out.
    /// </summary>
    Task<IReadOnlyList<ReportSourceColumn>> SourceColumnsAsync(int voucherIndex, CancellationToken ct = default);

    /// <summary>A view's settings rows as stored (freportid order) and its Where / Group by / Order by (fl_reportconditionsetting).</summary>
    Task<VoucherReportSettingsInput> SettingsAsync(int voucherIndex, VoucherReportMode mode, CancellationToken ct = default);

    /// <summary>
    /// Saves a view's settings in one transaction, as frm_setting_reportform.btn_save_Click does: rows keep the
    /// freportids in display order (lowest first), rows added get new ids after them, rows removed are deleted, each
    /// row's findex is its position; the conditions row is updated (or added).
    /// </summary>
    Task SaveSettingsAsync(int voucherIndex, VoucherReportMode mode, IReadOnlyList<VoucherReportSettingSave> rows,
        string where, string groupBy, string orderBy, CancellationToken ct = default);

    /// <summary>
    /// A filter dropdown's choices, taken from what the report covers: the masters on the lines of this voucher type,
    /// period and status that pass the other filters (not the field's own), plus the groups above them so a group can
    /// still be chosen, plus the current choice. Groups first, then by name.
    /// </summary>
    Task<IReadOnlyList<ReportFilterOption>> OptionsAsync(VoucherDefinition type, VoucherReportFilter filter, bool allDates,
        ReportFilterField field, CancellationToken ct = default);
}

public enum ReportMaster { Account, Product, CostCenter, Warehouse }

/// <summary>The report's master filters: the fl_data column each narrows.</summary>
public enum ReportFilterField { Debit, Credit, Product, CostCenter, Warehouse }

public sealed class VoucherReportRepository(ICompanyConnectionFactory connections) : IVoucherReportRepository
{
    private static string Table(ReportMaster master) => master switch
    {
        ReportMaster.Account => "fl_customermaster", ReportMaster.Product => "fl_productmaster",
        ReportMaster.CostCenter => "fl_costcentermaster", _ => "fl_warehouse"
    };

    public async Task<IReadOnlyList<VoucherReportColumn>> ColumnsAsync(int voucherIndex, VoucherReportMode mode, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var rows = await conn.QueryAsync<(int Id, string Name, string Label, string Index, string Total, string Visible, string Type, string Decimals, string Width)>(
            new CommandDefinition("""
                SELECT freportid, ISNULL(freportcolumn, ''), ISNULL(falies, ''), ISNULL(CAST(findex AS varchar(20)), '0'), ISNULL(ftotal, ''),
                       ISNULL(fvisible, ''), ISNULL(fcol1, ''), ISNULL(CAST(fdecimal AS varchar(20)), ''), ISNULL(fwidth, '')
                FROM fl_reportvchcolumn WHERE fflg = @Type AND fcol2 = @Mode ORDER BY freportid
                """, new { Type = voucherIndex, Mode = VoucherReportModes.Key(mode) }, cancellationToken: ct));
        return rows.Where(r => r.Name.Trim().Length > 0).Select(r => new VoucherReportColumn(
            r.Id, r.Name.Trim(), r.Label.Trim().Length > 0 ? r.Label.Trim() : r.Name.Trim(),
            int.TryParse(r.Index, out var i) ? i : 0,
            r.Total.Trim().Equals("yes", StringComparison.OrdinalIgnoreCase),
            !r.Visible.Trim().Equals("false", StringComparison.OrdinalIgnoreCase),
            r.Type.Trim(),
            int.TryParse(r.Decimals, out var d) ? d : null,
            int.TryParse(r.Width.Trim(), out var w) && w > 0 ? w : null)).ToList();
    }

    /// <summary>The voucher type's custom header and extra body tables, when the company has them (fl_customheader1, fl_extrabody1, ...).</summary>
    private static async Task<(bool Header, bool Extra)> CustomTablesAsync(DbConnection conn, int voucherIndex, CancellationToken ct)
    {
        var found = (await conn.QueryAsync<string>(new CommandDefinition(
            "SELECT name FROM sys.tables WHERE name IN (@Header, @Extra)",
            new { Header = "fl_customheader" + voucherIndex, Extra = "fl_extrabody" + voucherIndex }, cancellationToken: ct))).ToList();
        return (found.Contains("fl_customheader" + voucherIndex, StringComparer.OrdinalIgnoreCase),
            found.Contains("fl_extrabody" + voucherIndex, StringComparer.OrdinalIgnoreCase));
    }

    public async Task<IReadOnlyList<ReportSourceColumn>> SourceColumnsAsync(int voucherIndex, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var (header, extra) = await CustomTablesAsync(conn, voucherIndex, ct);
        // The desktop reads the columns off "flview_datareport inner join fl_customheaderN ... inner join fl_extrabodyN"
        // with no rows; each table is read on its own here so the source of every column is known.
        var columns = new List<ReportSourceColumn>();
        async Task Read(string table, ReportColumnSource source)
        {
            await using var reader = await conn.ExecuteReaderAsync(new CommandDefinition($"SELECT TOP 0 * FROM {table}", cancellationToken: ct));
            for (var i = 0; i < reader.FieldCount; i++)
            {
                var name = reader.GetName(i);
                if (name.Length > 0 && !VoucherReportSettingOptions.Hidden.Contains(name) && columns.All(c => !c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                    columns.Add(new ReportSourceColumn(name, reader.GetFieldType(i).Name, source));
            }
        }
        await Read("flview_datareport", ReportColumnSource.View);
        if (header)
            await Read("fl_customheader" + voucherIndex, ReportColumnSource.CustomHeader);
        if (extra)
            await Read("fl_extrabody" + voucherIndex, ReportColumnSource.ExtraBody);
        return columns;
    }

    public async Task<VoucherReportSettingsInput> SettingsAsync(int voucherIndex, VoucherReportMode mode, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var args = new { Type = voucherIndex, Mode = VoucherReportModes.Key(mode) };
        var rows = await conn.QueryAsync<VoucherReportSettingRow>(new CommandDefinition("""
            SELECT freportid AS Id, LTRIM(RTRIM(ISNULL(freportcolumn, ''))) AS [Column], LTRIM(RTRIM(ISNULL(faggregate, ''))) AS Aggregate,
                   LTRIM(RTRIM(ISNULL(fconvertion, ''))) AS Conversion, ISNULL(fquery, '') AS Query, LTRIM(RTRIM(ISNULL(fdecimal, ''))) AS [Decimal],
                   LTRIM(RTRIM(ISNULL(fwidth, ''))) AS Width, LTRIM(RTRIM(ISNULL(falies, ''))) AS Alias, LTRIM(RTRIM(ISNULL(ftotal, ''))) AS Total,
                   LTRIM(RTRIM(ISNULL(fvisible, ''))) AS Visible
            FROM fl_reportvchcolumn WHERE fflg = @Type AND fcol2 = @Mode ORDER BY freportid
            """, args, cancellationToken: ct));
        var condition = await conn.QueryFirstOrDefaultAsync<(string Where, string GroupBy, string OrderBy)>(new CommandDefinition("""
            SELECT TOP 1 ISNULL(fwhere, ''), ISNULL(fgroupby, ''), ISNULL(forderby, '')
            FROM fl_reportconditionsetting WHERE fflg = @Type AND typewise = @Mode
            """, args, cancellationToken: ct));
        return new VoucherReportSettingsInput
        {
            Mode = mode, Rows = rows.AsList(), Where = condition.Where ?? "", GroupBy = condition.GroupBy ?? "", OrderBy = condition.OrderBy ?? ""
        };
    }

    public async Task SaveSettingsAsync(int voucherIndex, VoucherReportMode mode, IReadOnlyList<VoucherReportSettingSave> rows,
        string where, string groupBy, string orderBy, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        var key = VoucherReportModes.Key(mode);
        // fflg is varchar in fl_reportvchcolumn (the desktop passes the type as text).
        var type = voucherIndex.ToString(CultureInfo.InvariantCulture);
        var existing = (await conn.QueryAsync<int>(new CommandDefinition(
            "SELECT freportid FROM fl_reportvchcolumn WITH (UPDLOCK, HOLDLOCK) WHERE fflg = @Type AND fcol2 = @Mode",
            new { Type = type, Mode = key }, tx, cancellationToken: ct))).ToHashSet();
        // The desktop's Up / Down swap a row's values and leave the ids in place: the rows kept take the ids they
        // had, lowest first in display order; new rows follow with new ids.
        var kept = rows.Where(r => r.Id is { } id && existing.Contains(id)).Select(r => r.Id!.Value).Distinct().Order().ToList();
        foreach (var id in existing.Except(kept))
            await conn.ExecuteAsync(new CommandDefinition("DELETE FROM fl_reportvchcolumn WHERE freportid = @Id", new { Id = id }, tx, cancellationToken: ct));
        for (var i = 0; i < rows.Count; i++)
        {
            var r = rows[i];
            var args = new
            {
                Column = r.Column, r.Aggregate, r.Conversion, r.Query, r.Decimal, r.Width, Index = r.Index.ToString(CultureInfo.InvariantCulture),
                r.Total, r.Visible, r.Alias, Type = type, ColQuery = r.Column, Col1 = r.DataType, Col2 = key, Id = i < kept.Count ? kept[i] : 0
            };
            if (i < kept.Count)
                await conn.ExecuteAsync(new CommandDefinition("""
                    UPDATE fl_reportvchcolumn SET freportcolumn = @Column, faggregate = @Aggregate, fconvertion = @Conversion, fquery = @Query,
                        fdecimal = @Decimal, fwidth = @Width, findex = @Index, ftotal = @Total, fvisible = @Visible, falies = @Alias,
                        fflg = @Type, fcolquery = @ColQuery, fcol1 = @Col1, fcol2 = @Col2
                    WHERE freportid = @Id
                    """, args, tx, cancellationToken: ct));
            else
                // Insertfl_reportvchcolumn: the next freportid over the whole table.
                await conn.ExecuteAsync(new CommandDefinition("""
                    INSERT INTO fl_reportvchcolumn (freportid, freportcolumn, faggregate, fconvertion, fquery, fdecimal, fwidth, findex, ftotal, fvisible,
                        falies, fflg, fcolquery, fcol1, fcol2)
                    SELECT ISNULL(MAX(freportid), 0) + 1, @Column, @Aggregate, @Conversion, @Query, @Decimal, @Width, @Index, @Total, @Visible,
                        @Alias, @Type, @ColQuery, @Col1, @Col2
                    FROM fl_reportvchcolumn WITH (UPDLOCK, HOLDLOCK)
                    """, args, tx, cancellationToken: ct));
        }
        // Updatefl_reportconditionsetting (the desktop creates the row with the report; added here when missing).
        await conn.ExecuteAsync(new CommandDefinition("""
            UPDATE fl_reportconditionsetting SET fwhere = @Where, fgroupby = @GroupBy, forderby = @OrderBy WHERE fflg = @Type AND typewise = @Mode;
            IF @@ROWCOUNT = 0
                INSERT INTO fl_reportconditionsetting (fflg, fwhere, fgroupby, forderby, typewise) VALUES (@Type, @Where, @GroupBy, @OrderBy, @Mode);
            """, new { Type = voucherIndex, Where = where, GroupBy = groupBy, OrderBy = orderBy, Mode = key }, tx, cancellationToken: ct));
        await tx.CommitAsync(ct);
    }

    private static (string Column, ReportMaster Master, string Name, int Id) Field(ReportFilterField field, VoucherReportFilter filter) => field switch
    {
        ReportFilterField.Debit => ("fdebitacc", ReportMaster.Account, "fdebit", filter.DebitId),
        ReportFilterField.Credit => ("fcreditacc", ReportMaster.Account, "fcredit", filter.CreditId),
        ReportFilterField.Product => ("fprodid", ReportMaster.Product, "fprod", filter.ProductId),
        ReportFilterField.CostCenter => ("fcostcenter", ReportMaster.CostCenter, "fcc", filter.CostCenterId),
        _ => ("fwarehouse", ReportMaster.Warehouse, "fwh", filter.WarehouseId)
    };

    /// <summary>
    /// The conditions selecting the reported lines of fl_data d (joined to fl_header h and fl_screendata s): type,
    /// status, dates and the master filters, except <paramref name="skip"/> (a dropdown lists choices without its own filter).
    /// </summary>
    private static (List<string> Ctes, List<string> Where, DynamicParameters Args) Conditions(VoucherDefinition type, VoucherReportFilter filter,
        bool allDates, ReportFilterField? skip = null)
    {
        var p = new DynamicParameters();
        p.Add("@Type", type.Index);
        // flview_datareport.suspendflg: 0 Approved, 1 Suspended, 2 deleted, 3 transaction import; the desktop's
        // "suspendflg not in('2', 'Suspended' | 'Approved', 'transaction import')".
        var status = filter.SuspendedOnly ? "d.fsuspendflg NOT IN (0, 2, 3)" : "d.fsuspendflg NOT IN (1, 2, 3)";
        var where = new List<string> { "d.fvchindex = @Type", status, "d.ffirstrowflag <> 2" };
        if (!allDates)
        {
            where.Add("d.fdate >= @From AND d.fdate <= @To");
            p.Add("@From", filter.From.Date, System.Data.DbType.Date);
            p.Add("@To", filter.To.Date, System.Data.DbType.Date);
        }
        // A chosen master includes its whole subtree (ICommonFunctions.LoadChainGroupForReport).
        var ctes = new List<string>();
        foreach (var field in Enum.GetValues<ReportFilterField>())
        {
            var (column, master, name, id) = Field(field, filter);
            if (id <= 0 || field == skip) continue;
            p.Add("@" + name, id);
            ctes.Add($"""
                {name} AS (SELECT fmasterid FROM {Table(master)} WHERE fmasterid = @{name}
                    UNION ALL SELECT m.fmasterid FROM {Table(master)} m JOIN {name} t ON m.fgrpid = t.fmasterid WHERE m.fmasterid <> m.fgrpid AND m.fmasterid <> 0)
                """);
            where.Add($"d.{column} IN (SELECT fmasterid FROM {name})");
        }
        return (ctes, where, p);
    }

    public async Task<IReadOnlyList<ReportFilterOption>> OptionsAsync(VoucherDefinition type, VoucherReportFilter filter, bool allDates,
        ReportFilterField field, CancellationToken ct = default)
    {
        var (column, master, _, selected) = Field(field, filter);
        var (ctes, where, p) = Conditions(type, filter, allDates, skip: field);
        p.Add("@Selected", selected);
        var table = Table(master);
        // used: the masters on the reported lines; chain: those and every group above them.
        ctes.Add($"""
            used AS (SELECT DISTINCT d.{column} AS id FROM fl_data d JOIN fl_header h ON h.hid = d.fhid JOIN fl_screendata s ON s.fscreenid = d.fbid
                WHERE {string.Join(" AND ", where)})
            """);
        ctes.Add($"""
            chain AS (SELECT m.fmasterid, m.fgrpid FROM {table} m JOIN used u ON m.fmasterid = u.id
                UNION ALL SELECT g.fmasterid, g.fgrpid FROM {table} g JOIN chain c ON g.fmasterid = c.fgrpid WHERE c.fgrpid <> c.fmasterid AND g.fmasterid <> 0)
            """);
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        // Master Settings › Search by Name / Code: the master's choices by name, or "Code (Name)" in code order.
        var byCode = (await MasterSearchSql.ModesAsync(conn, ct)).ByCode(master switch
        {
            ReportMaster.Account => SearchMaster.Account, ReportMaster.Product => SearchMaster.Product,
            ReportMaster.CostCenter => SearchMaster.CostCenter, _ => SearchMaster.Warehouse
        });
        var sql = $"""
            WITH {string.Join(", ", ctes)}
            SELECT fmasterid AS Id, {MasterSearchSql.TextSql(byCode, "fname", "fcode")} AS Name, CAST(CASE WHEN fIsGrp = 1 THEN 1 ELSE 0 END AS bit) AS IsGroup
            FROM {table}
            WHERE fmasterid <> 0 AND (fmasterid IN (SELECT fmasterid FROM chain) OR fmasterid = @Selected)
            ORDER BY CASE WHEN fIsGrp = 1 THEN 0 ELSE 1 END, {MasterSearchSql.OrderSql(byCode, "fname", "fcode")}
            OPTION (MAXRECURSION 200)
            """;
        var rows = await conn.QueryAsync<ReportFilterOption>(new CommandDefinition(sql, p, cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<VoucherReportLine>> LinesAsync(VoucherDefinition type, VoucherReportFilter filter, bool allDates, CancellationToken ct = default,
        IReadOnlyList<ReportSourceColumn>? texts = null)
    {
        var (ctes, where, p) = Conditions(type, filter, allDates);
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);

        // Text columns of the settings: read from where SourceColumnsAsync found them (names checked against the
        // tables, so they are safe to quote), as _t_N.
        texts ??= [];
        var (hasHeader, hasExtra) = texts.Count > 0 ? await CustomTablesAsync(conn, type.Index, ct) : (false, false);
        texts = texts.Where(t => t.Source == ReportColumnSource.View || (t.Source == ReportColumnSource.CustomHeader ? hasHeader : hasExtra)).ToList();
        string Quote(string name) => "[" + name.Replace("]", "]]") + "]";
        string TextSql(ReportSourceColumn t, int i) => t.Source switch
        {
            ReportColumnSource.View => $"v.{Quote(t.Name)}",
            ReportColumnSource.CustomHeader => $"ch.{Quote(t.Name)}",
            _ => $"eb.{Quote(t.Name)}"
        } + $" AS _t_{i}";
        var textSelect = string.Concat(texts.Select((t, i) => ", " + TextSql(t, i)));
        var textJoins = (texts.Any(t => t.Source == ReportColumnSource.View) ? " OUTER APPLY (SELECT TOP 1 * FROM flview_datareport vr WHERE vr.fbid = d.fbid) v" : "")
            + (texts.Any(t => t.Source == ReportColumnSource.CustomHeader) ? $" LEFT JOIN fl_customheader{type.Index} ch ON ch.fcustomid = d.fhid" : "")
            + (texts.Any(t => t.Source == ReportColumnSource.ExtraBody) ? $" LEFT JOIN fl_extrabody{type.Index} eb ON eb.feid = d.fbid" : "");

        var footer = string.Join(", ", Enumerable.Range(0, 17).SelectMany(i => new[] { $"f.fscreenper{i} AS _f_fscreenper{i}", $"f.fscreenvalue{i} AS _f_fscreenvalue{i}" }));
        var sql = (ctes.Count > 0 ? "WITH " + string.Join(", ", ctes) + " " : "") + $"""
            SELECT d.fhid AS _hid, d.fbid AS _bid, d.fseqid AS _seq, d.fvoucherno AS _no, d.fdate AS _date, d.fsuspendflg AS _status,
                   d.ffirstrowflag AS _first, h.fcustomerorderno AS _orderno,
                   d.fdebitacc AS _debit, (SELECT fname FROM fl_customermaster WHERE fmasterid = d.fdebitacc) AS _debitname,
                   d.fcreditacc AS _credit, (SELECT fname FROM fl_customermaster WHERE fmasterid = d.fcreditacc) AS _creditname,
                   d.fprodid AS _prod, (SELECT fname FROM fl_productmaster WHERE fmasterid = d.fprodid) AS _prodname,
                   d.fcostcenter AS _cc, (SELECT fname FROM fl_costcentermaster WHERE fmasterid = d.fcostcenter) AS _ccname,
                   d.fwarehouse AS _wh, (SELECT fname FROM fl_warehouse WHERE fmasterid = d.fwarehouse) AS _whname,
                   {footer}{textSelect}, d.*, s.*
            FROM fl_data d
            JOIN fl_header h ON h.hid = d.fhid
            JOIN fl_screendata s ON s.fscreenid = d.fbid
            LEFT JOIN fl_screenfooter f ON f.fscreenid = h.hid{textJoins}
            WHERE {string.Join(" AND ", where)}
            OPTION (MAXRECURSION 200)
            """;

        await using var reader = await conn.ExecuteReaderAsync(new CommandDefinition(sql, p, cancellationToken: ct));
        var lines = new List<VoucherReportLine>();
        var names = Enumerable.Range(0, reader.FieldCount).Select(reader.GetName).ToArray();
        while (await reader.ReadAsync(ct))
        {
            var values = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            object? Raw(string name) { var i = Array.IndexOf(names, name); return i < 0 || reader.IsDBNull(i) ? null : reader.GetValue(i); }
            int Int(string name) => Raw(name) is { } v ? Convert.ToInt32(v, CultureInfo.InvariantCulture) : 0;
            string Str(string name) => Convert.ToString(Raw(name), CultureInfo.InvariantCulture)?.Trim() ?? "";
            for (var i = 0; i < names.Length; i++)
            {
                if (reader.IsDBNull(i)) continue;
                var name = names[i].StartsWith("_f_", StringComparison.Ordinal) ? names[i][3..] : names[i];
                if (names[i].StartsWith('_') && !names[i].StartsWith("_f_", StringComparison.Ordinal)) continue;
                // Numeric columns only; on repeated names (fl_data / fl_screendata fscreenid) the first wins.
                var value = reader.GetValue(i);
                if (value is double or float or decimal or int or long or short or byte && !values.ContainsKey(name))
                    values[name] = Convert.ToDouble(value, CultureInfo.InvariantCulture);
            }
            var lineTexts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (var t = 0; t < texts.Count; t++)
                lineTexts[texts[t].Name] = Raw("_t_" + t) switch
                {
                    null => "",
                    DateTime date => date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                    var v => Convert.ToString(v, CultureInfo.InvariantCulture)?.Trim() ?? ""
                };
            lines.Add(new VoucherReportLine
            {
                HeaderId = Int("_hid"), LineId = Int("_bid"), Sequence = Int("_seq"), Number = Str("_no"),
                Date = Raw("_date") is DateTime dt ? dt : DateTime.MinValue, Status = Int("_status"), IsFirst = Int("_first") == 0,
                OrderNo = Str("_orderno"),
                Debit = (Int("_debit"), Str("_debitname")), Credit = (Int("_credit"), Str("_creditname")),
                Product = (Int("_prod"), Str("_prodname")), CostCenter = (Int("_cc"), Str("_ccname")), Warehouse = (Int("_wh"), Str("_whname")),
                Values = values, Texts = lineTexts
            });
        }
        return lines;
    }
}
