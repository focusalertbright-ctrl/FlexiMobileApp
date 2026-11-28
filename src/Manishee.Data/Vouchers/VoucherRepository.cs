using Dapper;
using Manishee.Data.Common;
using Manishee.Data.Connections;
using Manishee.Domain.Vouchers;

namespace Manishee.Data.Vouchers;

/// <summary>Read side of frm_salinv: settings, register and stored vouchers (ICommonFunctions.GetDataScreenExtra / Getscreenfooter / Getcustom / Getheader).</summary>
public interface IVoucherRepository
{
    Task<IReadOnlyList<FinancialYear>> FinancialYearsAsync(CancellationToken ct = default);

    /// <summary>The company's working year (fl_companydetails.ffyear, set in Financial Master).</summary>
    Task<int> CurrentFinancialYearAsync(CancellationToken ct = default);

    Task<VoucherSettings> SettingsAsync(int voucherIndex, CancellationToken ct = default);

    /// <summary>
    /// ICommonFunctions.GetVoucherName for every voucher type: fl_salesinvoicetransactionsettings.fTitle by fvoucherindex
    /// (the captions Form1 gives the voucher menu items and their reports). Empty titles are left out.
    /// </summary>
    Task<IReadOnlyDictionary<int, string>> VoucherTitlesAsync(CancellationToken ct = default);
    Task<VoucherPage> ListAsync(VoucherDefinition type, int financialYearId, string? search, int page, int pageSize, CancellationToken ct = default);
    Task<StoredVoucher?> GetAsync(VoucherDefinition type, int id, CancellationToken ct = default);

    /// <summary>
    /// frm_salinv btn_prev / btn_next: the voucher before and after <paramref name="id"/> in the year (register order: date,
    /// then id). A new voucher (id 0) has the year's last voucher before it and nothing after it.
    /// </summary>
    Task<(int? Previous, int? Next)> NeighboursAsync(VoucherDefinition type, int financialYearId, int id, CancellationToken ct = default);

    /// <summary>Every voucher of the type in the year, in register order (date, then id): Resave Voucher's list.</summary>
    Task<IReadOnlyList<VoucherNumberItem>> NumbersAsync(VoucherDefinition type, int financialYearId, CancellationToken ct = default);
}

public sealed class VoucherRepository(ICompanyConnectionFactory connections) : IVoucherRepository
{
    /// <summary>Rows of a voucher that frm_salinv shows: not round-off postings (2), not deleted (fsuspendflg 2).</summary>
    private const string ShownRows = "d.ffirstrowflag <> 2 AND d.fsuspendflg <> 2";

    public async Task<IReadOnlyList<FinancialYear>> FinancialYearsAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var rows = await conn.QueryAsync<FinancialYear>(new CommandDefinition(
            "SELECT fmasterid AS Id, fname AS Name, fstdate AS Start, fenddt AS [End] FROM fl_finacialyear WHERE fmasterid <> 0 ORDER BY fstdate DESC",
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<int> CurrentFinancialYearAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteScalarAsync<int?>(new CommandDefinition(
            "SELECT ffyear FROM fl_companydetails WHERE fmasterid = 1", cancellationToken: ct)) ?? 0;
    }

    public async Task<VoucherSettings> SettingsAsync(int voucherIndex, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var transaction = await RowAsync(conn, "SELECT * FROM fl_salesinvoicetransactionsettings WHERE fvoucherindex = @V", voucherIndex, ct);
        var footer = await RowAsync(conn, "SELECT * FROM fl_salesinvoicefootersettings WHERE fvoucherindex = @V", voucherIndex, ct);
        return VoucherSettings.Parse(transaction, footer);
    }

    public async Task<IReadOnlyDictionary<int, string>> VoucherTitlesAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var rows = await conn.QueryAsync<(int Index, string? Title)>(new CommandDefinition(
            "SELECT fvoucherindex, fTitle FROM fl_salesinvoicetransactionsettings", cancellationToken: ct));
        var titles = new Dictionary<int, string>();
        foreach (var (index, title) in rows)
            if (!string.IsNullOrWhiteSpace(title))
                titles.TryAdd(index, title.Trim());
        return titles;
    }

