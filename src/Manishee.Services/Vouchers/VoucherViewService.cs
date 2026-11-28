using System.Globalization;
using Manishee.Data.Vouchers;
using Manishee.Domain.Common;
using Manishee.Domain.Vouchers;
using Manishee.Services.Security;

namespace Manishee.Services.Vouchers;

/// <summary>A grid cell: display text, plus the amount for percentage columns (e.g. "9%" / "225.00").</summary>
public sealed record VoucherCell(string Text, string? Amount = null, bool Numeric = false);

public sealed record VoucherLineView(int No, IReadOnlyList<VoucherCell> Cells, double Net);

public sealed record VoucherAmount(string Label, double Amount, double? Percent = null);

/// <summary>A footer input as stored: fscreenperN (the typed value) and fscreenvalueN (its amount).</summary>
public sealed record VoucherFooterLine(string Label, double Input, double Amount, bool IsPercent);

public sealed class VoucherView
{
    public required VoucherDefinition Type { get; init; }
    public required StoredVoucherHeader Header { get; init; }
    public required VoucherSettings Settings { get; init; }
    public required IReadOnlyList<VoucherColumn> Columns { get; init; }
    public required IReadOnlyList<VoucherLineView> Lines { get; init; }
    public required IReadOnlyList<(string Label, string Value)> CustomFields { get; init; }

    /// <summary>Sum of each add-to-net column (Gross, Discount, CGST, ...), non-zero only.</summary>
    public required IReadOnlyList<VoucherAmount> Breakdown { get; init; }
    public required IReadOnlyList<VoucherAmount> FooterCharges { get; init; }

    /// <summary>Footer inputs not added to the net, as entered (input and its amount).</summary>
    public IReadOnlyList<VoucherFooterLine> OtherFooter { get; init; } = [];
    public required double LinesNet { get; init; }
    public required double RoundOff { get; init; }
    public required double Net { get; init; }

    /// <summary>Journal kind: the lines' debits and credits (their net is 0).</summary>
    public double JournalDebit { get; init; }
    public double JournalCredit { get; init; }

    /// <summary>False when the stored net differs from lines + footer + round-off; null when not checked (imported vouchers).</summary>
    public bool? TotalsMatch { get; init; }

    public int? PreviousId { get; init; }
    public int? NextId { get; init; }

    public string Money(double value) => VoucherFormat.Number(value, Header.CurrencyDecimals);
}

public static class VoucherFormat
{
    public static string Number(double value, int decimals) =>
        value.ToString("#,##0." + new string('0', Math.Clamp(decimals, 0, 6)), CultureInfo.InvariantCulture).TrimEnd('.');

    public static string Percent(double value) => value.ToString("0.##", CultureInfo.InvariantCulture) + "%";
}

public interface IVoucherViewService
{
    bool CanView(VoucherDefinition type);
    Task<(IReadOnlyList<FinancialYear> Years, int Current)> YearsAsync(CancellationToken ct = default);
    /// <summary>One page of the register; a page size not in <see cref="VoucherViewService.PageSizes"/> falls back to the default.</summary>
    Task<VoucherPage> ListAsync(VoucherDefinition type, int financialYearId, string? search, int page, int pageSize, CancellationToken ct = default);
    Task<Result<VoucherView>> GetAsync(VoucherDefinition type, int id, CancellationToken ct = default);

    /// <summary>The entry form's Prev / Next (frm_salinv btn_prev / btn_next) in the selected financial year.</summary>
    Task<(int? Previous, int? Next)> NeighboursAsync(VoucherDefinition type, int id, CancellationToken ct = default);

    /// <summary>The selected financial year's vouchers of the type, in register order (Resave Voucher).</summary>
    Task<IReadOnlyList<VoucherNumberItem>> NumbersAsync(VoucherDefinition type, CancellationToken ct = default);
}

public sealed class VoucherViewService(IVoucherRepository vouchers, ICurrentUser user, IVoucherWriteRepository options) : IVoucherViewService
{
    /// <summary>Register rows per page: the default and the choices offered.</summary>
    public const int PageSize = 20;
    public static readonly IReadOnlyList<int> PageSizes = [20, 30, 40, 50];
    private static readonly HashSet<string> QuantityColumns = new(StringComparer.OrdinalIgnoreCase) { "fqty", "fqty2", "ffreeQty", "fpostqty" };

    // Columns whose stored value is an id, shown by name (resolved in the repository as "_name").
    private static readonly Dictionary<string, string> NameColumns = new(StringComparer.OrdinalIgnoreCase)
    {
        ["fprodid"] = "_product", ["fdesc"] = "_productprint", ["funit"] = "_unit", ["ftax"] = "_tax",
        ["fcostcenter"] = "_costcenter", ["fwarehouse"] = "_warehouse", ["fdebitacc"] = "_debitacc", ["fcreditacc"] = "_creditacc"
    };

    public bool CanView(VoucherDefinition type) => user.HasRight(type.RightsItem, "view");

