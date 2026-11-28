using System.Globalization;
using Manishee.Data.Security;
using Manishee.Data.Vouchers;
using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Domain.Vouchers;
using Manishee.Services.Common;
using Manishee.Services.Security;
using Manishee.Services.Settings;

namespace Manishee.Services.Vouchers;

/// <summary>A loaded sheet: one cell map (grid column → text) per line, or why it could not be loaded.</summary>
public sealed record TransactionImportSheet(IReadOnlyList<Dictionary<string, string>> Rows, string? Error);

/// <summary>What Import did: the first validation error (nothing saved), or the vouchers saved, already there and failed.</summary>
public sealed class TransactionImportResult
{
    public string? Error { get; init; }

    /// <summary>The sheet line (1 = the first line under the header) the error is about.</summary>
    public int ErrorLine { get; init; }
    public IReadOnlyList<string> AlreadyInserted { get; init; } = [];
    public IReadOnlyList<string> Failed { get; init; } = [];
    public int Saved { get; init; }
}

/// <summary>A sheet line (1 = the first line under the header) that fails the import checks, and its first problem.</summary>
public sealed record TransactionImportLineError(int Line, string Message);

public interface ITransactionImportService
{
    bool CanView { get; }

    /// <summary>The Transaction box (LoadVoucherType).</summary>
    Task<IReadOnlyList<LookupItem>> VoucherTypesAsync(CancellationToken ct = default);

    /// <summary>LoadData: the first sheet's header row names the columns, each later row is a line.</summary>
    TransactionImportSheet Read(Stream file, string fileName);

    /// <summary>btn_save_Click_1's validation loop, run when the table loads: every line's first problem (empty when all lines are fine).</summary>
    Task<IReadOnlyList<TransactionImportLineError>> ValidateAsync(int voucherType, IReadOnlyList<IReadOnlyDictionary<string, string>> rows, CancellationToken ct = default);

    /// <summary>btn_save_Click_1: save each voucher not saved yet (the lines are checked again first, as the data may have changed since they loaded).</summary>
    Task<TransactionImportResult> ImportAsync(int voucherType, IReadOnlyList<IReadOnlyDictionary<string, string>> rows, CancellationToken ct = default);

    /// <summary>"Sample Excel File Download": an .xlsx with the voucher type's header row; null when the type has no sample.</summary>
    (string FileName, byte[] Content)? Template(int voucherType);
}