    public async Task<VoucherPage> ListAsync(VoucherDefinition type, int financialYearId, string? search, int page, int pageSize, CancellationToken ct = default)
    {
        var party = type.PartyIsDebit ? "d.fdebitacc" : "d.fcreditacc";
        var where = $"d.fvchindex = @Type AND d.ffinid = @Year AND d.ffirstrowflag = 0 AND d.fsuspendflg <> 2";
        if (!string.IsNullOrWhiteSpace(search))
            where += " AND (d.fvoucherno LIKE @Search ESCAPE '\\' OR c.fname LIKE @Search ESCAPE '\\')";
        var args = new
        {
            Type = type.Index, Year = financialYearId,
            Search = "%" + MasterSql.EscapeLike(search?.Trim() ?? "") + "%",
            Skip = (Math.Max(page, 1) - 1) * pageSize, Take = pageSize
        };

        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var from = $"""
            FROM fl_data d
            JOIN fl_header h ON h.hid = d.fhid
            LEFT JOIN fl_customermaster c ON c.fmasterid = {party}
            LEFT JOIN fl_screenfooter f ON f.fscreenid = h.hid
            LEFT JOIN fl_user u ON u.fmasterid = h.fuserid
            LEFT JOIN fl_currency cu ON cu.currid = h.fcurrency
            WHERE {where}
            """;
        // Journal kind: the stored net is 0; the amount is the lines' debits (or credits, when larger: opening balance), each
        // row holding credit − debit in fdebitamount.
        var net = type.Kind == VoucherKind.Journal
            ? """
              (SELECT CASE WHEN SUM(CASE WHEN x.fdebitamount < 0 THEN -x.fdebitamount ELSE 0 END) >= SUM(CASE WHEN x.fdebitamount > 0 THEN x.fdebitamount ELSE 0 END)
                           THEN SUM(CASE WHEN x.fdebitamount < 0 THEN -x.fdebitamount ELSE 0 END) ELSE SUM(CASE WHEN x.fdebitamount > 0 THEN x.fdebitamount ELSE 0 END) END
               FROM fl_data x WHERE x.fhid = h.hid AND x.fvchindex = @Type AND x.fsuspendflg <> 2 AND x.ffirstrowflag <> 2)
              """
            : "ISNULL(f.fscreenvalue16, ABS(h.finvoicetot))";
        var total = await conn.ExecuteScalarAsync<int>(new CommandDefinition($"SELECT COUNT(*) {from}", args, cancellationToken: ct));
        var items = await conn.QueryAsync<VoucherListItem>(new CommandDefinition($"""
            SELECT h.hid AS Id, d.fvoucherno AS Number, d.fdate AS Date, ISNULL(c.fname, '') AS Party,
                   ISNULL({net}, 0) AS Net, LTRIM(RTRIM(ISNULL(cu.currName, ''))) AS Currency, d.fsuspendflg AS Status,
                   h.creationtime AS CreatedOn, ISNULL(u.fname, '') AS CreatedBy
            {from}
            ORDER BY d.fdate DESC, h.hid DESC
            OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY
            """, args, cancellationToken: ct));
        return new VoucherPage(items.AsList(), total, Math.Max(page, 1), pageSize);
    }

