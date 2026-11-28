using System.Data;
using System.Data.Common;
using Dapper;
using Manishee.Data.Connections;
using Manishee.Domain.Vouchers;

namespace Manishee.Data.Vouchers;

/// <summary>A print layout of a voucher type (fl_printsettings; desktop frm_printsettings_choose).</summary>
public sealed record PrintLayout(int Id, string Name, bool IsDefault);

/// <summary>The data sources a desktop RDLC layout binds to (Report.cs).</summary>
public sealed class VoucherPrintData
{
    public required string Number { get; init; }
    public required IReadOnlyDictionary<string, DataTable> DataSets { get; init; }
}

/// <summary>Print side of the desktop (Report.cs / ICommonFunctions.Reports, CompanyReports, CustomReports, ...).</summary>
public interface IVoucherPrintRepository
{
    Task<IReadOnlyList<PrintLayout>> LayoutsAsync(int voucherIndex, CancellationToken ct = default);

    /// <summary>The layout's RDLC (fl_printsettings.foverall), null when the layout does not exist.</summary>
    Task<(string Name, string Xml)?> LayoutAsync(int voucherIndex, int layoutId, CancellationToken ct = default);

    Task<VoucherPrintData?> DataAsync(VoucherDefinition type, VoucherSettings settings, int id, CancellationToken ct = default);

    /// <summary>Report.cs: "Update fl_header set isprint=1".</summary>
    Task MarkPrintedAsync(VoucherDefinition type, int id, CancellationToken ct = default);

    /// <summary>
    /// GetCustomerWiseMobileEmail: the party's country code, mobile and email (fl_customermaster), which
    /// frm_printsettings_choose fills in when WhatsApp / Email is chosen. Null when the party has no record.
    /// </summary>
    Task<PartyContact?> PartyContactAsync(int partyId, CancellationToken ct = default);

    /// <summary>GetEmailAndWhatsappDataTable: how often the voucher went out by WhatsApp (faddition4) and email (faddition5).</summary>
    Task<(int WhatsApp, int Email)> SendCountsAsync(VoucherDefinition type, int id, CancellationToken ct = default);

    /// <summary>Report.btn_send_Click after a send: "Update fl_data SET faddition4 (5) = ISNULL(…, 0) + 1" on every row of the voucher.</summary>
    Task CountSendAsync(VoucherDefinition type, int id, bool whatsApp, CancellationToken ct = default);

    string DatabaseName { get; }
}

public sealed record PartyContact(string CountryCode, string Mobile, string Email);

public sealed class VoucherPrintRepository(ICompanyConnectionFactory connections, ICompanyContext company) : IVoucherPrintRepository
{
    public string DatabaseName => company.DatabaseName ?? "";

    public async Task<IReadOnlyList<PrintLayout>> LayoutsAsync(int voucherIndex, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        // LoadFileName: active layouts, the default one first.
        var rows = await conn.QueryAsync<(int Id, string Name, int Def)>(new CommandDefinition(
            "SELECT fmasterid, ISNULL(ffilename, ''), ISNULL(fsdef, 0) FROM fl_printsettings WHERE factive = 1 AND fvoucherindex = @V ORDER BY fsdef DESC, fmasterid DESC",
            new { V = voucherIndex }, cancellationToken: ct));
        return rows.Where(r => r.Name.Trim().Length > 0).Select(r => new PrintLayout(r.Id, r.Name.Trim(), r.Def == 1)).ToList();
    }

    public async Task<(string Name, string Xml)?> LayoutAsync(int voucherIndex, int layoutId, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var row = await conn.QueryFirstOrDefaultAsync<(string Name, string Xml)>(new CommandDefinition(
            "SELECT ISNULL(ffilename, ''), CAST(ISNULL(foverall, '') AS nvarchar(max)) FROM fl_printsettings WHERE fvoucherindex = @V AND fmasterid = @Id AND factive = 1",
            new { V = voucherIndex, Id = layoutId }, cancellationToken: ct));
        return string.IsNullOrEmpty(row.Xml) ? null : (row.Name.Trim(), row.Xml);
    }

