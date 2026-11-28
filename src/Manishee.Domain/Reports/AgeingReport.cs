using System.Globalization;

namespace Manishee.Domain.Reports;

/// <summary>
/// The desktop's Report › Receivables / Payables menus (frm_CustomerBillwiseAgeing): the open bills of customers
/// ("&lt;", bills with a debit balance) or vendors ("&gt;", a credit balance), from fl_billadjust.
/// </summary>
public enum AgeingSide { Receivables, Payables }

/// <summary>Bill-wise ageing (summaryflag "1") or the ageing summary (summaryflag "2"), one row per party.</summary>
public enum AgeingView { BillWise, Summary }

public static class AgeingReports
{
    /// <summary>The menu caption, as the desktop's: "Customer Billwise Ageing", "Vendor Ageing Summary", ...</summary>
    public static string Title(AgeingSide side, AgeingView view) =>
        (side == AgeingSide.Receivables ? "Customer " : "Vendor ") + (view == AgeingView.BillWise ? "Billwise Ageing" : "Ageing Summary");

    /// <summary>The rights item: the desktop's Report menu entry ("Receivables,view" / "Payables,view").</summary>
    public static string RightsItem(AgeingSide side) => side == AgeingSide.Receivables ? "Receivables" : "Payables";

    /// <summary>The party list: flview_accountmaster.Type of customers or of vendors (LoadCustomermasterSITS / LoadVendorCustomermasterSITS).</summary>
    public static IReadOnlyList<string> AccountTypes(AgeingSide side) =>
        side == AgeingSide.Receivables ? ["Customer", "Customer/Supplier"] : ["Supplier", "Customer/Supplier"];

    /// <summary>The account picked when the report opens (Form load: SUNDRY DEBTORS 18 / SUNDRY CREDITORS 9).</summary>
    public static int DefaultParty(AgeingSide side) => side == AgeingSide.Receivables ? 18 : 9;

    public static string PartyLabel(AgeingSide side) => side == AgeingSide.Receivables ? "Customer Name" : "Vendor Name";
}

/// <summary>One open bill as the desktop's query (qry2) gives it; amounts are positive.</summary>
/// <param name="Date">fl_billadjust.fDate_ / fDueDate as dd/MM/yyyy, the desktop's text.</param>
/// <param name="AgeingDays">Days from the bill date to today (the database server's date), never negative.</param>
/// <param name="HeaderId">The bill's voucher (fl_header.hid), to open it.</param>
public sealed record AgeingBill(int AccountId, string AccountName, string BillNo, string Date, string DueDate,
    double InvoiceAmount, double AdjustAmount, double BalanceAmount, double Tds, double Debit, int AgeingDays,
    string VoucherNo, int VoucherIndex, int HeaderId);

/// <summary>A report run: the rows on screen and in the exports, and the bill behind each bill-wise row.</summary>
public sealed class AgeingReport
{
    public required AgeingSide Side { get; init; }
    public required AgeingView View { get; init; }
    public required DateTime From { get; init; }
    public required DateTime To { get; init; }
    public required int PartyId { get; init; }
    public required VoucherReportResult Result { get; init; }

    /// <summary>Per row of <see cref="Result"/>: its bill (bill-wise rows), null on sub total and summary rows.</summary>
    public required IReadOnlyList<AgeingBill?> RowBills { get; init; }

    public string Title => AgeingReports.Title(Side, View);
}

/// <summary>
/// Lays the bills out as the desktop does: bill-wise, each party's bills (by voucher type and number) and a bold
/// "Sub Total"; summary, one row per party; both ordered by account and ending in the "Total" row. Customers' TDS and
/// debit columns are captioned TCS and Credit Amount. Ageing buckets hold the balance by days since the bill date.
/// </summary>
public static class AgeingReportBuilder
{
    /// <summary>The bucket columns and their day ranges (upper bound inclusive).</summary>
    private static readonly (string Label, int From, int To)[] Buckets =
        [("0-30 days", 0, 30), ("31-60 days", 31, 60), ("61-90 days", 61, 90), ("91-120 days", 91, 120), ("121-180 days", 121, 180), ("Above 180 days", 181, int.MaxValue)];

    /// <summary>The desktop formats amounts with LoadDecimalDGVForStockReport: en-IN grouping, two decimals.</summary>
    private static readonly CultureInfo India = CultureInfo.GetCultureInfo("en-IN");