    public async Task<StoredVoucher?> GetAsync(VoucherDefinition type, int id, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var args = new { Id = id, Type = type.Index };

        var header = await conn.QuerySingleOrDefaultAsync<StoredVoucherHeader>(new CommandDefinition($"""
            SELECT TOP 1
                h.hid AS Id, d.fvoucherno AS Number, d.ffinid AS FinancialYearId, d.fdate AS Date, d.fduedate AS DueDate, d.fsuspendflg AS Status,
                d.fdebitacc AS DebitAccountId, ISNULL(da.fname, '') AS DebitAccount, d.fcreditacc AS CreditAccountId, ISNULL(ca.fname, '') AS CreditAccount,
                ISNULL(st.fname, '') AS ShipTo, ISNULL(ps.fname, '') AS PlaceOfSupply, ISNULL(cc.fname, '') AS CostCenter, ISNULL(w.fname, '') AS Warehouse,
                ISNULL(pt.fname, '') AS PaymentTerms, ISNULL(pb.fname, '') AS PriceBook,
                ISNULL(cu.currName, '') AS Currency, ISNULL(cu.currSymbol, '') AS CurrencySymbol, ISNULL(cu.fAccDecimal, 2) AS CurrencyDecimals, d.fexchangrate AS ExchangeRate,
                CAST(CASE WHEN d.finvupdate = 1 THEN 1 ELSE 0 END AS bit) AS UpdateStock,
                CAST(CASE WHEN d.ffinupdate = 1 THEN 1 ELSE 0 END AS bit) AS UpdateFinance,
                CAST(CASE WHEN d.fmakerecipt = 1 THEN 1 ELSE 0 END AS bit) AS MakeReceipt,
                ISNULL(h.fcustomerorderno, '') AS CustomerOrderNo, h.fcustomerorderdate AS CustomerOrderDate,
                ISNULL(u.fname, '') AS CreatedBy, h.creationtime AS CreatedOn, h.lastedittime AS LastEditedOn,
                h.fgross AS TotalBeforeRoundOff, h.ftaxable AS Taxable, h.finvoicetot AS InvoiceTotal
            FROM fl_header h
            JOIN fl_data d ON d.fhid = h.hid AND {ShownRows}
            LEFT JOIN fl_customermaster da ON da.fmasterid = d.fdebitacc
            LEFT JOIN fl_customermaster ca ON ca.fmasterid = d.fcreditacc
            LEFT JOIN fl_shiptomaster st ON st.fmasterid = d.fshipto AND d.fshipto <> 0
            LEFT JOIN fl_state ps ON ps.fmasterid = d.fstate AND d.fstate <> 0
            LEFT JOIN fl_costcentermaster cc ON cc.fmasterid = d.fcostcenter AND d.fcostcenter <> 0
            LEFT JOIN fl_warehouse w ON w.fmasterid = d.fwarehouse AND d.fwarehouse <> 0
            LEFT JOIN fl_paymentterms pt ON pt.fmasterid = d.fpaymentterms AND d.fpaymentterms <> 0
            LEFT JOIN fl_productpricebook pb ON pb.fmasterid = d.fpricebookid AND d.fpricebookid <> 0
            LEFT JOIN fl_currency cu ON cu.currid = h.fcurrency
            LEFT JOIN fl_user u ON u.fmasterid = h.fuserid
            WHERE h.hid = @Id AND h.vind = @Type
            ORDER BY d.fseqid
            """, args, cancellationToken: ct));
        if (header is null)
            return null;

        var lines = (await conn.QueryAsync(new CommandDefinition($"""
            SELECT d.*, s.*, e.*,
                   p.fname AS _product, p.fprintname AS _productprint, un.fname AS _unit, un.fdecimalpoints AS _unitdecimals,
                   tx.fname AS _tax, lcc.fname AS _costcenter, lw.fname AS _warehouse,
                   lda.fname AS _debitacc, lca.fname AS _creditacc
            FROM fl_data d
            LEFT JOIN fl_screendata s ON s.fscreenid = d.fbid
            LEFT JOIN {type.ExtraBodyTable} e ON e.feid = d.fbid
            LEFT JOIN fl_productmaster p ON p.fmasterid = d.fprodid AND d.fprodid <> 0
            LEFT JOIN fl_unitsmaster un ON un.fmasterid = d.funit AND d.funit <> 0
            LEFT JOIN fl_taxmaster tx ON tx.fmasterid = d.ftax AND d.ftax <> 0
            LEFT JOIN fl_costcentermaster lcc ON lcc.fmasterid = d.fcostcenter AND d.fcostcenter <> 0
            LEFT JOIN fl_warehouse lw ON lw.fmasterid = d.fwarehouse AND d.fwarehouse <> 0
            LEFT JOIN fl_customermaster lda ON lda.fmasterid = d.fdebitacc AND d.fdebitacc <> 0
            LEFT JOIN fl_customermaster lca ON lca.fmasterid = d.fcreditacc AND d.fcreditacc <> 0
            WHERE d.fhid = @Id AND d.fvchindex = @Type AND {ShownRows}
            ORDER BY d.fseqid
            """, args, cancellationToken: ct)))
            .Select(r => ToDictionary((IDictionary<string, object?>)r))
            .ToList();

        var footer = await RowObjectsAsync(conn, "SELECT * FROM fl_screenfooter WHERE fscreenid = @V", id, ct);
        var customRow = await RowAsync(conn, $"SELECT * FROM {type.CustomHeaderTable} WHERE fcustomid = @V", id, ct);
        var custom = new Dictionary<int, string>();
        for (var i = 1; i <= 30; i++)
            if (customRow.TryGetValue($"fcustom{i}", out var v) && !string.IsNullOrWhiteSpace(v))
                custom[i] = v.Trim();

        // Prev / next within the same type and year, in register order (date, then id).
        var neighbours = await conn.QuerySingleAsync<Neighbours>(new CommandDefinition($"""
            WITH v AS (
                SELECT d.fhid, d.fdate FROM fl_data d
                WHERE d.fvchindex = @Type AND d.ffinid = @Year AND d.ffirstrowflag = 0 AND d.fsuspendflg <> 2)
            SELECT
                (SELECT TOP 1 fhid FROM v WHERE fdate < @Date OR (fdate = @Date AND fhid < @Id) ORDER BY fdate DESC, fhid DESC) AS Previous,
                (SELECT TOP 1 fhid FROM v WHERE fdate > @Date OR (fdate = @Date AND fhid > @Id) ORDER BY fdate, fhid) AS Next
            """, new { Type = type.Index, Year = header.FinancialYearId, header.Date, Id = id }, cancellationToken: ct));

        return new StoredVoucher
        {
            Header = header, Lines = lines, Footer = footer, Custom = custom,
            PreviousId = neighbours.Previous, NextId = neighbours.Next
        };
    }

