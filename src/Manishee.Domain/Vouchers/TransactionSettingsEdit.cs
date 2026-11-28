using System.Text;

namespace Manishee.Domain.Vouchers;

/// <summary>
/// Admin › Transaction Settings (frm_salesinvoice_transactionsettings): per voucher type, the header custom fields
/// (fl_salesinvoicetransactionsettings fcustomN / fimageN / fTitle, the declaration), the header fields' defaults and
/// views, the body columns (fdgvsettings) and the footer inputs (fl_salesinvoicefootersettings).
/// </summary>
public static class TransactionSettingsOptions
{
    public const int HeaderCustomFields = 30, Attachments = 5, FooterInputs = 15;

    /// <summary>Field types a custom column can take (SetCustomTableDtype handles these; the other desktop entries fail).</summary>
    public static readonly IReadOnlyList<string> FieldTypes = ["Text", "Multiline Text", "Number", "Decimal", "Combobox", "Date", "Masked Date"];

    /// <summary>Header custom field / attachment / footer views.</summary>
    public static readonly IReadOnlyList<string> FieldViews = ["Normal", "Mandatory", "ReadOnly and Mandatory", "ReadOnly", "Hidden"];

    /// <summary>Body column views (fview).</summary>
    public static readonly IReadOnlyList<string> BodyViews = ["Normal", "Readonly", "Mandatory", "Hidden"];
    public static readonly IReadOnlyList<string> FormulaTypes = ["Percentage", "Value"];
    public static readonly IReadOnlyList<string> YesNo = ["Yes", "No"];
    public static readonly IReadOnlyList<string> Widths = ["1", "2", "3", "4"];

    /// <summary>The header fields' View lists; the stored value is the index in the list.</summary>
    public static readonly IReadOnlyList<string> AccountViews = ["Normal", "Readonly", "Body"];
    public static readonly IReadOnlyList<string> PlaceViews = ["Normal", "Readonly", "Hidden", "Body"];
    public static readonly IReadOnlyList<string> NormalReadonly = ["Normal", "Readonly"];
    public static readonly IReadOnlyList<string> NormalHidden = ["Normal", "Hidden"];
    public static readonly IReadOnlyList<string> OrderNoViews = ["Normal", "Readonly", "Unique"];

    /// <summary>Product box (fcustom1DBname): the item is picked by name, Barcode or Barcode1.</summary>
    public static readonly IReadOnlyList<string> ProductPick = ["Item", "Barcode", "Barcode1"];

    /// <summary>
    /// The formula panel's choices in its order (pnl_formula): each adds its column to the "+"-joined formula; Minus puts a
    /// "-" in front of the whole.
    /// </summary>
    public static readonly IReadOnlyList<(string Column, string Label)> FormulaTerms =
    [
        ("fgross", "Gross"), ("fdisval", "Discount Val"), ("fdisvalueval", "DisValueVal"), ("fpackingval", "Packing Val"), ("ffrieightval", "Frieight Val"),
        .. Enumerable.Range(0, 21).Select(i => ($"fbeforetaxval{i}", $"BefTaxVal{i}")),
        ("ftaxableval", "TaxableVal"), ("fcgstval", "CGSTVal"), ("fsgstval", "SGSTVal"), ("figstval", "IGSTVal"), ("fcessval", "CESSVal"),
        .. Enumerable.Range(1, 10).Select(i => ($"ftaxval{i}", $"TaxVal{i}")),
        .. Enumerable.Range(1, 15).Select(i => ($"faftertaxval{i}", $"AfterTaxVal{i}"))
    ];

    /// <summary>
    /// btn_pnl_close_Click: the chosen terms joined with "+" in the panel's order, "-" in front when Minus is ticked;
    /// anything not offered is dropped.
    /// </summary>
    public static string ComposeFormula(IEnumerable<string> terms, bool minus)
    {
        var chosen = terms.ToHashSet(StringComparer.Ordinal);
        var joined = string.Join("+", FormulaTerms.Where(t => chosen.Contains(t.Column)).Select(t => t.Column));
        return (minus ? "-" : "") + joined;
    }

