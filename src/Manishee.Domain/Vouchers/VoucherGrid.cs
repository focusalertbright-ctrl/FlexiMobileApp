using System.Globalization;

namespace Manishee.Domain.Vouchers;

/// <summary>What a grid column is on the web form.</summary>
public enum GridRole
{
    /// <summary>SNo: the line number.</summary>
    Number,
    Party, Account, CostCenter, Warehouse,
    Product, Description, Unit, Tax, Quantity, Rate,

    /// <summary>A percentage / value the user types (fdisper, fpackingper, fbeforetaxper3 ...).</summary>
    Entry,

    /// <summary>A tax rate filled from the line's tax (fcgstper, fsgstper, figstper, fcessper).</summary>
    TaxRate,

    /// <summary>An amount the calculator works out (fgross, ftaxableval, fdisval, fcgstval ...): shown, not typed.</summary>
    Amount,

    /// <summary>A line extra field fextraN (fl_extrabodyN), of its settings field type.</summary>
    Extra,

    /// <summary>Cash vouchers: the amount (fgross); journal kind: the debit / credit amounts.</summary>
    CashAmount, Debit, Credit,

    /// <summary>flinkstatus0: the voucher the line is linked to (supply chain Link), shown read-only.</summary>
    LinkStatus,

    /// <summary>A column the web form does not offer (fmrp, fconv, flink...): shown empty and read-only.</summary>
    Other
}

/// <summary>A grid column as the form shows it: its settings, role, caption and view.</summary>
public sealed record GridColumn(VoucherColumn Setting, GridRole Role)
{
    public string DbName => Setting.DbName;

    /// <summary>The settings' Fieldname (the desktop's HeaderText); the column name when none is set.</summary>
    public string Caption => Setting.Caption.Length > 0 ? Setting.Caption : Setting.DbName;

    /// <summary>"Readonly": the cell cannot be typed in (preloads and formulas still fill it).</summary>
    public bool ReadOnly => string.Equals(Setting.View, "Readonly", StringComparison.OrdinalIgnoreCase);

    /// <summary>"Mandatory": saving needs a value ("Please Give the Values in {caption}").</summary>
    public bool Mandatory => string.Equals(Setting.View, "Mandatory", StringComparison.OrdinalIgnoreCase);

    /// <summary>width 1-4: the desktop's 100 px per unit.</summary>
    public int Width => Setting.Width;

    public ExtraFieldType FieldType => ExtraFields.TypeOf(Setting.FieldType);
}

/// <summary>fieldtypesN of an extra column (ActivateDgvForExtraColumnDGV): how it is typed and stored.</summary>
public enum ExtraFieldType { Text, MultilineText, Number, Decimal, Date, MaskedDate, Combobox }

public static class ExtraFields
{
    public static ExtraFieldType TypeOf(string? fieldType) => (fieldType ?? "").Trim().ToLowerInvariant() switch
    {
        "multiline text" or "multiline" => ExtraFieldType.MultilineText,
        "number" => ExtraFieldType.Number,
        "decimal" => ExtraFieldType.Decimal,
        "date" => ExtraFieldType.Date,
        "masked date" => ExtraFieldType.MaskedDate,
        "combobox" => ExtraFieldType.Combobox,
        _ => ExtraFieldType.Text
    };

    /// <summary>The desktop's box lengths: Text 100, Multiline Text 1000 (MaxInputLength).</summary>
    public static int MaxLength(ExtraFieldType type) => type == ExtraFieldType.MultilineText ? 1000 : 100;

    public static bool IsDate(ExtraFieldType type) => type is ExtraFieldType.Date or ExtraFieldType.MaskedDate;

    /// <summary>
    /// frm_salinv's save of an extra cell: dates as dates (an empty one is 1950-01-01), Number / Decimal / Combobox as
    /// numbers (empty is 0), text as typed. Null value = the text does not fit the type.
    /// </summary>
    public static (object? Value, string? Error) Parse(ExtraFieldType type, string? text, string caption)
    {
        var raw = text?.Trim() ?? "";
        switch (type)
        {
            case ExtraFieldType.Date or ExtraFieldType.MaskedDate:
                if (raw.Length == 0)
                    return (new DateTime(1950, 1, 1), null);
                return DateTime.TryParseExact(raw, ["yyyy-MM-dd", "dd/MM/yyyy", "dd-MM-yyyy"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
                    ? (d, null) : (null, $"{caption}: enter a date.");
            case ExtraFieldType.Number or ExtraFieldType.Combobox:
                if (raw.Length == 0)
                    return ("0", null);
                return long.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n)
                    ? (n.ToString(CultureInfo.InvariantCulture), null) : (null, $"{caption}: enter a whole number.");
            case ExtraFieldType.Decimal:
                if (raw.Length == 0)
                    return ("0", null);
                return double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var x) && double.IsFinite(x)
                    ? (x.ToString(CultureInfo.InvariantCulture), null) : (null, $"{caption}: enter a number.");
            default:
                return raw.Length > MaxLength(type) ? (null, $"{caption}: at most {MaxLength(type)} characters.") : (raw, null);
        }
    }