    public async Task<(int? Previous, int? Next)> NeighboursAsync(VoucherDefinition type, int financialYearId, int id, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var n = await conn.QuerySingleAsync<Neighbours>(new CommandDefinition("""
            WITH v AS (
                SELECT d.fhid, d.fdate FROM fl_data d
                WHERE d.fvchindex = @Type AND d.ffinid = @Year AND d.ffirstrowflag = 0 AND d.fsuspendflg <> 2),
            me AS (SELECT TOP 1 fhid, fdate FROM v WHERE fhid = @Id)
            SELECT
                CASE WHEN @Id = 0 THEN (SELECT TOP 1 fhid FROM v ORDER BY fdate DESC, fhid DESC)
                     ELSE (SELECT TOP 1 v.fhid FROM v, me WHERE v.fdate < me.fdate OR (v.fdate = me.fdate AND v.fhid < me.fhid) ORDER BY v.fdate DESC, v.fhid DESC) END AS Previous,
                CASE WHEN @Id = 0 THEN NULL
                     ELSE (SELECT TOP 1 v.fhid FROM v, me WHERE v.fdate > me.fdate OR (v.fdate = me.fdate AND v.fhid > me.fhid) ORDER BY v.fdate, v.fhid) END AS Next
            """, new { Type = type.Index, Year = financialYearId, Id = id }, cancellationToken: ct));
        return (n.Previous, n.Next);
    }

    public async Task<IReadOnlyList<VoucherNumberItem>> NumbersAsync(VoucherDefinition type, int financialYearId, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var rows = await conn.QueryAsync<VoucherNumberItem>(new CommandDefinition("""
            SELECT d.fhid AS Id, ISNULL(d.fvoucherno, '') AS Number, d.fdate AS Date, d.fsuspendflg AS Status FROM fl_data d
            WHERE d.fvchindex = @Type AND d.ffinid = @Year AND d.ffirstrowflag = 0 AND d.fsuspendflg <> 2
            ORDER BY d.fdate, d.fhid
            """, new { Type = type.Index, Year = financialYearId }, cancellationToken: ct));
        return rows.AsList();
    }

    private static async Task<IReadOnlyDictionary<string, string?>> RowAsync(System.Data.Common.DbConnection conn, string sql, int value, CancellationToken ct)
    {
        var row = await RowObjectsAsync(conn, sql, value, ct);
        return row.ToDictionary(p => p.Key, p => p.Value is null or DBNull ? null : Convert.ToString(p.Value, System.Globalization.CultureInfo.InvariantCulture), StringComparer.OrdinalIgnoreCase);
    }

    private static async Task<IReadOnlyDictionary<string, object?>> RowObjectsAsync(System.Data.Common.DbConnection conn, string sql, int value, CancellationToken ct)
    {
        var row = await conn.QueryFirstOrDefaultAsync(new CommandDefinition(sql, new { V = value }, cancellationToken: ct));
        return row is null ? new Dictionary<string, object?>() : ToDictionary((IDictionary<string, object?>)row);
    }

    /// <summary>Case-insensitive copy; on repeated names (fl_data.fscreenid vs fl_screendata.fscreenid) the first column wins.</summary>
    private static IReadOnlyDictionary<string, object?> ToDictionary(IDictionary<string, object?> row)
    {
        var result = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        foreach (var (key, value) in row)
            result.TryAdd(key, value);
        return result;
    }

    private sealed class Neighbours
    {
        public int? Previous { get; init; }
        public int? Next { get; init; }
    }
}