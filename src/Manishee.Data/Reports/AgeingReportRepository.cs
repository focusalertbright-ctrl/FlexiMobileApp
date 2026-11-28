using Dapper;
using Manishee.Data.Common;
using Manishee.Data.Connections;
using Manishee.Domain.Masters;
using Manishee.Domain.Reports;

namespace Manishee.Data.Reports;

/// <summary>Read side of the desktop's Receivables / Payables reports (frm_CustomerBillwiseAgeing.btn_sumbit_Click).</summary>
public interface IAgeingReportRepository
{
    /// <summary>
    /// The accounts the report can be run for: customers or vendors by flview_accountmaster.Type, with their groups
    /// (a group covers every account below it). Groups first, then by name (or "Code (Name)" when searching by code).
    /// </summary>
    Task<IReadOnlyList<ReportFilterOption>> PartiesAsync(AgeingSide side, CancellationToken ct = default);

    /// <summary>
    /// The open bills of the account (or of every account below the group) whose bill line is dated in the range:
    /// fl_billadjust grouped by bill reference, left with a balance or an adjustment, on the side's balance
    /// (debit for customers, credit for vendors), dated today or earlier.
    /// </summary>
    Task<IReadOnlyList<AgeingBill>> BillsAsync(AgeingSide side, int partyId, DateTime from, DateTime to, CancellationToken ct = default);
}