    public async Task<(IReadOnlyList<FinancialYear> Years, int Current)> YearsAsync(CancellationToken ct = default) =>
        (await vouchers.FinancialYearsAsync(ct), user.FinancialYearId > 0 ? user.FinancialYearId : await vouchers.CurrentFinancialYearAsync(ct));

    public async Task<(int? Previous, int? Next)> NeighboursAsync(VoucherDefinition type, int id, CancellationToken ct = default) =>
        await vouchers.NeighboursAsync(type, (await YearsAsync(ct)).Current, id, ct);

    public async Task<IReadOnlyList<VoucherNumberItem>> NumbersAsync(VoucherDefinition type, CancellationToken ct = default) =>
        await vouchers.NumbersAsync(type, (await YearsAsync(ct)).Current, ct);

    public Task<VoucherPage> ListAsync(VoucherDefinition type, int financialYearId, string? search, int page, int pageSize, CancellationToken ct = default) =>
        vouchers.ListAsync(type, financialYearId, search, page, PageSizes.Contains(pageSize) ? pageSize : PageSize, ct);

    public async Task<Result<VoucherView>> GetAsync(VoucherDefinition type, int id, CancellationToken ct = default)
    {
        var stored = id > 0 ? await vouchers.GetAsync(type, id, ct) : null;
        if (stored is null)
            return Result<VoucherView>.From(Result.NotFound($"{type.Title} not found."));
        var settings = await vouchers.SettingsAsync(type.Index, ct);
        var comboValues = settings.CustomFields.Any(f => f.Kind == CustomFieldKind.Combobox)
            ? await options.CustomOptionsAsync(type.Index, ct)
            : null;
        return Result<VoucherView>.Ok(Build(type, settings, stored, comboValues));
    }

    /// <summary>Builds the read-only view. Line net = sum of the add-to-net columns, as frm_salinv's footer totals do.</summary>
    public static VoucherView Build(VoucherDefinition type, VoucherSettings settings, StoredVoucher stored,
        IReadOnlyDictionary<int, IReadOnlyList<Manishee.Domain.Masters.LookupItem>>? comboValues = null)
    {
        var header = stored.Header;
        var decimals = header.CurrencyDecimals;
        var visible = settings.Columns.Where(c => c.Visible).ToList();
        var netColumns = settings.NetColumns.ToList();
        // Journal kind: a row holds credit − debit in fdebitamount (a debit negated); shown as the Debit / Credit columns.
        var journal = type.Kind == VoucherKind.Journal;
        double journalDebit = 0, journalCredit = 0;

        var lines = new List<VoucherLineView>();
        foreach (var (stored0, index) in stored.Lines.Select((r, i) => (r, i)))
        {
            var row = stored0;
            if (journal)
            {
                var amount = Num(row, "fdebitamount");
                journalDebit += amount < 0 ? -amount : 0;
                journalCredit += amount > 0 ? amount : 0;
                var shown = new Dictionary<string, object?>(row, StringComparer.OrdinalIgnoreCase)
                {
                    ["fdebitamount"] = amount < 0 ? -amount : null,
                    ["fcreditamount"] = amount > 0 ? amount : null
                };
                row = shown;
            }
            var unitDecimals = (int)Num(row, "_unitdecimals");
            var cells = visible.Select(c => Cell(c, row, index + 1, decimals, unitDecimals)).ToList();
            lines.Add(new VoucherLineView(index + 1, cells, netColumns.Sum(c => Num(row, c.DbName))));
        }

        var breakdown = netColumns
            .GroupBy(c => c.Caption.Length > 0 ? c.Caption : c.DbName)
            .Select(g => new VoucherAmount(g.Key, stored.Lines.Sum(r => g.Sum(c => Num(r, c.DbName)))))
            .Where(a => Math.Abs(a.Amount) >= 0.005)
            .ToList();

        double Footer(string column, int slot) => stored.Footer.TryGetValue($"{column}{slot}", out var v) && v is not null and not DBNull
            ? Convert.ToDouble(v, CultureInfo.InvariantCulture) : 0;

        bool IsPercent(VoucherFooterInput f) => string.Equals(f.FormulaType, "Percentage", StringComparison.OrdinalIgnoreCase);
        // Add-to-net footers are part of the totals; the others are shown as entered (input and amount).
        var charges = settings.FooterInputs
            .Where(f => f.Visible && f.AddToNet && Math.Abs(Footer("fscreenvalue", f.Slot)) >= 0.005)
            .Select(f => new VoucherAmount(f.Label, Footer("fscreenvalue", f.Slot), IsPercent(f) ? Footer("fscreenper", f.Slot) : null))
            .ToList();
        var otherFooter = settings.FooterInputs
            .Where(f => f.Visible && !f.AddToNet && (Footer("fscreenper", f.Slot) != 0 || Math.Abs(Footer("fscreenvalue", f.Slot)) >= 0.005))
            .Select(f => new VoucherFooterLine(f.Label, Footer("fscreenper", f.Slot), Footer("fscreenvalue", f.Slot), IsPercent(f)))
            .ToList();
        var footerToNet = settings.FooterInputs.Where(f => f.AddToNet).Sum(f => Footer("fscreenvalue", f.Slot));

        var linesNet = lines.Sum(l => l.Net);
        var roundOff = Footer("fscreenvalue", VoucherSettings.RoundOffSlot);
        var hasFooter = stored.Footer.Count > 0;
        var net = hasFooter ? Footer("fscreenvalue", VoucherSettings.NetSlot) : Math.Abs(header.InvoiceTotal);
        bool? match = header.Status == VoucherStatus.Import || !hasFooter
            ? null
            : Math.Abs(linesNet + footerToNet + roundOff - net) < 0.011;

        comboValues ??= new Dictionary<int, IReadOnlyList<Manishee.Domain.Masters.LookupItem>>();
        var custom = settings.CustomFields
            .Where(f => f.Visible && stored.Custom.ContainsKey(f.Slot))
            .Select(f => (f.Label, CustomValue(f, stored.Custom[f.Slot], comboValues)))
            .Where(f => f.Item2.Length > 0)
            .ToList();

        return new VoucherView
        {
            Type = type, Header = header, Settings = settings, Columns = visible, Lines = lines, CustomFields = custom,
            Breakdown = breakdown, FooterCharges = charges, OtherFooter = otherFooter, LinesNet = linesNet, RoundOff = roundOff, Net = net, TotalsMatch = match,
            JournalDebit = journalDebit, JournalCredit = journalCredit,
            PreviousId = stored.PreviousId, NextId = stored.NextId
        };
    }

