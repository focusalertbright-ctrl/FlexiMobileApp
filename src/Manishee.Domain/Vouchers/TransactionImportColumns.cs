namespace Manishee.Domain.Vouchers;

/// <summary>A column of frm_transaction_import's grid (dgv_import): its name, header text and whether it shows.</summary>
public sealed record TransactionImportColumn(string Name, string Header, bool Visible);

/// <summary>
/// frm_transaction_import's grid (dgv_import) and how LoadData maps the Excel sheet onto it: the first row holds the column
/// names ("voucher type", "Product", ... or a grid column's own name such as "fcustom1"), every later row one voucher line.
/// </summary>
public static class TransactionImportColumns
{
    /// <summary>The grid's columns in the Designer's order.</summary>
    public static readonly IReadOnlyList<TransactionImportColumn> All = Build();

    private static readonly Dictionary<string, TransactionImportColumn> ByName =
        All.ToDictionary(c => c.Name, StringComparer.OrdinalIgnoreCase);

    /// <summary>LoadData: the Excel header texts the desktop renames to a grid column (matched exactly, as the desktop does).</summary>
    public static readonly IReadOnlyDictionary<string, string> HeaderNames = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["voucher type"] = "fvouchertype", ["voucher no"] = "fvoucherno", ["financial year"] = "ffinid", ["Product"] = "fproduct",
        ["Date"] = "fdate", ["Due Date"] = "fduedate", ["Narration"] = "fcustomerorderno", ["Costcenter"] = "fcostcenter",
        ["Warehouse"] = "fwarehouse", ["DebitAcc"] = "fdebitacc", ["CreditAcc"] = "fcreditacc", ["Tax"] = "ftax", ["Currency"] = "fcurrency",
        ["Update Stock"] = "finvupdate", ["customer order date"] = "fcustomerorderdate", ["Unit"] = "funit", ["Qty"] = "fqty",
        ["Rate"] = "frate", ["Gross"] = "fgross", ["Discount"] = "fdisper", ["Packing"] = "fpackingper", ["Frieight"] = "ffreightper",
        ["cgst"] = "fcgstper", ["sgst"] = "fsgstper", ["igst"] = "figstper", ["Roff"] = "fscreenvalue15"
    };

    /// <summary>The columns LoadData turns into dd-MM-yyyy dates.</summary>
    public static readonly IReadOnlySet<string> DateColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "fdate", "fduedate", "fcustomerorderdate" };

    /// <summary>
    /// btn_save_Click_1's fl_screendata columns: the discount, packing, freight, taxable, GST, cess and net total pairs, and every
    /// fbeforetax / ftax / faftertax column of the grid; each line stores the cell as a number (0 when empty or not a number).
    /// </summary>
    public static readonly IReadOnlyList<string> ScreenDataColumns = All.Select(c => c.Name).Where(IsScreenData).ToList();

    /// <summary>
    /// The grid's columns as frm_masterimp_Shown shows them (Debitacc 4th, CreditAcc 5th, Tax 6th, Currency 7th, Due Date 10th,
    /// Update Stock 13th); hidden columns left out.
    /// </summary>
    public static readonly IReadOnlyList<TransactionImportColumn> Shown = BuildShown();

    /// <summary>The grid column an Excel header fills: a renamed header, or a grid column's own name; null when none.</summary>
    public static string? ColumnFor(string header)
    {
        if (HeaderNames.TryGetValue(header, out var name))
            return name;
        return ByName.TryGetValue(header, out var column) ? column.Name : null;
    }

    /// <summary>The sample Excel file's header row for a voucher type ("Sample Excel File Download").</summary>
    public static IReadOnlyList<string> TemplateHeaders(int voucherType)
    {
        var stock = IsStockVoucher(voucherType);
        var headers = new List<string> { "voucher type", "voucher no", "financial year", "Date" };
        if (!stock)
            headers.AddRange(["Due Date", "DebitAcc", "CreditAcc", "Currency", "Narration", "customer order date"]);
        headers.AddRange(["Product", "Unit", "Qty", "Rate", "Gross", "Tax", "Costcenter", "Warehouse", "Update Stock"]);
        if (!stock)
            headers.AddRange(["Discount", "Packing", "Frieight", "cgst", "sgst", "igst", "Roff"]);
        return headers;
    }

    /// <summary>The sample file's name (button1_Click), null for a voucher type without one.</summary>
    public static string? TemplateName(int voucherType) => voucherType switch
    {
        > 2999 and < 3101 => "sales invoice",
        >= 1 and < 101 => "purchase bill",
        >= 101 and < 201 => "sales return",
        >= 201 and < 301 => "opening stock",
        >= 301 and < 401 => "stock excess",
        >= 1001 and < 1101 => "stock shortage",
        >= 3101 and < 3201 => "purchase return",
        _ => null
    };

    /// <summary>Opening stock, stock excess and stock shortage (voucherindexflg): no due date, accounts or currency.</summary>
    public static bool IsStockVoucher(int voucherType) => voucherType is >= 201 and < 401 or >= 1001 and < 1101;

    public static bool IsOpeningStock(int voucherType) => voucherType is >= 201 and < 301;

    /// <summary>Purchase bill (billnoflg): the Narration (bill no) and customer order date (bill date) are required.</summary>
    public static bool NeedsBillNo(int voucherType) => voucherType is >= 1 and < 101;

    private static bool IsScreenData(string name) =>
        name is "fdisper" or "fdisval" or "fdisvalueper" or "fdisvalueval" or "fpackingper" or "fpackingval" or "ffreightper" or "ffrieightval"
            or "ftaxableper" or "ftaxableval" or "fcgstper" or "fcgstval" or "fsgstper" or "fsgstval" or "figstper" or "figstval"
            or "fcessper" or "fcessval" or "fnettotalper" or "fnettotalval"
        || Suffixed(name, "fbeforetaxper") || Suffixed(name, "fbeforetaxval") || Suffixed(name, "ftaxper") || Suffixed(name, "ftaxval")
        || Suffixed(name, "faftertaxper") || Suffixed(name, "faftertaxval");

    // SettingValueForFieldType: the name holds the prefix with something after it.
    private static bool Suffixed(string name, string prefix) => name.Length > prefix.Length && name.StartsWith(prefix, StringComparison.Ordinal);

    private static List<TransactionImportColumn> Build()
    {
        var c = new List<TransactionImportColumn>();
        void Show(string name, string header) => c.Add(new(name, header, true));
        void Hide(string name) => c.Add(new(name, name, false));

        Show("fvouchertype", "VoucherType"); Show("fvoucherno", "VoucherNo"); Show("ffinid", "FinancialYear"); Show("fproduct", "Product");
        Show("fdate", "Date"); Show("fcustomerorderno", "Narration"); Show("fcustomerorderdate", "Customer Order Date");
        Show("fcostcenter", "Costcenter"); Show("fwarehouse", "Warehouse"); Show("funit", "Unit"); Show("ftax", "Tax");
        Show("fqty", "Qty"); Show("frate", "Rate"); Show("fgross", "Gross");
        Show("fdisper", "Discount"); Hide("fdisval"); c.Add(new("fdisvalueper", "Discount1", false)); Hide("fdisvalueval");
        Show("fpackingper", "Packing"); Hide("fpackingval"); Show("ffreightper", "Frieight"); Hide("ffrieightval");
        for (var i = 0; i <= 20; i++) { Hide($"fbeforetaxper{i}"); Hide($"fbeforetaxval{i}"); }
        Hide("ftaxableper"); Hide("ftaxableval");
        Show("fcgstper", "cgst"); Hide("fcgstval"); Show("fsgstper", "sgst"); Hide("fsgstval"); Show("figstper", "igst"); Hide("figstval");
        Hide("fcessper"); Hide("fcessval");
        for (var i = 1; i <= 10; i++) { Hide($"ftaxper{i}"); Hide($"ftaxval{i}"); }
        for (var i = 1; i <= 15; i++) { Hide($"faftertaxper{i}"); Hide($"faftertaxval{i}"); }
        Hide("fnettotalper"); Hide("fnettotalval");
        for (var i = 1; i <= 30; i++) Show($"fcustom{i}", $"fcustom{i}");
        for (var i = 1; i <= 15; i++) Show($"fextra{i}", $"fextra{i}");
        Show("fduedate", "Due Date"); Show("fdebitacc", "Debitacc"); Show("fcreditacc", "CreditAcc");
        for (var i = 0; i <= 16; i++) c.Add(new($"fscreenper{i}", $"fscreenper{i}", i <= 3));
        Show("fcurrency", "Currency");
        for (var i = 0; i <= 16; i++) c.Add(i == 15 ? new("fscreenvalue15", "Roff", true) : new($"fscreenvalue{i}", $"fscreenvalue{i}", false));
        Show("finvupdate", "Update Stock");
        return c;
    }

    private static List<TransactionImportColumn> BuildShown()
    {
        // DataGridView display indexes count hidden columns too: move each in turn, then leave the hidden ones out.
        var order = All.ToList();
        foreach (var (name, index) in new[] { ("fdebitacc", 3), ("fcreditacc", 4), ("ftax", 5), ("fcurrency", 6), ("fduedate", 9), ("finvupdate", 12) })
        {
            var column = order.First(c => c.Name == name);
            order.Remove(column);
            order.Insert(index, column);
        }
        return order.Where(c => c.Visible).ToList();
    }
}
