using System.Globalization;
using Manishee.Data.Reports;
using Manishee.Domain.Common;
using Manishee.Domain.Reports;
using Manishee.Domain.Vouchers;
using Manishee.Services.Security;
using Manishee.Services.Vouchers;

namespace Manishee.Services.Reports;

/// <summary>The filters the stock reports offer.</summary>
public sealed class StockReportOptions
{
    public required IReadOnlyList<ReportFilterOption> Products { get; init; }
    public required IReadOnlyList<ReportFilterOption> Warehouses { get; init; }

    /// <summary>"Maintain warehouse-wise stock": a warehouse must be chosen (and is shown); otherwise none may be.</summary>
    public required bool WarehouseWise { get; init; }
    public required bool Serials { get; init; }
}

public sealed class StockReport
{
    public required StockReportKind Kind { get; init; }
    public required int ProductId { get; init; }
    public required int WarehouseId { get; init; }
    public required DateTime From { get; init; }
    public required DateTime To { get; init; }
    public required VoucherReportResult Result { get; init; }

    /// <summary>Ledger rows' vouchers (voucher type and fl_header id; 0 for headings, opening and sub totals).</summary>
    public IReadOnlyList<(int VoucherIndex, int HeaderId)> RowVouchers { get; init; } = [];
}

public sealed class StockReconciliation
{
    public required int ProductId { get; init; }
    public required int WarehouseId { get; init; }
    public required DateTime AsOn { get; init; }
    public required IReadOnlyList<StockReconciliationLine> Lines { get; init; }
}

/// <summary>A voucher Stock Reconcilation saved: Stock Excess (more found) or Stock Shortage (less found).</summary>
public sealed record StockReconciliationVoucher(string Type, string Controller, int Id, string Number, string Product);

public interface IStockReportService
{
    bool CanView(StockReportKind kind);
    bool CanViewReconciliation();
    Task<StockReportOptions> OptionsAsync(CancellationToken ct = default);

    /// <summary>btn_submit_Click: the report for a product (or group) and, with warehouse-wise stock, a warehouse (or group).</summary>
    Task<Result<StockReport>> RunAsync(StockReportKind kind, int productId, int warehouseId, DateTime from, DateTime to, CancellationToken ct = default);

    /// <summary>frm_stock_reconcilation.btn_submit_Click: each product's stock on the date.</summary>
    Task<Result<StockReconciliation>> ReconciliationAsync(int productId, int warehouseId, DateTime asOn, CancellationToken ct = default);

    /// <summary>
    /// btn_save_Click: for each row with a physical stock, a Stock Excess (physical above the stock) or Stock Shortage
    /// (below) voucher of the difference, dated the reconciliation date, narration "Stock Reconciliation". The rows are
    /// keyed by <see cref="StockReports.Key"/>; empty ones are skipped.
    /// </summary>
    Task<Result<IReadOnlyList<StockReconciliationVoucher>>> SaveReconciliationAsync(int productId, int warehouseId, DateTime asOn,
        IReadOnlyDictionary<string, double> physical, CancellationToken ct = default);
}

public sealed class StockReportService(IStockReportRepository repository, IVoucherWriteService writer, ICurrentUser user) : IStockReportService
{
    public bool CanView(StockReportKind kind) => user.HasRight(StockReports.RightsItem(kind), "view");

    public bool CanViewReconciliation() => user.HasRight(StockReports.ReconciliationRight, "view");

    public async Task<StockReportOptions> OptionsAsync(CancellationToken ct = default)
    {
        var (warehouseWise, serials) = await repository.SettingsAsync(ct);
        return new StockReportOptions
        {
            Products = await repository.ProductsAsync(ct), Warehouses = await repository.WarehousesAsync(ct), WarehouseWise = warehouseWise, Serials = serials
        };
    }

    /// <summary>The checks both forms make before running their query, and the product / warehouse ids it covers.</summary>
    private async Task<Result<(IReadOnlyList<int> Products, IReadOnlyList<int>? Warehouses, bool WarehouseWise, bool Serials)>> FilterAsync(
        int productId, int warehouseId, CancellationToken ct)
    {
        Result<(IReadOnlyList<int>, IReadOnlyList<int>?, bool, bool)> Fail(string field, string message) =>
            Result<(IReadOnlyList<int>, IReadOnlyList<int>?, bool, bool)>.From(Result.Invalid(field, message));
        var (warehouseWise, serials) = await repository.SettingsAsync(ct);
        if (productId <= 0)
            return Fail("product", "Please Select Product");
        IReadOnlyList<int>? warehouses = null;
        if (warehouseWise)
        {
            if (warehouseId <= 0)
                return Fail("warehouse", "Please Select Warehouse");
            warehouses = await repository.MembersAsync(StockFilterMaster.Warehouse, warehouseId, ct);
            if (warehouses.Count == 0)
                return Fail("warehouse", "No Child In Warehouse");
        }
        else if (warehouseId > 0)
            return Fail("warehouse", "Please Unselect Warehouse");
        var products = await repository.MembersAsync(StockFilterMaster.Product, productId, ct);
        if (products.Count == 0)
            return Fail("product", "No Child In Product");
        return Result<(IReadOnlyList<int>, IReadOnlyList<int>?, bool, bool)>.Ok((products, warehouses, warehouseWise, serials));
    }