public sealed class AgeingReportRepository(ICompanyConnectionFactory connections) : IAgeingReportRepository
{
    public async Task<IReadOnlyList<ReportFilterOption>> PartiesAsync(AgeingSide side, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var byCode = (await MasterSearchSql.ModesAsync(conn, ct)).ByCode(SearchMaster.Account);
        var sql = $"""
            SELECT Id, {MasterSearchSql.TextSql(byCode, "Name", "Code")} AS Name, CAST(IsGroup AS bit) AS IsGroup
            FROM (SELECT DISTINCT mid AS Id, Name, Code, CASE WHEN GrpChk = 1 THEN 1 ELSE 0 END AS IsGroup
                  FROM flview_accountmaster WHERE Type IN @Types AND mid <> 0) a
            ORDER BY CASE WHEN IsGroup = 1 THEN 0 ELSE 1 END, {MasterSearchSql.OrderSql(byCode, "Name", "Code")}
            """;
        var rows = await conn.QueryAsync<ReportFilterOption>(new CommandDefinition(sql, new { Types = AgeingReports.AccountTypes(side) }, cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<AgeingBill>> BillsAsync(AgeingSide side, int partyId, DateTime from, DateTime to, CancellationToken ct = default)
    {
        // The desktop's drcr and sign: customers' bills carry a debit (negative) reference total and their adjusted
        // amount is the bill plus the (negative) pending sum; vendors' the other way round.
        var (balance, sign) = side == AgeingSide.Receivables ? ("<", "+") : (">", "-");
        // The bill reference: fl_billadjust.fRef, negative on the bill's own row (fRef + 432147483648 there).
        const string reference = "(CASE WHEN b.fRef < 0 THEN (b.fRef + 432147483648) ELSE (b.fRef + 432147483648 - 432147483648) END)";
        var sql = $"""
            WITH party AS (
                SELECT fmasterid, fIsGrp FROM fl_customermaster WHERE fmasterid = @Party
                UNION ALL SELECT m.fmasterid, m.fIsGrp FROM fl_customermaster m JOIN party p ON m.fgrpid = p.fmasterid
                    WHERE m.fmasterid <> m.fgrpid AND m.fmasterid <> 0),
            qry1 AS (
                SELECT MAX(CASE WHEN b.fRef < 0 THEN d.fvoucherno ELSE '' END) AS Voucherno,
                       MAX(CASE WHEN b.fRef < 0 THEN d.fvchindex ELSE 0 END) AS Vindex,
                       MAX(CASE WHEN b.fRef < 0 THEN h.fcustomerorderno ELSE '' END) AS BillNo,
                       MAX(CASE WHEN b.fRef < 0 THEN d.fhid ELSE 0 END) AS Hid,
                       b.faccid,
                       MAX(CASE WHEN b.fRef < 0 THEN CONVERT(varchar, b.fDate_, 103) ELSE '' END) AS Date,
                       MAX(CASE WHEN b.fRef < 0 THEN CONVERT(varchar, b.fDueDate, 103) ELSE '' END) AS DueDate,
                       ABS(SUM(CASE WHEN b.fRef < 0 THEN CAST(b.fAmount AS decimal(38, 2)) ELSE 0 END)) AS BillAmount,
                       SUM(CASE WHEN b.fRefId NOT IN (0) THEN CAST(b.fAmount AS decimal(38, 2)) ELSE 0 END) AS PendingAmount,
                       ABS(SUM(CASE WHEN b.fRefId IN (0) AND b.freftype IN (3) THEN CAST(b.fAmount AS decimal(38, 2)) ELSE 0 END)) AS AdjAmt,
                       SUM(CASE WHEN b.fRef < 0 THEN b.fAmount ELSE 0 END) AS drcr,
                       ABS(SUM(CASE WHEN b.fRef IN ({reference}) AND b.freftype IN (4) THEN CAST(b.fAmount AS decimal(38, 2)) ELSE 0 END)) AS Tds,
                       ABS(SUM(CASE WHEN b.fRef IN ({reference}) AND b.freftype IN (5) THEN CAST(b.fAmount AS decimal(38, 2)) ELSE 0 END)) AS DebitAmt
                FROM fl_billadjust b
                JOIN fl_data d ON b.fRefId = d.fbid
                JOIN fl_header h ON d.fhid = h.hid
                WHERE b.freftype <> 2 AND d.fdate >= @From AND d.fdate <= @To
                  AND b.faccid IN (SELECT fmasterid FROM party WHERE fIsGrp = 0 AND fmasterid > 0)
                GROUP BY b.faccid, {reference}
                HAVING MAX(CASE WHEN b.fRef < 0 THEN b.fRefId ELSE 0 END) > 0),
            qry2 AS (
                SELECT q.*, DATEDIFF(DAY, CONVERT(date, q.Date, 103), GETDATE()) AS AgeingDays
                FROM qry1 q
                WHERE (q.PendingAmount <> 0 OR q.AdjAmt <> 0) AND q.drcr {balance} 0)
            SELECT q.faccid AS AccountId, ISNULL(cm.fname, '') AS AccountName,
                   ISNULL(CASE WHEN q.drcr > 0 THEN q.BillNo ELSE q.Voucherno END, '') AS BillNo,
                   q.Date, q.DueDate,
                   CAST(ABS(q.BillAmount) AS float) AS InvoiceAmount,
                   CAST(q.BillAmount {sign} q.PendingAmount AS float) AS AdjustAmount,
                   CAST(ABS(q.PendingAmount) AS float) AS BalanceAmount,
                   CAST(q.Tds AS float) AS Tds, CAST(q.DebitAmt AS float) AS Debit,
                   q.AgeingDays, ISNULL(q.Voucherno, '') AS VoucherNo, q.Vindex AS VoucherIndex, q.Hid AS HeaderId
            FROM qry2 q JOIN fl_customermaster cm ON cm.fmasterid = q.faccid
            WHERE q.AgeingDays >= 0
            OPTION (MAXRECURSION 200)
            """;
        var p = new DynamicParameters();
        p.Add("@Party", partyId);
        p.Add("@From", from.Date, System.Data.DbType.Date);
        p.Add("@To", to.Date, System.Data.DbType.Date);
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var rows = await conn.QueryAsync<BillRow>(new CommandDefinition(sql, p, cancellationToken: ct));
        return rows.Select(r => new AgeingBill(r.AccountId, r.AccountName, r.BillNo, r.Date, r.DueDate, r.InvoiceAmount, r.AdjustAmount,
            r.BalanceAmount, r.Tds, r.Debit, r.AgeingDays, r.VoucherNo, r.VoucherIndex, r.HeaderId)).ToList();
    }

    private sealed class BillRow
    {
        public int AccountId { get; init; }
        public string AccountName { get; init; } = "";
        public string BillNo { get; init; } = "";
        public string Date { get; init; } = "";
        public string DueDate { get; init; } = "";
        public double InvoiceAmount { get; init; }
        public double AdjustAmount { get; init; }
        public double BalanceAmount { get; init; }
        public double Tds { get; init; }
        public double Debit { get; init; }
        public int AgeingDays { get; init; }
        public string VoucherNo { get; init; } = "";
        public int VoucherIndex { get; init; }
        public int HeaderId { get; init; }
    }
}
