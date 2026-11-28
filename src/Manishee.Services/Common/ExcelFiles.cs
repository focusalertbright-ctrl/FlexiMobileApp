using System.Globalization;
using System.IO.Compression;
using System.Security;
using System.Text;
using ExcelDataReader;

namespace Manishee.Services.Common;

/// <summary>
/// The desktop imports' Excel side (Excel interop's UsedRange of the first sheet; the "Sample Excel File Download" files):
/// reading .xls / .xlsx and writing a one-sheet .xlsx.
/// </summary>
public static class ExcelFiles
{
    static ExcelFiles() => Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);  // .xls code pages

    public static bool IsExcelName(string fileName) => Path.GetExtension(fileName) is ".xls" or ".xlsx";

    /// <summary>
    /// The first sheet's rows, each cell as the reader returns it (string, double, bool, DateTime or null). Throws when the
    /// file is not a workbook.
    /// </summary>
    public static List<object?[]> ReadRows(Stream file)
    {
        using var reader = ExcelReaderFactory.CreateReader(file);
        var rows = new List<object?[]>();
        while (reader.Read())
        {
            var row = new object?[reader.FieldCount];
            for (var c = 0; c < row.Length; c++)
                row[c] = reader.GetValue(c);
            rows.Add(row);
        }
        return rows;
    }

    /// <summary>A cell as text the way Excel's Value2.ToString() gives it: numbers invariant, dates dd-MM-yyyy, trimmed.</summary>
    public static string Text(object? value) => value switch
    {
        null => "",
        DateTime d => d.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture),
        double n => n.ToString(CultureInfo.InvariantCulture),
        _ => Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim() ?? ""
    };

    private static readonly string[] DateFormats =
        ["dd-MM-yyyy", "d-M-yyyy", "dd/MM/yyyy", "d/M/yyyy", "dd.MM.yyyy", "yyyy-MM-dd", "dd-MMM-yyyy", "d-MMM-yyyy", "dd MMM yyyy", "d MMM yyyy"];

    /// <summary>Convert.ToDateTime on the desktop's (Indian, day first) settings; null when not a date.</summary>
    public static DateTime? ParseDate(string text)
    {
        var time = text.IndexOf(' ') is var space and > 7 && char.IsDigit(text[space - 1]) ? text[..space] : text;
        if (DateTime.TryParseExact(time, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
            return d;
        return DateTime.TryParse(text, CultureInfo.GetCultureInfo("en-IN"), DateTimeStyles.None, out d) ? d : null;
    }

    /// <summary>
    /// A date cell as the desktop imports read it: an Excel serial number (Value2 of a date cell, DateTime.FromOADate) or a
    /// typed date; null when empty or not a date.
    /// </summary>
    public static DateTime? CellDate(string text) =>
        text.Length == 0 ? null
        : double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var n) && n is > 0 and < 2958466 ? DateTime.FromOADate(n)
        : ParseDate(text);

    /// <summary>A one-sheet workbook: a header row, then the rows (strings as text, numbers as numbers).</summary>
    public static byte[] Xlsx(IReadOnlyList<string> headers, IEnumerable<IReadOnlyList<object?>>? rows = null)
    {
        using var ms = new MemoryStream();
        using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
        {
            void Entry(string path, string xml)
            {
                using var w = new StreamWriter(zip.CreateEntry(path, CompressionLevel.Optimal).Open(), new UTF8Encoding(false));
                w.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
                w.Write(xml);
            }
            Entry("[Content_Types].xml", """<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types"><Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/><Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/><Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/></Types>""");
            Entry("_rels/.rels", """<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/></Relationships>""");
            Entry("xl/workbook.xml", """<workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"><sheets><sheet name="Sheet1" sheetId="1" r:id="rId1"/></sheets></workbook>""");
            Entry("xl/_rels/workbook.xml.rels", """<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/></Relationships>""");

            var sheet = new StringBuilder();
            void Row(int r, IReadOnlyList<object?> cells)
            {
                sheet.Append($"<row r=\"{r}\">");
                for (var i = 0; i < cells.Count; i++)
                    sheet.Append(cells[i] switch
                    {
                        null or "" => "",
                        double or int or long or decimal => $"<c r=\"{ColumnLetters(i)}{r}\"><v>{Convert.ToString(cells[i], CultureInfo.InvariantCulture)}</v></c>",
                        var v => $"<c r=\"{ColumnLetters(i)}{r}\" t=\"inlineStr\"><is><t>{SecurityElement.Escape(Convert.ToString(v, CultureInfo.InvariantCulture))}</t></is></c>"
                    });
                sheet.Append("</row>");
            }
            Row(1, headers.Cast<object?>().ToList());
            var n = 2;
            foreach (var row in rows ?? [])
                Row(n++, row);
            Entry("xl/worksheets/sheet1.xml", $"""<worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"><sheetData>{sheet}</sheetData></worksheet>""");
        }
        return ms.ToArray();
    }

    private static string ColumnLetters(int index)
    {
        var s = "";
        for (index++; index > 0; index = (index - 1) / 26)
            s = (char)('A' + (index - 1) % 26) + s;
        return s;
    }
}
