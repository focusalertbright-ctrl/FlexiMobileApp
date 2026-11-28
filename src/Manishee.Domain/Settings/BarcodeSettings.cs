using System.Globalization;
using System.Text.RegularExpressions;

namespace Manishee.Domain.Settings;

/// <summary>
/// A label layout of Master › Barcode Settings (frm_barcodesetting grid, fl_barcode): for a voucher type, the label size
/// (cm), left margin, gap between labels and labels per row, and what a label shows - its barcode (MainColumn, also printed
/// under it) and two lines (Customize1 / Customize2). The sizes are stored as text, as the desktop stores them.
/// </summary>
public sealed class BarcodeLayout
{
    public int Id { get; set; }
    public int VoucherType { get; set; }
    public string? Name { get; set; }
    public string? Width { get; set; }
    public string? Height { get; set; }
    public string? LeftMargin { get; set; }
    public string? Gap { get; set; }

    /// <summary>fhorizontal: labels per row ("Column").</summary>
    public string? Columns { get; set; }

    /// <summary>fvertical ("MainColumn"): the product field the barcode encodes.</summary>
    public string? MainColumn { get; set; }

    /// <summary>fcol1 / fcol2: a product field, or a rate (<see cref="BarcodeRate"/>).</summary>
    public string? Customize1 { get; set; }
    public string? Customize2 { get; set; }

    /// <summary>A row the user deleted (the desktop's right-click Delete): removed on Update.</summary>
    public bool Remove { get; set; }

    /// <summary>An empty row of the grid (not saved).</summary>
    public bool IsBlank => VoucherType == 0 && string.IsNullOrWhiteSpace(Name) && new[] { Width, Height, LeftMargin, Gap, Columns, MainColumn, Customize1, Customize2 }.All(string.IsNullOrWhiteSpace);

    public double WidthCm => Number(Width);
    public double HeightCm => Number(Height);
    public double LeftMarginCm => Number(LeftMargin);
    public double GapCm => Number(Gap);
    public int ColumnCount => Math.Max(1, (int)Math.Round(Number(Columns)));

    private static double Number(string? text) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) && double.IsFinite(v) ? v : 0;
}

/// <summary>
/// A file of Barcode Settings' second part (fl_barcodefile): an XML label file kept by name for a voucher type. The desktop
/// prints its labels from the one named "Rootfile" (an RDLC report); the web draws its own label sheet from the layout.
/// </summary>
public sealed class BarcodeFile
{
    public int Id { get; set; }
    public int VoucherType { get; set; }
    public string? Name { get; set; }

    /// <summary>fcol4: the name of the file that was chosen.</summary>
    public string? FileName { get; set; }

    /// <summary>foverall: the file's text.</summary>
    public string? Content { get; set; }
}

/// <summary>A row of the files list.</summary>
public sealed record BarcodeFileItem(int Id, int VoucherType, string Name, string FileName);

/// <summary>The fields a label can show (fl_barcode.getsetting's combo lists).</summary>
public static class BarcodeFields
{
    /// <summary>
    /// MainColumn: name, code, barcode, barcode1 (the desktop's list), and fbarcode2 - where the product form's "Bar Code1"
    /// box is stored.
    /// </summary>
    public static readonly IReadOnlyList<string> MainColumns = ["fname", "fcode", "fbarcode", "fbarcode1", "fbarcode2"];

    /// <summary>Product Master columns the Customize lists leave out (tax, cost center, warehouse, group flag, ...).</summary>
    public static readonly IReadOnlySet<string> ExcludedProductColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        { "ftax", "fcostcenter", "fwarehouse", "fIsGrp", "fValuationMethod", "fAccounType", "fproductcategory" };

    /// <summary>The rate entries after the product columns: bovrr0..8, sovrr0..8, baccr0..8, saccr0..8, bcosr0..8, scosr0..8.</summary>
    public static readonly IReadOnlyList<string> Rates =
        new[] { "bovr", "sovr", "bacc", "sacc", "bcos", "scos" }.SelectMany(p => Enumerable.Range(0, 9).Select(n => $"{p}r{n}")).ToList();
}

/// <summary>
/// A rate field of a label (IBrQr.printset): s (selling, Rate Master faccounttype 1) or b (buying, 2); ovr (the overall
/// rate: no account, no cost center), acc (the voucher line's party) or cos (its cost center); r0 = frate, r1..r8 = frate1..8.
/// </summary>
public sealed record BarcodeRate(int AccountType, string Scope, string Column)
{
    public static BarcodeRate? Parse(string? code)
    {
        var m = Pattern().Match(code ?? "");
        if (!m.Success)
            return null;
        var n = m.Groups[3].Value;
        return new BarcodeRate(m.Groups[1].Value == "s" ? 1 : 2, m.Groups[2].Value, n == "0" ? "frate" : $"frate{n}");
    }

    private static Regex Pattern() => new("^([sb])(ovr|acc|cos)r([0-8])$", RegexOptions.CultureInvariant);
}

/// <summary>One label to print: the barcode's text and the two lines; each line of the voucher gives one per unit.</summary>
public sealed record BarcodeLabel(string Code, string Line1, string Line2);