    /// <summary>LoadFormulaPanel: a formula's terms (SettingValueForChkbox, each term followed by "+") and its minus.</summary>
    public static (IReadOnlyList<string> Terms, bool Minus) ParseFormula(string? formula)
    {
        var f = formula ?? "";
        var minus = f.StartsWith('-');
        if (minus) f = f[1..];
        var withPlus = f + "+";
        return (FormulaTerms.Where(t => withPlus.Contains(t.Column + "+", StringComparison.Ordinal)).Select(t => t.Column).ToList(), minus);
    }
}

/// <summary>
/// The voucher kinds Transaction Settings distinguishes (cmb_vouchertype_SelectedIndexChanged's voucherfdflg) and the captions
/// of the header fields for each.
/// </summary>
public sealed record TransactionVoucherKind(int Flag, string DebitLabel, string CreditLabel, string DateLabel, string NumberLabel, string OrderNoLabel,
    string OrderDateLabel, bool ShowsProductPick)
{
    public static TransactionVoucherKind? For(int v) => v switch
    {
        >= 3000 and < 3101 => new(1, "DebitAcc", "CreditAcc", "Invoice Date", "Invoice No", "Customer Order No", "Order Date", true),
        >= 1 and < 101 => new(2, "CreditAcc", "DebitAcc", "Date", "Document No", "Bill No", "Bill Date", true),
        >= 101 and < 201 => new(3, "CreditAcc", "DebitAcc", "Return Date", "Return No", "Invoice No", "Invoice Date", true),
        >= 201 and < 301 => new(4, "CreditAcc", "DebitAcc", "Date", "Document No", "Invoice No", "Invoice Date", true),
        >= 301 and < 401 => new(5, "CreditAcc", "DebitAcc", "Date", "Document No", "Invoice No", "Invoice Date", true),
        >= 1001 and < 1101 => new(6, "DebitAcc", "CreditAcc", "Date", "Document No", "Invoice No", "Invoice Date", true),
        >= 3101 and < 3201 => new(7, "DebitAcc", "CreditAcc", "Return Date", "Return No", "Invoice No", "Invoice Date", true),
        >= 3201 and < 3301 => new(8, "DebitAcc", "CreditAcc", "Invoice Date", "Invoice No", "Customer Order No", "Order Date", true),
        >= 401 and < 501 => new(9, "DebitAcc", "CreditAcc", "Date", "Document No", "Invoice No", "Invoice Date", true),
        >= 501 and < 601 => new(10, "CreditAcc", "DebitAcc", "Date", "Document No", "Bill No", "Bill Date", true),
        >= 601 and < 701 => new(11, "CreditAcc", "DebitAcc", "Date", "Document No", "Bill No", "Bill Date", true),
        >= 3301 and < 3401 => new(12, "DebitAcc", "CreditAcc", "Invoice Date", "Invoice No", "Customer Order No", "Order Date", true),
        >= 3401 and < 3501 => new(13, "DebitAcc", "CreditAcc", "Invoice Date", "Invoice No", "Customer Order No", "Order Date", true),
        >= 3501 and < 3601 => new(14, "DebitAcc", "CreditAcc", "Invoice Date", "Invoice No", "Customer Order No", "Order Date", true),
        >= 3601 and < 3701 => new(15, "DebitAcc", "CreditAcc", "Invoice Date", "Invoice No", "Customer Order No", "Order Date", true),
        >= 701 and < 801 => new(16, "CreditAcc", "DebitAcc", "Receipt Date", "Receipt No", "Customer Bank", "Date", false),
        >= 3701 and < 3801 => new(17, "DebitAcc", "CreditAcc", "Payment Date", "Payment No", "Customer Bank", "Date", false),
        >= 3801 and < 3901 => new(18, "DebitAcc", "CreditAcc", "Petty Cash Date", "Petty Cash No", "Customer Bank", "Date", false),
        >= 3901 and < 4001 => new(19, "DebitAcc", "CreditAcc", "Journal Date", "Journal No", "Narration", "Date", false),
        >= 801 and < 901 => new(20, "DebitAcc", "CreditAcc", "Contra Date", "Contra No", "Narration", "Date", false),
        >= 901 and < 1001 => new(3, "CreditAcc", "DebitAcc", "Credit Date", "Credit No", "Invoice No", "Invoice Date", true),
        >= 4001 and < 4101 => new(7, "DebitAcc", "CreditAcc", "Debit Date", "Debit No", "Invoice No", "Invoice Date", true),
        >= 4101 and < 4201 => new(1, "DebitAcc", "CreditAcc", "Pos Date", "Pos No", "Customer Order No", "Order Date", true),
        >= 4201 and < 4301 => new(19, "DebitAcc", "CreditAcc", "Opening Balance Date", "Opening Balance No", "Narration", "Date", false),
        _ => null
    };
}

