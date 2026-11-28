using System.Globalization;

namespace Manishee.Domain.Reports;

/// <summary>frm_stockledger_report's fstocktype: 1 Stock Ledger, 2 Stock Summary.</summary>
public enum StockReportKind { Ledger = 1, Summary = 2 }

/// <summary>A row of the desktop's stock ledger query (stock-ledger.sql), plus the voucher it belongs to.</summary>
/// <param name="Row">-3 the product heading, 0 the opening balance, 1.. the vouchers, the last + 1 the "Sub Total".</param>
public sealed record StockLedgerLine(string Date, string Voucher, string VoucherNo, double Received, double ReceivedValue, double Issued, double IssuedValue,
    double Balance, double BalanceValue, int ProductId, string Warehouse, int WarehouseId, long Row, double AvgRate, int VoucherIndex, int Bid, string Serial)
{
    /// <summary>fl_data.fhid of the row (0 for headings, opening and sub totals).</summary>
    public int HeaderId { get; init; }
    public bool IsHeading => Row == -3;
    public bool IsSubTotal => Date == "Sub Total";
}

/// <summary>A row of the desktop's stock summary query (stock-summary.sql).</summary>
public sealed record StockSummaryLine(long Sno, string Warehouse, string ProductName, string ProductCode, string Unit, string Group,
    double OpeningQty, double OpeningValue, double ReceivedQty, double ReceivedValue, double IssuedQty, double IssuedValue,
    double BalanceQty, double BalanceValue, double AvgRate, string Serial);

/// <summary>A row of Stock Reconcilation (stock-reconciliation.sql): the product's stock on the date and its average rate.</summary>
public sealed record StockReconciliationLine(long Sno, string ProductName, string Unit, double StockInManishee, double AvgRate, int ProductId,
    int WarehouseId, string Warehouse);

public static class StockReports
{
    public const string ReconciliationRight = "Stock Reconcilation Report";
    public const string ReconciliationTitle = "Stock Reconcilation";

    public static string Title(StockReportKind kind) => kind == StockReportKind.Ledger ? "Stock Ledger Report" : "Stock Summary Report";

    /// <summary>The Report menu right ("Stock Ledger Report,view", "Stock Summary Report,view").</summary>
    public static string RightsItem(StockReportKind kind) => Title(kind);

    private static readonly CultureInfo India = new("en-IN", false);

    /// <summary>ICommonFunctions.LoadDecimalDGVForStockReport(value, "00"): en-IN grouping, two decimals.</summary>
    public static string Format(double value) => value.ToString("#,0.00", India);

    private static VoucherReportColumn Column(int index, string name, string label, bool number) =>
        new(index, name, label, index, false, true, number ? "Double" : "String", number ? 2 : null);

    private static VoucherReportCell Number(double v) => new(Format(v), v);
    private static readonly VoucherReportCell Empty = new("");

    /// <summary>
    /// The ledger grid as the desktop fills it: the product heading and the sub total in bold, the heading's numbers blank,
    /// the sub total's balance and average rate blank; Warehouse only when stock is kept warehouse-wise, Serial No only with
    /// serial number tracking.
    /// </summary>
    public static VoucherReportResult Ledger(IReadOnlyList<StockLedgerLine> lines, bool warehouseWise, bool serials)
    {
        var cols = new List<VoucherReportColumn>
        {
            Column(0, "date", "Date", false), Column(1, "voucher", "Voucher", false), Column(2, "voucherno", "Voucher No", false),
            Column(3, "qtyreceived", "Received Qty", true), Column(4, "qtyrecvalue", "Received Value", true),
            Column(5, "qtyissue", "Issued Qty", true), Column(6, "qtyissuevalue", "Issued Value", true),
            Column(7, "balance", "Balance Qty", true), Column(8, "balvalue", "Balance Value", true)
        };
        if (warehouseWise) cols.Add(Column(cols.Count, "warehouse", "Warehouse", false));
        cols.Add(Column(cols.Count, "Avg_rate", "Avg Rate", true));
        if (serials) cols.Add(Column(cols.Count, "fserialnoid", "Serial No", false));
        var rows = lines.Select(l =>
        {
            VoucherReportCell N(double v, bool blankOnSubTotal = false) => l.IsHeading || (blankOnSubTotal && l.IsSubTotal) ? Empty : Number(v);
            var cells = new List<VoucherReportCell>
            {
                new(l.Date), new(l.Voucher), new(l.VoucherNo), N(l.Received), N(l.ReceivedValue), N(l.Issued), N(l.IssuedValue),
                N(l.Balance, true), N(l.BalanceValue, true)
            };
            if (warehouseWise) cells.Add(new(l.Warehouse));
            cells.Add(N(l.AvgRate, true));
            if (serials) cells.Add(new(l.Serial));
            return new VoucherReportRow(cells, l.HeaderId > 0 ? l.HeaderId : null, Emphasis: l.IsHeading || l.IsSubTotal);
        }).ToList();
        return new VoucherReportResult(cols, rows, cols.Select(_ => (VoucherReportCell?)null).ToList());
    }