    public static VoucherReportResult Build(AgeingSide side, AgeingView view, IReadOnlyList<AgeingBill> bills, out IReadOnlyList<AgeingBill?> rowBills)
    {
        var receivables = side == AgeingSide.Receivables;
        var columns = new List<VoucherReportColumn>();
        void Column(string name, string label, bool number, bool total = false) =>
            columns.Add(new VoucherReportColumn(columns.Count + 1, name, label, columns.Count, total, true, number ? "Double" : "String", number ? 2 : null));
        Column("SNO", "S.No", false);
        if (view == AgeingView.BillWise)
        {
            Column("BillNo", "Bill No", false);
            Column("Date", "Date", false);
            Column("DueDate", "Due Date", false);
        }
        Column("CustomerName", AgeingReports.PartyLabel(side), false);
        Column("InvoiceAmount", "Invoice Amount", true, true);
        Column("AdjustAmount", "Adjust Amount", true, true);
        Column("BalanceAmount", "Balance Amount", true, true);
        Column("TDS", receivables ? "TCS" : "TDS", true, true);
        Column("DebitAmount", receivables ? "Credit Amount" : "Debit Amount", true, true);
        if (view == AgeingView.BillWise)
            Column("AgeingDays", "Ageing Days", true);
        foreach (var b in Buckets)
            Column(b.Label, b.Label, true, true);

        // ROW_NUMBER() OVER (ORDER BY fcusid, Vindex, voucher number in natural order).
        var ordered = bills.OrderBy(b => b.AccountId).ThenBy(b => b.VoucherIndex)
            .ThenBy(b => VoucherReportBuilder.NumberKey(b.VoucherNo), StringComparer.Ordinal).ToList();

        var rows = new List<VoucherReportRow>();
        var owners = new List<AgeingBill?>();
        var n = 0;
        foreach (var party in ordered.GroupBy(b => b.AccountId))
        {
            var list = party.ToList();
            if (view == AgeingView.BillWise)
            {
                foreach (var b in list)
                {
                    rows.Add(new VoucherReportRow(
                    [
                        new((++n).ToString(CultureInfo.InvariantCulture)), new(b.BillNo), new(b.Date), new(b.DueDate), new(b.AccountName),
                        .. Amounts([b]), Days(b.AgeingDays), .. BucketCells([b])
                    ], VoucherId: b.HeaderId));
                    owners.Add(b);
                }
                rows.Add(new VoucherReportRow([new("Sub Total"), new(""), new(""), new(""), new(""), .. Amounts(list), new(""), .. BucketCells(list)],
                    Group: new VoucherReportGroupKey(MasterId: party.Key), Emphasis: true));
                owners.Add(null);
            }
            else
            {
                rows.Add(new VoucherReportRow([new((++n).ToString(CultureInfo.InvariantCulture)), new(list[0].AccountName), .. Amounts(list), .. BucketCells(list)],
                    Group: new VoucherReportGroupKey(MasterId: party.Key)));
                owners.Add(null);
            }
        }

        // The "Total" row: every bill. Text columns stay empty (the first is labelled Total by the views and exports).
        List<VoucherReportCell?> totals = ordered.Count == 0 ? [.. columns.Select(_ => (VoucherReportCell?)null)]
            : view == AgeingView.BillWise ? [null, null, null, null, null, .. Amounts(ordered), null, .. BucketCells(ordered)]
            : [null, null, .. Amounts(ordered), .. BucketCells(ordered)];
        rowBills = owners;
        return new VoucherReportResult(columns, rows, totals);
    }

    private static List<VoucherReportCell> Amounts(IReadOnlyCollection<AgeingBill> bills) =>
    [
        Amount(bills.Sum(b => b.InvoiceAmount)), Amount(bills.Sum(b => b.AdjustAmount)), Amount(bills.Sum(b => b.BalanceAmount)),
        Amount(bills.Sum(b => b.Tds)), Amount(bills.Sum(b => b.Debit))
    ];

    /// <summary>Each bucket: the balance of the bills whose age falls in it.</summary>
    private static List<VoucherReportCell> BucketCells(IReadOnlyCollection<AgeingBill> bills) =>
        Buckets.Select(k => Amount(bills.Where(b => b.AgeingDays >= k.From && b.AgeingDays <= k.To).Sum(b => b.BalanceAmount))).ToList();

    private static VoucherReportCell Amount(double value)
    {
        value = Math.Round(value, 2);
        return new VoucherReportCell(value.ToString("#,##0.00", India), value);
    }

    private static VoucherReportCell Days(int days) => new(days.ToString(CultureInfo.InvariantCulture), days);
}