    /// <summary>An extra cell is empty for the Mandatory check: blank, 0, or the 1950 empty date.</summary>
    public static bool IsEmpty(ExtraFieldType type, string? text)
    {
        var raw = text?.Trim() ?? "";
        return raw.Length == 0 || (type is ExtraFieldType.Number or ExtraFieldType.Decimal or ExtraFieldType.Combobox && raw == "0");
    }
}

/// <summary>
/// The voucher grid as frm_salinv builds it from Transaction Settings (ICommonFunctions.ActivateDgvForExtraColumnDGV): the
/// columns whose view is Normal, Readonly or Mandatory, captioned by their Fieldname, in the grid's own column order
/// (columnindex) with the "index" settings moved to their place (DisplayIndex), each width × 100 px.
/// </summary>
public static class VoucherGrid
{
    private static bool Shown(VoucherColumn c) => c.View.Trim().ToLowerInvariant() is "normal" or "readonly" or "mandatory";

    /// <summary>
    /// fextra1 holds the line's description on product vouchers, Contra and Opening Balance (frm_salinv saves fdesc into
    /// it whatever the grid shows); it is an extra field of its own only on Receipt, Payment, Petty Cash and Journal.
    /// </summary>
    public static bool Extra1IsDescription(VoucherDefinition type) =>
        type.Kind == VoucherKind.Inventory || (type.Kind == VoucherKind.Journal && type.Index != VoucherTypes.Journal.Index);

    public static GridRole RoleOf(VoucherDefinition type, VoucherColumn c)
    {
        var db = c.DbName;
        if (db.Equals("SNo", StringComparison.OrdinalIgnoreCase))
            return GridRole.Number;
        if (db.StartsWith("fextra", StringComparison.OrdinalIgnoreCase))
            return db.Equals("fextra1", StringComparison.OrdinalIgnoreCase) && Extra1IsDescription(type) ? GridRole.Other : GridRole.Extra;
        switch (type.Kind)
        {
            case VoucherKind.CashBank:
                return db == "fgross" ? GridRole.CashAmount : GridRole.Other;
            case VoucherKind.Journal:
                return db switch { "fdebitacc" => GridRole.Party, "fdebitamount" => GridRole.Debit, "fcreditamount" => GridRole.Credit, _ => GridRole.Other };
        }
        return db switch
        {
            "fdebitacc" => GridRole.Party,
            "fcreditacc" => GridRole.Account,
            "fcostcenter" => GridRole.CostCenter,
            "fwarehouse" => GridRole.Warehouse,
            "fprodid" => GridRole.Product,
            "fdesc" => GridRole.Description,
            "funit" => GridRole.Unit,
            "ftax" => GridRole.Tax,
            "fqty" => GridRole.Quantity,
            "frate" => GridRole.Rate,
            "flinkstatus0" => GridRole.LinkStatus,
            "fcgstper" or "fsgstper" or "figstper" or "fcessper" => GridRole.TaxRate,
            "fgross" or "ftaxableval" or "fnettotalval" => GridRole.Amount,
            _ when c.AmountColumn is not null && db != "ftaxableper" => GridRole.Entry,
            _ when VoucherCalculator.Pairs.Any(p => p.Amount.Equals(db, StringComparison.OrdinalIgnoreCase)) => GridRole.Amount,
            _ => GridRole.Other
        };
    }

    /// <summary>The shown columns in display order.</summary>
    public static IReadOnlyList<GridColumn> Layout(VoucherSettings settings, VoucherDefinition type)
    {
        // The grid's own order: columnindex (the Designer position), settings order for ties.
        var shown = settings.Columns.Where(Shown).OrderBy(c => c.ColumnIndex).ThenBy(c => c.Order).ToList();
        // Then each "index" column is moved to that position (DisplayIndex = index), lowest first; SNo keeps position 0.
        var ordered = shown.Where(c => c.DisplayIndex is null).ToList();
        foreach (var c in shown.Where(c => c.DisplayIndex is not null).OrderBy(c => c.DisplayIndex).ThenBy(c => c.Order))
            ordered.Insert(Math.Clamp(c.DisplayIndex!.Value, 0, ordered.Count), c);
        return ordered.Select(c => new GridColumn(c, RoleOf(type, c))).ToList();
    }
}