/// <summary>One row of the body columns grid (dgv_sinvoicename).</summary>
public sealed class BodyColumnSetting
{
    public string DbName { get; set; } = "";
    public string? FieldName { get; set; }
    public string? Preload { get; set; }
    public string View { get; set; } = "Hidden";
    public string? Index { get; set; }
    public string? Formula { get; set; }
    public string FormulaType { get; set; } = "Percentage";
    public string AddToNet { get; set; } = "No";
    public string? Roff { get; set; }
    public int PostAccount { get; set; }
    public int ColumnIndex { get; set; }
    public string? FieldType { get; set; }
    public string Width { get; set; } = "1";
}

/// <summary>What a body row lets the user change (Readonlydgvcolumn); Field Name, View, Index, Roff and Width always.</summary>
public sealed record BodyColumnEditable(bool Preload, bool Formula, bool AddToNet, bool PostAccount, bool FieldType);

/// <summary>Reads, writes and builds the body column list (fdgvsettings / fdgvcount).</summary>
public static class BodyColumnSettings
{
    private static readonly HashSet<string> PercentColumns =
        ["fdisper", "fpackingper", "ffreightper", "fdisvalueper", "fcgstper", "fsgstper", "figstper", "fcessper", "fnettotalper"];
    private static readonly HashSet<string> ValueColumns =
        ["fdisval", "fpackingval", "ffrieightval", "fdisvalueval", "fcgstval", "fsgstval", "figstval", "fcessval"];

    /// <summary>A column of the extra body table (fextra1..), whose type the settings choose.</summary>
    public static bool IsExtra(string dbName) => dbName.StartsWith("fextra", StringComparison.Ordinal) && dbName.Length > "fextra".Length;

    public static BodyColumnEditable Editable(string name)
    {
        if (name is "fqty" or "frate" or "fmrp") return new(true, false, false, false, false);
        if (name == "fgross") return new(true, false, true, false, false);
        if (name == "ftaxableval") return new(false, true, true, true, false);
        if (PercentColumns.Contains(name)) return new(true, true, false, false, false);
        if (ValueColumns.Contains(name)) return new(false, false, true, true, false);
        // SettingValueForFieldType: anything after the prefix counts.
        bool After(string prefix) => name.IndexOf(prefix, StringComparison.Ordinal) is var i and >= 0 && i + prefix.Length < name.Length;
        var percent = After("fbeforetaxper") || After("ftaxper") || After("faftertaxper");
        var value = After("fbeforetaxval") || After("ftaxval") || After("faftertaxval");
        var extra = After("fextra");
        return new(percent || extra, percent, value, value, extra);
    }

    /// <summary>Updatedgv's text: every row's 13 settings "keyN=value," (commas and apostrophes removed from the free text).</summary>
    public static string Serialize(IReadOnlyList<BodyColumnSetting> rows)
    {
        static string Clean(string? s) => (s ?? "").Replace(",", "").Replace("'", "");
        var sb = new StringBuilder();
        for (var i = 0; i < rows.Count; i++)
        {
            var r = rows[i];
            var n = i + 1;
            sb.Append($"DBname{n}={Clean(r.DbName)},Fieldname{n}={Clean(r.FieldName)},preload{n}={Clean(r.Preload)},view{n}={Clean(r.View)},")
              .Append($"index{n}={Clean(r.Index)},formula{n}={Clean(r.Formula)},formulatype{n}={Clean(r.FormulaType)},addtonet{n}={Clean(r.AddToNet)},")
              .Append($"Roff{n}={Clean(r.Roff)},postaccount{n}={r.PostAccount},columnindex{n}={r.ColumnIndex},fieldtypes{n}={Clean(r.FieldType)},width{n}={Clean(r.Width)},");
        }
        return sb.ToString();
    }