    private static VoucherCell Cell(VoucherColumn column, IReadOnlyDictionary<string, object?> row, int no, int decimals, int unitDecimals)
    {
        if (string.Equals(column.DbName, "SNo", StringComparison.OrdinalIgnoreCase))
            return new VoucherCell(no.ToString(CultureInfo.InvariantCulture), Numeric: true);

        if (NameColumns.TryGetValue(column.DbName, out var nameKey))
        {
            var name = Text(row, nameKey);
            if (name.Length == 0 && nameKey == "_productprint")
                name = Text(row, "_product");
            return new VoucherCell(name);
        }

        if (!row.TryGetValue(column.DbName, out var raw) || raw is null or DBNull)
            return new VoucherCell("");
        if (raw is string s)
            return new VoucherCell(s.Trim());
        if (!IsNumber(raw))
            return new VoucherCell(Convert.ToString(raw, CultureInfo.InvariantCulture) ?? "");

        var value = Convert.ToDouble(raw, CultureInfo.InvariantCulture);
        if (QuantityColumns.Contains(column.DbName))
            return new VoucherCell(VoucherFormat.Number(value, unitDecimals), Numeric: true);

        var isPercent = column.AmountColumn is not null && string.Equals(column.FormulaType, "Percentage", StringComparison.OrdinalIgnoreCase);
        if (isPercent)
        {
            var amount = Num(row, column.AmountColumn!);
            return new VoucherCell(value == 0 ? "" : VoucherFormat.Percent(value),
                amount == 0 ? null : VoucherFormat.Number(amount, decimals), Numeric: true);
        }
        return new VoucherCell(VoucherFormat.Number(value, decimals), Numeric: true);
    }

    /// <summary>A stored custom value as shown: empty markers (1950/1900 dates, 0 numbers) blank, dates dd-MM-yyyy,
    /// a combobox's id as its value's name.</summary>
    private static string CustomValue(VoucherCustomField field, string value,
        IReadOnlyDictionary<int, IReadOnlyList<Manishee.Domain.Masters.LookupItem>> comboValues)
    {
        switch (field.Kind)
        {
            case CustomFieldKind.Date or CustomFieldKind.MaskedDate:
                return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
                    ? d.Year <= 1950 ? "" : d.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)
                    : value;
            case CustomFieldKind.Number or CustomFieldKind.Decimal:
                return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var n) && n == 0 ? "" : value;
            case CustomFieldKind.Combobox:
                if (!int.TryParse(value, out var id) || id == 0)
                    return "";
                return comboValues.TryGetValue(field.Slot, out var opts) ? opts.FirstOrDefault(o => o.Id == id)?.Name ?? value : value;
            default:
                return value;
        }
    }

    private static bool IsNumber(object v) => v is double or float or decimal or int or long or short or byte;

    private static double Num(IReadOnlyDictionary<string, object?> row, string key) =>
        row.TryGetValue(key, out var v) && v is not null and not DBNull && IsNumber(v) ? Convert.ToDouble(v, CultureInfo.InvariantCulture) : 0;

    private static string Text(IReadOnlyDictionary<string, object?> row, string key) =>
        row.TryGetValue(key, out var v) && v is not null and not DBNull ? Convert.ToString(v, CultureInfo.InvariantCulture)?.Trim() ?? "" : "";
}