    public async Task<Result<StockReport>> RunAsync(StockReportKind kind, int productId, int warehouseId, DateTime from, DateTime to, CancellationToken ct = default)
    {
        if (!CanView(kind))
            return Result<StockReport>.From(Result.Forbidden($"You don't have rights to the {StockReports.Title(kind)}."));
        if (to.Date < from.Date)
            return Result<StockReport>.From(Result.Invalid("to", "To Date Cannot Be Below From Date"));
        var filter = await FilterAsync(productId, warehouseId, ct);
        if (!filter.Succeeded)
            return Result<StockReport>.From(filter);
        var (products, warehouses, warehouseWise, serials) = filter.Value;
        if (kind == StockReportKind.Ledger)
        {
            var lines = await repository.LedgerAsync(products, warehouses, from, to, ct);
            return Result<StockReport>.Ok(new StockReport
            {
                Kind = kind, ProductId = productId, WarehouseId = warehouseId, From = from.Date, To = to.Date,
                Result = StockReports.Ledger(lines, warehouseWise, serials), RowVouchers = lines.Select(l => (l.VoucherIndex, l.HeaderId)).ToList()
            });
        }
        var summary = await repository.SummaryAsync(products, warehouses, from, to, ct);
        return Result<StockReport>.Ok(new StockReport
        {
            Kind = kind, ProductId = productId, WarehouseId = warehouseId, From = from.Date, To = to.Date, Result = StockReports.Summary(summary, warehouseWise, serials)
        });
    }

    public async Task<Result<StockReconciliation>> ReconciliationAsync(int productId, int warehouseId, DateTime asOn, CancellationToken ct = default)
    {
        if (!CanViewReconciliation())
            return Result<StockReconciliation>.From(Result.Forbidden("You don't have rights to the Stock Reconcilation."));
        var filter = await FilterAsync(productId, warehouseId, ct);
        if (!filter.Succeeded)
            return Result<StockReconciliation>.From(filter);
        var (products, warehouses, _, _) = filter.Value;
        return Result<StockReconciliation>.Ok(new StockReconciliation
        {
            ProductId = productId, WarehouseId = warehouseId, AsOn = asOn.Date, Lines = await repository.ReconciliationAsync(products, warehouses, asOn, ct)
        });
    }

    public async Task<Result<IReadOnlyList<StockReconciliationVoucher>>> SaveReconciliationAsync(int productId, int warehouseId, DateTime asOn,
        IReadOnlyDictionary<string, double> physical, CancellationToken ct = default)
    {
        Result<IReadOnlyList<StockReconciliationVoucher>> Fail(Result r) => Result<IReadOnlyList<StockReconciliationVoucher>>.From(r);
        var run = await ReconciliationAsync(productId, warehouseId, asOn, ct);
        if (!run.Succeeded)
            return Fail(run);
        var (warehouseWise, _) = await repository.SettingsAsync(ct);
        // Every row with a physical stock: "Please Enter physical stock" for 0, as the desktop; the difference decides the voucher.
        var entries = new List<(StockReconciliationLine Line, double Difference, VoucherDefinition Type)>();
        foreach (var line in run.Value!.Lines)
        {
            if (!physical.TryGetValue(StockReports.Key(line), out var stock))
                continue;
            if (!double.IsFinite(stock) || stock == 0)
                return Fail(Result.Invalid(StockReports.Key(line), $"{line.ProductName}: Please Enter physical stock"));
            if (stock < 0 || stock > 1e9)
                return Fail(Result.Invalid(StockReports.Key(line), $"{line.ProductName}: enter a valid physical stock."));
            var difference = StockReports.Difference(line, stock);
            if (difference == 0)
                continue;  // (the desktop would save a voucher of no type here)
            entries.Add((line, difference, difference > 0 ? VoucherTypes.StockExcess : VoucherTypes.StockShortage));
        }
        if (entries.Count == 0)
            return Fail(Result.Invalid("", "Enter the physical stock of at least one product that differs from the stock in Manishee."));
        foreach (var type in entries.Select(e => e.Type).Distinct())
            if (!writer.Rights(type).Add)
                return Fail(Result.Forbidden($"You don't have rights to add a {type.Title}, which saving the reconciliation creates."));
        var saved = new List<StockReconciliationVoucher>();
        foreach (var (line, difference, type) in entries)
        {
            var product = await writer.ProductAsync(line.ProductId, ct);
            var unit = product?.Units.FirstOrDefault(u => u.Conversion == 1) ?? product?.Units.FirstOrDefault();
            if (product is null || unit is null)
                return Partial(saved, $"{line.ProductName}: Unit Not Found");
            var input = await writer.NewAsync(type, ct);
            input.Date = asOn.Date;
            input.DueDate = asOn.Date;
            input.CustomerOrderNo = "Stock Reconciliation";
            input.WarehouseId = warehouseWise ? line.WarehouseId : 0;
            input.UpdateStock = true;
            input.Lines =
            [
                new VoucherLineInput { ProductId = line.ProductId, UnitId = unit.UnitId, Quantity = Math.Abs(difference), Rate = Math.Round(line.AvgRate, 2), Description = product.PrintName }
            ];
            var result = await writer.SaveAsync(type, input, suspend: false, ct);
            if (!result.Succeeded)
            {
                var why = result.Error ?? string.Join(" ", result.FieldErrors.Values);
                return Partial(saved, $"{line.ProductName}: {type.Title} not saved - {why}");
            }
            saved.Add(new StockReconciliationVoucher(type.Title, type.Controller, result.Value!.Id, result.Value.Number, line.ProductName));
        }
        return Result<IReadOnlyList<StockReconciliationVoucher>>.Ok(saved);
    }

    /// <summary>A failure after some vouchers were saved: say which were.</summary>
    private static Result<IReadOnlyList<StockReconciliationVoucher>> Partial(List<StockReconciliationVoucher> saved, string message) =>
        Result<IReadOnlyList<StockReconciliationVoucher>>.From(Result.Conflict(saved.Count == 0 ? message
            : message + " Already saved: " + string.Join(", ", saved.Select(s => $"{s.Type} {s.Number} ({s.Product})")) + "."));
}