    /// <summary>The summary grid: one row per product (and warehouse), every number with two decimals.</summary>
    public static VoucherReportResult Summary(IReadOnlyList<StockSummaryLine> lines, bool warehouseWise, bool serials)
    {
        var cols = new List<VoucherReportColumn> { Column(0, "Sno", "SNo", false) };
        if (warehouseWise) cols.Add(Column(cols.Count, "Warehousename", "Warehouse", false));
        foreach (var (name, label, number) in new[]
                 {
                     ("ProductName", "Product Name", false), ("Productcode", "Product Code", false), ("Unit", "Unit", false), ("Groupname", "Group Name", false),
                     ("Opening_qty", "Opening Qty", true), ("Opening_value", "Opening Value", true), ("received_qty", "Received Qty", true),
                     ("received_value", "Received Value", true), ("Issued_qty", "Issued Qty", true), ("Issued_value", "Issued Value", true),
                     ("balance_qty", "Balance Qty", true), ("balance_value", "Balance Value", true), ("Avg_rate", "Avg Rate", true)
                 })
            cols.Add(Column(cols.Count, name, label, number));
        if (serials) cols.Add(Column(cols.Count, "fserialnoid", "Serial No", false));
        var rows = lines.Select(l =>
        {
            var cells = new List<VoucherReportCell> { new(l.Sno.ToString(CultureInfo.InvariantCulture)) };
            if (warehouseWise) cells.Add(new(l.Warehouse));
            cells.AddRange([new(l.ProductName), new(l.ProductCode), new(l.Unit), new(l.Group), Number(l.OpeningQty), Number(l.OpeningValue),
                Number(l.ReceivedQty), Number(l.ReceivedValue), Number(l.IssuedQty), Number(l.IssuedValue), Number(l.BalanceQty), Number(l.BalanceValue), Number(l.AvgRate)]);
            if (serials) cells.Add(new(l.Serial));
            return new VoucherReportRow(cells);
        }).ToList();
        return new VoucherReportResult(cols, rows, cols.Select(_ => (VoucherReportCell?)null).ToList());
    }

    /// <summary>The reconciliation grid with the physical stock typed per row (by <see cref="Key"/>) and its difference.</summary>
    public static VoucherReportResult Reconciliation(IReadOnlyList<StockReconciliationLine> lines, bool warehouseWise, IReadOnlyDictionary<string, double>? physical = null)
    {
        var cols = new List<VoucherReportColumn> { Column(0, "Sno", "Sno", false), Column(1, "ProductName", "Product Name", false) };
        if (warehouseWise) cols.Add(Column(cols.Count, "Warehousename", "Warehouse Name", false));
        cols.Add(Column(cols.Count, "Unit", "Unit", false));
        cols.Add(Column(cols.Count, "Stockinmanishee", "Stock In Manishee", true));
        cols.Add(Column(cols.Count, "physicalstock", "Physical Stock", true));
        cols.Add(Column(cols.Count, "Difference", "Difference", true));
        cols.Add(Column(cols.Count, "Avg_rate", "Avg Rate", true));
        var rows = lines.Select(l =>
        {
            var cells = new List<VoucherReportCell> { new(l.Sno.ToString(CultureInfo.InvariantCulture)), new(l.ProductName) };
            if (warehouseWise) cells.Add(new(l.Warehouse));
            cells.Add(new(l.Unit));
            cells.Add(Number(l.StockInManishee));
            if (physical is not null && physical.TryGetValue(Key(l), out var p))
            {
                cells.Add(Number(p));
                cells.Add(Number(Difference(l, p)));
            }
            else
            {
                cells.Add(Empty);
                cells.Add(Empty);
            }
            cells.Add(Number(l.AvgRate));
            return new VoucherReportRow(cells);
        }).ToList();
        return new VoucherReportResult(cols, rows, cols.Select(_ => (VoucherReportCell?)null).ToList());
    }

    /// <summary>A reconciliation row's key: the product, and its warehouse when stock is warehouse-wise.</summary>
    public static string Key(StockReconciliationLine l) => $"{l.ProductId}-{l.WarehouseId}";

    /// <summary>dgv_repsetting_CellEndEdit: physical stock − stock in Manishee, rounded as shown.</summary>
    public static double Difference(StockReconciliationLine l, double physical) => Math.Round(physical - Math.Round(l.StockInManishee, 2), 2);
}