    public async Task MarkPrintedAsync(VoucherDefinition type, int id, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("UPDATE fl_header SET isprint = 1 WHERE hid = @Id AND vind = @V", new { Id = id, V = type.Index }, cancellationToken: ct));
    }

    public async Task<PartyContact?> PartyContactAsync(int partyId, CancellationToken ct = default)
    {
        if (partyId <= 0)
            return null;
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var row = await conn.QueryFirstOrDefaultAsync<(string? Cc, string? Mobile, string? Email)>(new CommandDefinition(
            "SELECT CAST(fcountrycode AS nvarchar(50)), CAST(fmobile AS nvarchar(100)), CAST(femail AS nvarchar(200)) FROM fl_customermaster WHERE fmasterid = @Id",
            new { Id = partyId }, cancellationToken: ct));
        return row == default ? null : new PartyContact(row.Cc?.Trim() ?? "", row.Mobile?.Trim() ?? "", row.Email?.Trim() ?? "");
    }

    public async Task<(int WhatsApp, int Email)> SendCountsAsync(VoucherDefinition type, int id, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.QueryFirstOrDefaultAsync<(int, int)>(new CommandDefinition(
            "SELECT TOP 1 ISNULL(faddition4, 0), ISNULL(faddition5, 0) FROM fl_data WHERE fhid = @Id AND fvchindex = @V AND ffirstrowflag = 0",
            new { Id = id, V = type.Index }, cancellationToken: ct));
    }

    public async Task CountSendAsync(VoucherDefinition type, int id, bool whatsApp, CancellationToken ct = default)
    {
        var column = whatsApp ? "faddition4" : "faddition5";
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        // The desktop matches the rows by type, number and year: the voucher's own rows.
        await conn.ExecuteAsync(new CommandDefinition(
            $"UPDATE fl_data SET {column} = ISNULL({column}, 0) + 1 WHERE fhid = @Id AND fvchindex = @V",
            new { Id = id, V = type.Index }, cancellationToken: ct));
    }

    public async Task<VoucherPrintData?> DataAsync(VoucherDefinition type, VoucherSettings settings, int id, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var header = await conn.QueryFirstOrDefaultAsync<(string Vno, int Year)>(new CommandDefinition(
            "SELECT vno, ffinid FROM fl_header WHERE hid = @Id AND vind = @V", new { Id = id, V = type.Index }, cancellationToken: ct));
        if (header.Vno is null)
            return null;
        var args = new { Year = header.Year, V = type.Index, No = new DbString { Value = header.Vno, IsAnsi = true, Length = 50 } };

        // Dt_Invoice (ICommonFunctions.Reports): flview_printsettings + the line's extra fields, typed as Report.cs does.
        var extras = new List<string>();
        foreach (var c in settings.Columns)
        {
            var m = System.Text.RegularExpressions.Regex.Match(c.DbName, @"^fextra(\d+)$");
            if (!m.Success)
                continue;
            var col = $"fextra{m.Groups[1].Value}";
            extras.Add(c.FieldType switch
            {
                "" or "Text" or "Multiline Text" or "Decimal" or "Number" => $"{col} AS {col}",
                "Date" or "Masked Date" => PrintDate(col),
                "Combobox" => $"(SELECT fname FROM fl_customdgvcomboboxvoucher WHERE fmasterid = {col}) AS {col}",
                _ => $"{col} AS {col}"
            });
        }
        var cte = extras.Count == 0 ? $"SELECT feid FROM {type.ExtraBodyTable}" : $"SELECT feid, {string.Join(", ", extras)} FROM {type.ExtraBodyTable}";
        var invoice = await TableAsync(conn, $"""
            WITH cte AS ({cte})
            SELECT * FROM flview_printsettings INNER JOIN cte ON flview_printsettings.fbid = cte.feid
            WHERE flview_printsettings.ffinid = @Year AND flview_printsettings.fvchindex = @V AND flview_printsettings.InvoiceNo = @No
            """, args, ct);
        if (invoice.Rows.Count == 0)
            return null;  // Report.cs: "No Data Found"

        // Dt_companydetails (CompanyReports)
        var companyDetails = await TableAsync(conn, """
            SELECT fname AS companyname, fcompanyaddress AS Address, (SELECT fname FROM fl_state WHERE fmasterid = fstate) AS state, fgstin AS gstin,
                   (SELECT fname FROM fl_city WHERE fmasterid = fcity) AS city, (SELECT fcode FROM fl_state WHERE fmasterid = fstate) AS code, flogo,
                   fpin AS fpin, femail AS email, fmobile AS mobile, fpan AS pan
            FROM fl_companydetails
            """, null, ct);

        // Dt_custom (CustomReports): custom header fields typed by fcustomNdtype; stops at the first empty type.
        var customCols = new List<string>();
        for (var i = 1; i <= 30; i++)
        {
            var dtype = settings.Value($"fcustom{i}dtype");
            if (dtype.Length == 0)
            {
                customCols.Clear();
                break;
            }
            var col = $"fcustom{i}";
            customCols.Add(dtype switch
            {
                "Date" or "Masked Date" => PrintDate(col),
                "Combobox" => $"(SELECT fname FROM fl_customcomboboxvoucher WHERE fmasterid = {col}) AS {col}",
                _ => $"{col} AS {col}"
            });
        }
        var custom = customCols.Count == 0
            ? new DataTable("Dt_custom")
            : await TableAsync(conn, $"""
                SELECT {string.Join(", ", customCols)} FROM {type.CustomHeaderTable}
                INNER JOIN fl_header ON {type.CustomHeaderTable}.fcustomid = fl_header.hid
                WHERE fl_header.vind = @V AND fl_header.vno = @No AND fl_header.ffinid = @Year
                """, args, ct);

        // Dt_BankInfo (BankReports(1)), Dt_Salestransactionsetting (salestransactioncolumn)
        var bank = await TableAsync(conn, "SELECT faccno, fifsccode, fbkname, fbkbranch, fbkaddress, fname FROM fl_bankmaster WHERE fmasterid = 1", null, ct);
        var transaction = await TableAsync(conn, "SELECT fcustom2DBname FROM fl_salesinvoicetransactionsettings WHERE fvoucherindex = @V", args, ct);

        var sets = new Dictionary<string, DataTable>
        {
            ["Dt_Invoice"] = invoice,
            ["Dt_companydetails"] = companyDetails,
            ["Dt_custom"] = custom,
            ["Dt_BankInfo"] = bank,
            ["Dt_Invoice2"] = HsnSummary(invoice),
            ["Dt_Salestransactionsetting"] = transaction,
            ["Dt_Paymentreport"] = type.Kind == VoucherKind.CashBank
                ? await PaymentBillsAsync(conn, type, header.Vno, header.Year, ct)
                : new DataTable("Dt_Paymentreport")
        };
        return new VoucherPrintData { Number = header.Vno, DataSets = sets };
    }

    /// <summary>
    /// A Date / Masked Date field as dd/MM/yyyy, blank for the empty markers 1950-01-01 / 1900-01-01. Report.cs (2026) goes
    /// through CONVERT(DATETIME, col, 120) so dates kept as text ("yyyy-MM-dd") are formatted too.
    /// </summary>
    private static string PrintDate(string col)
    {
        var text = $"CONVERT(varchar(10), CONVERT(DATETIME, {col}, 120), 103)";
        return $"(CASE WHEN ({text} = '01/01/1950' OR {text} = '01/01/1900') THEN '' ELSE {text} END) AS {col}";
    }

    /// <summary>Dt_Invoice2: Report.cs groups the lines by HSN code (taxable and tax amounts summed, rates max).</summary>
    private static DataTable HsnSummary(DataTable invoice)
    {
        var result = invoice.Clone();
        if (!invoice.Columns.Contains("fHSNCode"))
            return result;
        static double D(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] is not DBNull ? Convert.ToDouble(r[c], System.Globalization.CultureInfo.InvariantCulture) : 0;
        foreach (var g in invoice.AsEnumerable().GroupBy(r => r["fHSNCode"]))
        {
            var row = result.NewRow();
            row["fHSNCode"] = g.Key;
            foreach (var (col, sum) in new[] { ("ftaxableval", true), ("fcgstper", false), ("fcgstval", true), ("fsgstper", false), ("fsgstval", true), ("figstper", false), ("figstval", true) })
                if (result.Columns.Contains(col))
                    row[col] = Convert.ChangeType(sum ? g.Sum(r => D(r, col)) : g.Max(r => D(r, col)), result.Columns[col]!.DataType, System.Globalization.CultureInfo.InvariantCulture);
            result.Rows.Add(row);
        }
        return result;
    }

    /// <summary>
    /// Dt_Paymentreport (paymentBillWiseAdjustmentBodyrdlc): the bills a receipt/payment adjusted. The desktop passes an
    /// empty exclusion list, which turns its query into "fRefId not in()" - a SQL error it swallows, so its prints show
    /// no bills. The web runs the same query without that broken clause.
    /// </summary>
    private static async Task<DataTable> PaymentBillsAsync(DbConnection conn, VoucherDefinition type, string vno, int year, CancellationToken ct)
    {
        var line = await conn.QueryFirstOrDefaultAsync<(int Bid, int Party)>(new CommandDefinition(
            "SELECT fbid, fcreditacc FROM fl_data WHERE fvchindex = @V AND ffinid = @Year AND fvoucherno = @No AND ffirstrowflag = 0",
            new { V = type.Index, Year = year, No = vno }, cancellationToken: ct));
        if (line.Bid == 0)
            return new DataTable("Dt_Paymentreport");
        var sign = type.Sign < 0 ? ">" : "<";   // AccountSign dr: '>' else '<'
        const int decimals = 2;                  // frm_salinv.paydecimalzerovalue ("00")
        return await TableAsync(conn, $"""
            WITH qry1 AS (
                SELECT MAX(CASE WHEN b.fRef < 0 THEN d.fvoucherno ELSE '' END) AS Voucherno, MAX(CASE WHEN b.fRef < 0 THEN d.fvchindex ELSE 0 END) AS Vindex,
                       MAX(CASE WHEN b.fRef < 0 THEN h.fcustomerorderno ELSE '' END) AS BillNo, b.faccid AS faccid,
                       (SELECT fdebitacc FROM fl_data WHERE fcreditacc = b.faccid AND ffirstrowflag = 0 AND fvchindex = @V AND fbid = @Bid) AS cashbank,
                       (CASE WHEN b.fRef < 0 THEN (b.fRef + 432147483648) ELSE b.fRef END) AS fRef,
                       MAX(CASE WHEN b.fRef < 0 THEN b.fRefId ELSE 0 END) AS fRefId,
                       MAX(CASE WHEN b.fRef < 0 THEN CONVERT(varchar, b.fDate_, 103) ELSE '' END) AS Date,
                       MAX(CASE WHEN b.fRef < 0 THEN CONVERT(varchar, b.fDueDate, 103) ELSE '' END) AS DueDate,
                       ABS(SUM(CASE WHEN b.fRef < 0 THEN CAST(b.fAmount AS decimal(38, {decimals})) ELSE 0 END)) AS BillAmount,
                       SUM(CASE WHEN b.fRefId NOT IN (@Bid) THEN CAST(b.fAmount AS decimal(38, {decimals})) ELSE 0 END) AS PendingAmount,
                       ABS(SUM(CASE WHEN b.fRefId IN (@Bid) AND b.freftype IN (3) THEN CAST(b.fAmount AS decimal(38, {decimals})) ELSE 0 END)) AS AdjAmt,
                       SUM(CASE WHEN b.fRef < 0 THEN b.fAmount ELSE 0 END) AS drcr,
                       ABS(SUM(CASE WHEN b.fRefId IN (@Bid) AND b.freftype IN (4) THEN b.fAmount ELSE 0 END)) AS Tds,
                       ABS(SUM(CASE WHEN b.fRefId IN (@Bid) AND b.freftype IN (5) THEN b.fAmount ELSE 0 END)) AS DebitAmt
                FROM fl_billadjust b INNER JOIN fl_data d ON b.fRefId = d.fbid INNER JOIN fl_header h ON d.fhid = h.hid
                WHERE b.freftype <> 2
                GROUP BY b.faccid, (CASE WHEN b.fRef < 0 THEN (b.fRef + 432147483648) ELSE b.fRef END)
                HAVING MAX(CASE WHEN b.fRef < 0 THEN b.fRefId ELSE 0 END) > 0),
            paymentbill AS (
                SELECT (SELECT fvoucherabr FROM fl_vouchertypes WHERE fvouchertype = qry1.Vindex) AS VoucherType, qry1.Voucherno AS Voucher, qry1.BillNo AS BillNo,
                       qry1.faccid AS faccid, (SELECT fname FROM fl_customermaster WHERE fmasterid = qry1.faccid) AS accname,
                       (SELECT faddress FROM fl_customermaster WHERE fmasterid = qry1.faccid) AS accaddress,
                       (SELECT fname FROM fl_state WHERE fmasterid = (SELECT fstate FROM fl_customermaster WHERE fmasterid = qry1.faccid)) AS state,
                       (SELECT fname FROM fl_city WHERE fmasterid = (SELECT fcity FROM fl_customermaster WHERE fmasterid = qry1.faccid)) AS city,
                       (SELECT fGSTIN FROM fl_customermaster WHERE fmasterid = qry1.faccid) AS gstin,
                       (SELECT fextra3 FROM {type.ExtraBodyTable} WHERE feid = @Bid) AS narration,
                       (SELECT fname FROM fl_customermaster WHERE fmasterid = qry1.cashbank) AS cbank,
                       qry1.fRef AS fRef, qry1.Date AS Date, qry1.DueDate AS DueDate, CONVERT(varchar, qry1.BillAmount) AS BillAmount,
                       CONVERT(varchar, ABS(qry1.PendingAmount)) AS PendingAmount,
                       CONVERT(varchar, CASE WHEN qry1.AdjAmt = 0 THEN '' ELSE CONVERT(varchar, qry1.AdjAmt) END) AS AdjAmt, Tds, DebitAmt
                FROM qry1 WHERE (qry1.PendingAmount <> 0 OR qry1.AdjAmt <> 0) AND qry1.faccid IN (@Party) AND qry1.drcr {sign} 0)
            SELECT * FROM paymentbill WHERE paymentbill.AdjAmt <> ''
            ORDER BY paymentbill.VoucherType,
                     LEFT(paymentbill.Voucher, CASE PATINDEX('%[0-9]%', paymentbill.Voucher) WHEN 0 THEN LEN(paymentbill.Voucher) ELSE PATINDEX('%[0-9]%', paymentbill.Voucher) - 1 END),
                     RIGHT(REPLICATE('0', 50) + SUBSTRING(paymentbill.Voucher, CASE PATINDEX('%[0-9]%', paymentbill.Voucher) WHEN 0 THEN LEN(paymentbill.Voucher) ELSE PATINDEX('%[0-9]%', paymentbill.Voucher) END, LEN(paymentbill.Voucher)), 50) ASC
            """, new { V = type.Index, line.Bid, line.Party }, ct);
    }

    private static async Task<DataTable> TableAsync(DbConnection conn, string sql, object? args, CancellationToken ct)
    {
        await using var reader = await conn.ExecuteReaderAsync(new CommandDefinition(sql, args, cancellationToken: ct));
        var table = new DataTable();
        table.Load(reader);
        // Like SqlDataAdapter.Fill (what the desktop uses): no schema constraints on the in-memory table.
        table.PrimaryKey = [];
        table.Constraints.Clear();
        foreach (DataColumn c in table.Columns)
        {
            c.AllowDBNull = true;
            c.ReadOnly = false;
            c.Unique = false;
        }
        return table;
    }
}