/// <summary>Admin › Transaction Import (frm_transaction_import).</summary>
public sealed class TransactionImportService(
    ITransactionImportRepository repository, IVoucherTypeChoices voucherTypes, IUserAdminRepository users, ICurrentUser user, TimeProvider clock)
    : ITransactionImportService
{
    public const string RightsItem = "Transaction Import";

    public bool CanView => user.HasRight(RightsItem, "view");

    public Task<IReadOnlyList<LookupItem>> VoucherTypesAsync(CancellationToken ct = default) => voucherTypes.ListAsync(ct);

    // ---------------------------------------------------------------- reading the sheet

    public TransactionImportSheet Read(Stream file, string fileName)
    {
        var ext = Path.GetExtension(fileName);
        if (ext != ".xls" && ext != ".xlsx")
            return new([], "Invalid Excel File");
        try
        {
            var sheet = ExcelFiles.ReadRows(file);
            if (sheet.Count == 0)
                return new([], "No Data Found");
            // Row 1: the column each sheet column fills (LoadData's renames, or a grid column's own name).
            var columns = sheet[0].Select(h => h is null ? null : TransactionImportColumns.ColumnFor(Convert.ToString(h, CultureInfo.InvariantCulture)!.Trim())).ToArray();

            var rows = new List<Dictionary<string, string>>();
            foreach (var cells in sheet.Skip(1))
            {
                var row = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                for (var c = 0; c < Math.Min(columns.Length, cells.Length); c++)
                {
                    if (columns[c] is not { } column || cells[c] is not { } value)
                        continue;
                    var text = CellText(column, value);
                    if (text.Length > 0)
                        row[column] = text;
                }
                if (row.Count > 0)  // rows left empty below the data are not lines
                    rows.Add(row);
            }
            return rows.Count == 0 ? new([], "No Data Found") : new(rows, null);
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            return new([], "Data Cannot be Loaded");
        }
    }

    /// <summary>A cell as the grid holds it: trimmed text; Date / Due Date / customer order date as dd-MM-yyyy (left empty when not a date).</summary>
    private static string CellText(string column, object value)
    {
        if (TransactionImportColumns.DateColumns.Contains(column))
        {
            DateTime? date = value switch
            {
                DateTime d => d,
                double n when n is > 0 and < 2958466 => DateTime.FromOADate(n),
                _ => ExcelFiles.ParseDate(Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim() ?? "")
            };
            return date?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture) ?? "";
        }
        return value switch
        {
            DateTime d => d.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture),
            double n => n.ToString(CultureInfo.InvariantCulture),
            _ => Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim() ?? ""
        };
    }
    // ---------------------------------------------------------------- import

    private sealed record Line(int Number, IReadOnlyDictionary<string, string> Cells)
    {
        public string this[string column] => Cells.TryGetValue(column, out var v) ? v?.Trim() ?? "" : "";
    }

    /// <summary>What the line checks look names up in, read once per sheet.</summary>
    private sealed record CheckData(
        TransactionImportLookups Lookups, TransactionImportTypeSettings Settings, IReadOnlyDictionary<int, TransactionImportProduct> Products,
        IReadOnlyDictionary<int, TransactionImportAccount> Accounts, IReadOnlySet<int>? DebitGroup, IReadOnlySet<int>? CreditGroup, DateTime Today,
        IReadOnlySet<(string Number, int Year)> Saved);

    private static int Id(IReadOnlyDictionary<string, int> map, string name) =>
        map.TryGetValue(TransactionImportRepository.Key(name), out var id) ? id : 0;

    private async Task<CheckData> CheckDataAsync(int voucherType, IReadOnlyList<Line> lines, CancellationToken ct)
    {
        var lookups = await repository.LookupsAsync(ct);
        var settings = await repository.TypeSettingsAsync(voucherType, ct);
        var products = await repository.ProductsAsync(lines.Select(l => Id(lookups.Products, l["fproduct"])).ToHashSet(), ct);
        var accountIds = lines.SelectMany(l => new[] { Id(lookups.Accounts, l["fdebitacc"]), Id(lookups.Accounts, l["fcreditacc"]) }).ToHashSet();
        var accounts = await repository.AccountsAsync(accountIds, ct);
        IReadOnlySet<int>? debitGroup = settings.DebitGroup != 0 ? await repository.GroupAccountsAsync(settings.DebitGroup, ct) : null;
        IReadOnlySet<int>? creditGroup = settings.CreditGroup != 0 ? await repository.GroupAccountsAsync(settings.CreditGroup, ct) : null;

        // The voucher numbers already in the database for this voucher index and financial year (fl_header vno / vind / ffinid).
        var saved = new HashSet<(string, int)>();
        foreach (var key in lines.Select(l => (Number: l["fvoucherno"], Year: Id(lookups.FinancialYears, l["ffinid"])))
                     .Where(k => k.Number.Length > 0 && k.Year != 0).Distinct())
            if (await repository.HeaderIdAsync(voucherType, key.Year, key.Number, ct) > 0)
                saved.Add(key);
        return new CheckData(lookups, settings, products, accounts, debitGroup, creditGroup, clock.GetLocalNow().DateTime.Date, saved);
    }

    public async Task<IReadOnlyList<TransactionImportLineError>> ValidateAsync(int voucherType, IReadOnlyList<IReadOnlyDictionary<string, string>> rows, CancellationToken ct = default)
    {
        if (voucherType <= 0 || rows.Count == 0)
            return [];
        var lines = rows.Select((r, i) => new Line(i + 1, r)).ToList();
        var data = await CheckDataAsync(voucherType, lines, ct);
        return lines.Select(l => (l.Number, Message: CheckLine(voucherType, l, data)))
            .Where(e => e.Message is not null).Select(e => new TransactionImportLineError(e.Number, e.Message!)).ToList();
    }

    /// <summary>The validation loop's checks for one line, in the desktop's order: the first problem, or null when the line is fine.</summary>
    private string? CheckLine(int voucherType, Line line, CheckData data)
    {
        var lookups = data.Lookups;
        var typeName = line["fvouchertype"];
        if (typeName.Length == 0)
            return "voucher type Cannot be Empty";
        var type = Id(lookups.VoucherTypes, typeName);
        if (type == 0)
            return "voucher type Cannot be Found";
        if (type != voucherType)
            return "Selected voucher type and Save voucher type not equal";
        var stock = TransactionImportColumns.IsStockVoucher(type);

        if (line["fvoucherno"].Length == 0)
            return "voucher no Cannot be Empty";
        if (line["ffinid"].Length == 0)
            return "Financial year cannot be empty";
        var year = Id(lookups.FinancialYears, line["ffinid"]);
        if (year == 0)
            return "Financial Year Cannot be Found";
        if (data.Saved.Contains((line["fvoucherno"], year)))
            return $"Voucher no {line["fvoucherno"]} already present in database for financial year {line["ffinid"]}";

        var productName = line["fproduct"];
        if (productName.Length == 0)
            return "Product Cannot be Empty";
        var productId = Id(lookups.Products, productName);
        if (productId == 0)
            return "Product Not Found";

        var (date, dateOk) = GridDate(line["fdate"]);
        if (!dateOk)
            return "Date Error";
        if (date is null)
            return "Date Cannot be Empty";
        if (date > data.Today)
            return "Date cannot be a future date.";

        if (year != user.FinancialYearId)
            return "Financial year not matched";
        if (TransactionImportColumns.IsOpeningStock(type))
        {
            var from = lookups.YearStarts.GetValueOrDefault(year);
            if (date != new DateTime(Math.Max(from, 1), 3, 31))
                return $"Last financial year date only {from}-03-31 in date column";
        }

        if (!stock)
        {
            var (due, dueOk) = GridDate(line["fduedate"]);
            if (!dueOk)
                return "DueDate Error";
            if (due is null)
                return "DueDate Cannot be Empty";
            if (date > due)
                return "Date cannot be greater than DueDate";
            if (line["fcurrency"].Length == 0)
                return "Currency Cannot be Empty";
        }

        var unit = line["funit"];
        if (unit.Length > 0)
        {
            var unitId = Id(lookups.Units, unit);
            if (unitId == 0 || !data.Products.TryGetValue(productId, out var p) || !p.UnitColumns.ContainsKey(unitId))
                return $"Please Check Product Unit For {productName}";
        }

        if (!stock)
        {
            var debit = Id(lookups.Accounts, line["fdebitacc"]);
            var credit = Id(lookups.Accounts, line["fcreditacc"]);
            if (line["fdebitacc"].Length == 0)
                return "Debitacc Cannot be Empty";
            if (debit == 0)
                return "Debitacc Not Found";
            if (data.DebitGroup is not null && !data.DebitGroup.Contains(debit))
                return "Debitacc not found in group";
            if (line["fcreditacc"].Length == 0)
                return "Creditacc Cannot be Empty";
            if (credit == 0)
                return "Creditacc Not Found";
            if (debit == credit)
                return "DebitAcc and Creditacc are Same,Please Change";
            if (data.CreditGroup is not null && !data.CreditGroup.Contains(credit))
                return "Creditacc not found in group";
        }

        if (TransactionImportColumns.NeedsBillNo(type))
        {
            if (line["fcustomerorderno"].Length == 0)
                return "Narration or Bill no cannot be empty";
            var (billDate, billOk) = GridDate(line["fcustomerorderdate"]);
            if (!billOk)
                return "Customer Order Date or Bill Date Error";
            if (billDate is null)
                return "Customer Order Date or Bill Date cannot be empty";
        }

        var warehouse = Id(lookups.Warehouses, line["fwarehouse"]);
        var updateStock = line["finvupdate"].ToUpperInvariant();
        if (updateStock != "YES" && updateStock != "NO")
            return "Update Stock is not yes or no";
        if (updateStock == "YES")
        {
            if (lookups.WarehouseWiseStock && warehouse == 0)
                return "Please Enter Warehouse";
            if (!lookups.WarehouseWiseStock && warehouse != 0)
                return "Please Remove Warehouse";
        }

        if (Number(line["fqty"]) == 0)
            return "Qty Cannot be Empty";
        return null;
    }

    public async Task<TransactionImportResult> ImportAsync(int voucherType, IReadOnlyList<IReadOnlyDictionary<string, string>> rows, CancellationToken ct = default)
    {
        if (voucherType <= 0)
            return new TransactionImportResult { Error = "Please select voucher" };
        if (rows.Count == 0)
            return new TransactionImportResult { Error = "No Data Found" };

        var lines = rows.Select((r, i) => new Line(i + 1, r)).ToList();
        var data = await CheckDataAsync(voucherType, lines, ct);
        var (lookups, settings, products, accounts) = (data.Lookups, data.Settings, data.Products, data.Accounts);

        // The lines are checked when the table loads (ValidateAsync); this guards against data changed since (or a tampered post). Nothing is saved then.
        foreach (var line in lines)
            if (CheckLine(voucherType, line, data) is { } error)
                return new TransactionImportResult { Error = error, ErrorLine = line.Number };

        // The lines grouped into vouchers (voucher no + financial year); one already in the database failed the checks above.
        var vouchers = lines.GroupBy(l => (Number: l["fvoucherno"], Year: Id(lookups.FinancialYears, l["ffinid"])))
            .Select(g => (g.Key.Number, g.Key.Year, YearName: g.First()["ffinid"], Lines: g.ToList())).ToList();
        var existing = new List<string>();

        // ---- save (the second loop): each voucher on its own; one failing does not stop the others.
        var me = await users.GetAsync(user.UserId, ct);
        var now = clock.GetLocalNow().DateTime;
        var failed = new List<string>();
        var savedCount = 0;
        foreach (var (number, year, yearName, voucherLines) in vouchers)
        {
            var write = BuildVoucher(voucherType, number, year, voucherLines, lookups, settings, products, accounts, me?.RoleId ?? 0, now);
            switch (await repository.SaveAsync(write, ct))
            {
                case TransactionImportSaveOutcome.Saved: savedCount++; break;
                case TransactionImportSaveOutcome.AlreadyExists: existing.Add(VoucherText(number, yearName)); break;
                default: failed.Add(VoucherText(number, yearName)); break;
            }
        }
        return new TransactionImportResult { AlreadyInserted = existing, Failed = failed, Saved = savedCount };
    }

    private static string VoucherText(string number, string yearName) => $"voucher no {number} financial year {yearName}";

    private TransactionImportVoucherWrite BuildVoucher(int type, string number, int year, List<Line> lines, TransactionImportLookups lookups,
        TransactionImportTypeSettings settings, IReadOnlyDictionary<int, TransactionImportProduct> products,
        IReadOnlyDictionary<int, TransactionImportAccount> accounts, int roleId, DateTime now)
    {
        var stock = TransactionImportColumns.IsStockVoucher(type);
        var first = lines[0];
        var today = now.Date;

        // Currency: stock vouchers without one take the first currency; the conversion box follows it (LoadConversionForCurrency).
        var currencyName = first["fcurrency"];
        var currency = stock && currencyName.Length == 0 ? lookups.FirstCurrency : Id(lookups.Currencies, currencyName);

        var writes = lines.Select(line =>
        {
            var productId = Id(lookups.Products, line["fproduct"]);
            products.TryGetValue(productId, out var product);
            var debit = Id(lookups.Accounts, line["fdebitacc"]);
            var unitId = Id(lookups.Units, line["funit"]);
            var quantity = Number(line["fqty"]);
            var quantity2 = settings.InventorySign switch { "-" => -quantity, "+" => quantity, _ => 0 };
            var conversion = line["funit"].Length > 0 && unitId != 0 && product is not null ? Conversion(product, unitId) : 0;
            var account = accounts.GetValueOrDefault(debit);
            return new TransactionImportLineWrite
            {
                Date = GridDate(line["fdate"]).Date ?? new DateTime(1900, 1, 1),
                DueDate = line["fduedate"].Length == 0 ? today : GridDate(line["fduedate"]).Date ?? new DateTime(1900, 1, 1),
                DebitAccount = debit,
                CreditAccount = Id(lookups.Accounts, line["fcreditacc"]),
                State = stock ? 0 : account?.State ?? 0,
                ProductId = productId,
                CostCenterId = Id(lookups.CostCenters, line["fcostcenter"]),
                WarehouseId = Id(lookups.Warehouses, line["fwarehouse"]),
                // Customers / suppliers (account types 7-9) post to accounts when the settings update finance.
                UpdateFinance = account is { AccountType: 7 or 8 or 9 } && settings.UpdateFinance,
                TaxId = Id(lookups.Taxes, line["ftax"]),
                UnitId = unitId,
                Conversion = conversion,
                BaseUnit = product?.BaseUnit ?? 0,
                Quantity = quantity,
                Quantity2 = quantity2,
                PostQuantity = conversion * quantity2 + 0d,  // + 0: no negative zero without a unit
                Rate = Number(line["frate"]),
                Gross = Number(line["fgross"]),
                Screen = TransactionImportColumns.ScreenDataColumns.ToDictionary(c => c, c => Number(line[c]), StringComparer.OrdinalIgnoreCase),
                Extras = Cells(line, Enumerable.Range(1, 15).Select(i => $"fextra{i}"))
            };
        }).ToList();

        return new TransactionImportVoucherWrite
        {
            Type = type, FinancialYearId = year, Number = number, CurrencyId = currency,
            ExchangeRate = lookups.CurrencyRates.GetValueOrDefault(currency),
            UpdateStock = first["finvupdate"].Equals("YES", StringComparison.OrdinalIgnoreCase),
            CustomerOrderNo = first["fcustomerorderno"],
            CustomerOrderDate = first["fcustomerorderdate"].Length == 0 ? today : GridDate(first["fcustomerorderdate"]).Date ?? new DateTime(1900, 1, 1),
            UserId = user.UserId, RoleId = roleId, Now = now, Version = "Manishee 1.1", ComputerName = "Manishee Web",
            Custom = Cells(first, Enumerable.Range(1, 30).Select(i => $"fcustom{i}")),
            Footer = Cells(first, Enumerable.Range(0, 17).SelectMany(i => new[] { $"fscreenper{i}", $"fscreenvalue{i}", $"fscreenAccpost{i}" })),
            Lines = writes
        };
    }

    /// <summary>
    /// The unit's conversion: 1 for funit1 - funit3, else its fl_unitconversion rate (1 when none). (The desktop meant this, but
    /// reads a "Count" column the query does not return, so it stores 0.)
    /// </summary>
    private static double Conversion(TransactionImportProduct product, int unitId)
    {
        if (!product.UnitColumns.TryGetValue(unitId, out var column) || column.Length == 0)
            return 0;
        if (column is "funit1" or "funit2" or "funit3")
            return 1;
        var rate = product.Rates.GetValueOrDefault(column);
        return rate <= 0 ? 1 : rate;
    }

    private static Dictionary<string, string> Cells(Line line, IEnumerable<string> columns) =>
        columns.Select(c => (c, line[c])).Where(x => x.Item2.Length > 0).ToDictionary(x => x.c, x => x.Item2, StringComparer.OrdinalIgnoreCase);

    /// <summary>Convert.ToDouble: 0 when empty or not a number.</summary>
    private static double Number(string text) =>
        double.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var n) ? n : 0;

    /// <summary>
    /// A grid date: dd-MM-yyyy read by position as the desktop does, or another day-first date typed into the grid.
    /// (null, true) when empty, (null, false) when not a date.
    /// </summary>
    private static (DateTime? Date, bool Ok) GridDate(string text)
    {
        if (text.Length == 0)
            return (null, true);
        if (text.Length >= 10 && DateTime.TryParseExact($"{text.Substring(6, 4)}-{text.Substring(3, 2)}-{text[..2]}", "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
            return (d, true);
        return ExcelFiles.ParseDate(text) is { } other ? (other, true) : (null, false);
    }

    // ---------------------------------------------------------------- sample file

    public (string FileName, byte[] Content)? Template(int voucherType)
    {
        var name = TransactionImportColumns.TemplateName(voucherType);
        return name is null ? null : (name + ".xlsx", ExcelFiles.Xlsx(TransactionImportColumns.TemplateHeaders(voucherType)));
    }
}