    /// <summary>GetsalesInvoice with settings: rows 1..count+1 of the stored text; null when the voucher has none yet.</summary>
    public static List<BodyColumnSetting>? Parse(string? settings, string? count)
    {
        if (string.IsNullOrWhiteSpace(count) || !int.TryParse(count.Trim(), out var last) || last < 0)
            return null;
        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var part in (settings ?? "").Split(','))
        {
            var eq = part.IndexOf('=');
            if (eq > 0) values.TryAdd(part[..eq], part[(eq + 1)..]);
        }
        string Get(string key) => values.TryGetValue(key, out var v) ? v : "";
        var rows = new List<BodyColumnSetting>();
        for (var n = 1; n <= last + 1; n++)
        {
            if (Get($"DBname{n}") is not { Length: > 0 } db) continue;
            rows.Add(new BodyColumnSetting
            {
                DbName = db, FieldName = Get($"Fieldname{n}"), Preload = Get($"preload{n}"), View = Get($"view{n}"), Index = Get($"index{n}"),
                Formula = Get($"formula{n}"), FormulaType = Get($"formulatype{n}"), AddToNet = Get($"addtonet{n}"), Roff = Get($"Roff{n}"),
                PostAccount = int.TryParse(Get($"postaccount{n}"), out var pa) ? pa : 0,
                ColumnIndex = int.TryParse(Get($"columnindex{n}"), out var ci) ? ci : 0,
                FieldType = Get($"fieldtypes{n}"), Width = Get($"width{n}") is { Length: > 0 } w ? w : "1"
            });
        }
        return rows;
    }

    /// <summary>
    /// The rows shown: the stored ones and, after them, every grid column they lack as Hidden (GetsalesInvoice); a voucher
    /// with no stored list gets the desktop's defaults for its kind.
    /// </summary>
    public static List<BodyColumnSetting> Load(string? settings, string? count, int kindFlag)
    {
        var rows = Parse(settings, count);
        if (rows is null)
            return Defaults(kindFlag);
        var have = rows.Select(r => r.DbName).ToHashSet(StringComparer.Ordinal);
        foreach (var c in BodyColumnCatalog.Columns.Where(c => !have.Contains(c.Name)))
            rows.Add(new BodyColumnSetting { DbName = c.Name, FieldName = c.Header, ColumnIndex = c.Position, FieldType = IsExtra(c.Name) ? "Text" : "" });
        return rows;
    }

    /// <summary>GetsalesInvoice without settings: every grid column with the captions, views, formulas and indexes for the kind.</summary>
    public static List<BodyColumnSetting> Defaults(int f)
    {
        bool Cash = f is 16 or 17 or 18, JournalContra = f is 19 or 20;
        var rows = new List<BodyColumnSetting>();
        foreach (var c in BodyColumnCatalog.Columns)
        {
            var name = c.Name;
            string header = c.Header, view = "Hidden", formulaType = "Percentage", addToNet = "No", fieldType = "Text", width = "1";
            string? formula = null, index = null;
            if (f is 2 or 10 or 11 or 19 or 20)
            {
                if (name == "fdebitacc")
                {
                    header = "Account";
                    if (JournalContra) { view = "Normal"; width = "4"; }
                }
                else if (name == "fcreditacc")
                    header = "Account1";
            }
            if (name is "SNo" or "fprodid" or "fdesc" or "ftax" or "funit" or "fqty" or "fgross" or "frate")
            {
                if (!Cash && !JournalContra) view = "Normal";
                if (name == "SNo") view = "Readonly";
                if (!JournalContra)
                {
                    switch (name)
                    {
                        case "fprodid": header = "Product"; width = "4"; break;
                        case "fdesc": header = "Description"; width = "3"; break;
                        case "ftax":
                            header = "Tax";
                            if (f is 4 or 5 or 6 or 8 or 13) view = "Hidden";
                            break;
                        case "funit": header = "Unit"; break;
                        case "fqty": header = "Quantity"; break;
                        case "fgross":
                            header = "Gross";
                            if (Cash) { view = "Normal"; header = "Amount"; index = "5"; }
                            break;
                        case "frate": header = "Rate"; break;
                    }
                }
            }
            if (name == "fdisper")
            {
                if (Cash) { formula = ""; header = "Tds"; view = "Hidden"; formulaType = "Value"; index = "3"; }
                else if (!JournalContra)
                {
                    formula = "-fgross";
                    if (f is not (4 or 5 or 6 or 13)) view = "Normal";
                    header = "Discount";
                }
            }
            if (name == "fdisvalueper" && Cash) { formula = ""; header = "DebitAmt"; view = "Hidden"; formulaType = "Value"; index = "4"; }
            if (name == "fpackingper")
            {
                if (Cash) { formula = ""; header = "Packing"; }
                else if (!JournalContra)
                {
                    formula = "fgross+fdisval";
                    if (f is not (4 or 5 or 6 or 8 or 13)) view = "Normal";
                    header = "Packing";
                }
            }
            if (name == "ffreightper")
            {
                if (Cash) header = "Freight";
                else if (!JournalContra)
                {
                    formulaType = "Value";
                    if (f is not (1 or 4 or 5 or 6 or 8 or 13)) view = "Normal";
                    header = "Freight";
                }
            }
            if (name == "ftaxableval")
            {
                if (Cash) { formula = ""; formulaType = "Value"; header = "Taxable Value"; }
                else if (!JournalContra)
                {
                    formula = "fgross+fdisval+fpackingval+ffrieightval";
                    formulaType = "Value";
                    if (f is not (4 or 5 or 6 or 8 or 13)) view = "Normal";
                    header = "Taxable Value";
                }
            }
            if (name is "fcgstper" or "fsgstper" or "figstper")
            {
                var tax = name switch { "fcgstper" => "CGST", "fsgstper" => "SGST", _ => "IGST" };
                if (Cash) { formula = ""; header = tax; }
                else if (!JournalContra)
                {
                    formula = "ftaxableval";
                    if (f is not (4 or 5 or 6 or 8 or 13)) view = "Normal";
                    header = tax;
                }
            }
            if (name is "fgross" or "fdisval" or "fpackingval" or "ffrieightval" or "fcgstval" or "fsgstval" or "figstval" && !JournalContra)
            {
                if (f is 4 or 5 or 6 or 13) { if (name == "fgross") addToNet = "Yes"; }
                else if (f == 8 || Cash) { if (name is "fgross" or "fdisval") addToNet = "Yes"; }
                else if (f == 1) addToNet = name == "ffrieightval" ? "No" : "Yes";
                else addToNet = "Yes";
                header = name switch
                {
                    "fdisval" => Cash ? "Tds" : "Discount",
                    "fpackingval" => "Packing",
                    "ffrieightval" => "Freight",
                    "fcgstval" => "CGST",
                    "fsgstval" => "SGST",
                    "figstval" => "IGST",
                    _ => header
                };
            }
            if (Cash)
            {
                if (name == "fdisvalueval") { addToNet = "Yes"; header = "DebitAmt"; }
                else if (name == "fextra1") { view = "Normal"; header = "Cheque No"; index = "1"; }
                else if (name == "fextra2") { view = "Normal"; header = "Cheque Date"; index = "2"; }
                if (name == "flinkstatus0") { view = "Normal"; header = "Bill Adjustment"; index = "6"; }
                if (name == "fextra3") { view = "Normal"; header = "Narration"; index = "7"; width = "3"; }
            }
            if (JournalContra)
            {
                if (name == "fextra1") { view = "Normal"; header = "Remarks"; width = "4"; fieldType = "Multiline Text"; }
                else if (name == "fdebitamount") { view = "Normal"; header = "Debit Amount"; }
                else if (name == "fcreditamount") { view = "Normal"; header = "Credit Amount"; }
            }
            if (Cash && name == "fextra2") fieldType = "Masked Date";
            if (Cash && name == "fextra3") fieldType = "Multiline Text";
            rows.Add(new BodyColumnSetting
            {
                DbName = name, FieldName = header, View = view, Index = index, Formula = formula, FormulaType = formulaType, AddToNet = addToNet,
                ColumnIndex = c.Position, FieldType = IsExtra(name) ? fieldType : "", Width = width
            });
        }
        return rows;
    }
}
