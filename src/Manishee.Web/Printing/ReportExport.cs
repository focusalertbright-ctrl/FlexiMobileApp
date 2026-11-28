using System.Globalization;
using System.IO.Compression;
using System.Security;
using System.Text;
using Manishee.Domain.Reports;
using Manishee.Services.Reports;
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;

namespace Manishee.Web.Printing;

/// <summary>
/// A voucher report as a file: Excel (.xlsx), PDF or CSV. Every row of the report (not just the page on screen),
/// the column captions and the totals row. Numbers stay numbers in Excel and CSV.
/// </summary>
public static class ReportExport
{
    public static readonly IReadOnlyList<string> Formats = ["xlsx", "pdf", "csv"];

    static ReportExport()
    {
        // PDFsharp's core build has no fonts of its own; the server is Windows, as the desktop app is.
        if (OperatingSystem.IsWindows())
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
    }

    /// <summary>Sets up PDFsharp's fonts (the static constructor) for the other PDFs drawn here.</summary>
    internal static void EnsureFonts() { }

    /// <param name="title">The heading of the PDF and the sheet: company, report and period.</param>
    /// <param name="printed">Who exported it and when ("Printed by ... on ..."): the PDF's page footer, a line under the sheet's heading.
    /// The CSV stays the bare table, to be read back as data.</param>
    public static PrintResult Create(VoucherReport report, string format, string baseName, IReadOnlyList<string> title, string printed) =>
        Create(report.Result, format, baseName, title, printed);

    /// <summary>Any report laid out as rows and columns (the voucher reports, the receivables / payables ageing).</summary>
    public static PrintResult Create(VoucherReportResult result, string format, string baseName, IReadOnlyList<string> title, string printed) => format.ToLowerInvariant() switch
    {
        "xlsx" => new PrintResult(Xlsx(result, [.. title, printed]), baseName + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"),
        "pdf" => new PrintResult(Pdf(result, title, printed), baseName + ".pdf", "application/pdf"),
        _ => new PrintResult(Csv(result), baseName + ".csv", "text/csv")
    };

    /// <summary>The foot of an exported page: who printed it and when on the left, "Page n of m" on the right.</summary>
    internal static void Footer(XGraphics g, double margin, double width, double pageHeight, string printed, string? page)
    {
        var font = new XFont("Arial", 8.5, XFontStyleEx.Regular);
        var at = new XRect(margin, pageHeight - margin, width, 12);
        g.DrawString(printed, font, XBrushes.Gray, at, XStringFormats.CenterLeft);
        if (page is not null)
            g.DrawString(page, font, XBrushes.Gray, at, XStringFormats.CenterRight);
    }

    private static bool HasTotals(VoucherReportResult r) => r.Rows.Count > 0 && r.Totals.Any(t => t is not null);

    // ---- CSV ----

    private static byte[] Csv(VoucherReportResult r)
    {
        var csv = new StringBuilder();
        static string Field(string s) => s.IndexOfAny([',', '"', '\n', '\r']) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
        // Numbers without thousands separators so Excel reads them as numbers.
        string Value(VoucherReportCell? c) => c?.Number is { } n ? n.ToString("0.######", CultureInfo.InvariantCulture) : Field(c?.Text ?? "");
        csv.AppendLine(string.Join(",", r.Columns.Select(c => Field(c.Label))));
        foreach (var row in r.Rows)
            csv.AppendLine(string.Join(",", row.Cells.Select(Value)));
        if (HasTotals(r))
            csv.AppendLine(string.Join(",", r.Totals.Select((t, i) => i == 0 && t is null ? "Total" : Value(t))));
        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
    }

    // ---- Excel ----

    /// <summary>Decimal places a numeric column shows on screen (the most any of its values has), 0-6.</summary>
    private static int[] Decimals(VoucherReportResult r) => r.Columns.Select((_, i) => r.Rows.Select(row => row.Cells[i])
        .Concat(r.Totals[i] is { } t ? [t] : [])
        .Where(c => c.Number is not null)
        .Select(c => c.Text.LastIndexOf('.') is var dot and >= 0 ? Math.Min(c.Text.Length - dot - 1, 6) : 0)
        .DefaultIfEmpty(0).Max()).ToArray();

    /// <summary>
    /// A minimal Office Open XML workbook: one sheet, the heading lines (company bold) and a blank row, then the bold
    /// frozen header row, numbers formatted with the screen's decimals, a bold totals row, columns sized to their
    /// contents, and a filter on the header.
    /// Styles: 0 text, 1 bold, 2+d number with d decimals, 9+d bold number.
    /// </summary>
    private static byte[] Xlsx(VoucherReportResult r, IReadOnlyList<string> heading)
    {
        // Rows above the table's header row; the heading text runs over the empty cells to its right.
        var top = heading.Count + 1;
        var decimals = Decimals(r);
        static string Esc(string s) => SecurityElement.Escape(new string(s.Where(ch => ch is '\t' or '\n' or '\r' || ch >= ' ').ToArray())) ?? "";
        static string Col(int i) { var s = ""; for (i++; i > 0; i = (i - 1) / 26) s = (char)('A' + (i - 1) % 26) + s; return s; }

        var sheet = new StringBuilder();
        var widths = r.Columns.Select(c => (double)c.Label.Length).ToArray();
        void Row(int index, IEnumerable<(VoucherReportCell? Cell, int Column)> cells, bool bold)
        {
            sheet.Append($"<row r=\"{index}\">");
            foreach (var (cell, i) in cells)
            {
                if (cell is null) continue;
                var at = Col(i) + index;
                widths[i] = Math.Max(widths[i], cell.Text.Length);
                if (cell.Number is { } n)
                    sheet.Append($"<c r=\"{at}\" s=\"{(bold ? 9 : 2) + decimals[i]}\"><v>{n.ToString("R", CultureInfo.InvariantCulture)}</v></c>");
                else if (cell.Text.Length > 0)
                    sheet.Append($"<c r=\"{at}\" t=\"inlineStr\"{(bold ? " s=\"1\"" : "")}><is><t xml:space=\"preserve\">{Esc(cell.Text)}</t></is></c>");
            }
            sheet.Append("</row>");
        }
        for (var h = 0; h < heading.Count; h++)
            sheet.Append($"<row r=\"{h + 1}\"><c r=\"A{h + 1}\" t=\"inlineStr\"{(h == 0 ? " s=\"1\"" : "")}><is><t xml:space=\"preserve\">{Esc(heading[h])}</t></is></c></row>");
        var head = top + 1;
        Row(head, r.Columns.Select((c, i) => ((VoucherReportCell?)new VoucherReportCell(c.Label), i)), bold: true);
        for (var n = 0; n < r.Rows.Count; n++)
            Row(head + 1 + n, r.Rows[n].Cells.Select((c, i) => ((VoucherReportCell?)c, i)), bold: r.Rows[n].Emphasis);
        var last = head + r.Rows.Count;
        if (HasTotals(r))
            Row(++last, r.Totals.Select((t, i) => (t ?? (i == 0 ? new VoucherReportCell("Total") : null), i)), bold: true);

        var cols = string.Concat(widths.Select((w, i) => $"<col min=\"{i + 1}\" max=\"{i + 1}\" width=\"{Math.Clamp(w + 2, 6, 60).ToString(CultureInfo.InvariantCulture)}\" customWidth=\"1\"/>"));
        var lastCol = Col(Math.Max(r.Columns.Count - 1, 0));
        var filter = $"A{head}:{lastCol}{head + r.Rows.Count}";
        var worksheet = $"""
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">
            <sheetViews><sheetView workbookViewId="0"><pane ySplit="{head}" topLeftCell="A{head + 1}" activePane="bottomLeft" state="frozen"/></sheetView></sheetViews>
            <cols>{cols}</cols>
            <sheetData>{sheet}</sheetData>
            {(r.Rows.Count > 0 ? $"<autoFilter ref=\"{filter}\"/>" : "")}
            </worksheet>
            """;

        string Fmt(int d) => d == 0 ? "#,##0" : "#,##0." + new string('0', d);
        var numFmts = string.Concat(Enumerable.Range(0, 7).Select(d => $"<numFmt numFmtId=\"{164 + d}\" formatCode=\"{Fmt(d)}\"/>"));
        var xfs = "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>"
            + "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\"/>"
            + string.Concat(Enumerable.Range(0, 7).Select(d => $"<xf numFmtId=\"{164 + d}\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>"))
            + string.Concat(Enumerable.Range(0, 7).Select(d => $"<xf numFmtId=\"{164 + d}\" fontId=\"1\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\"/>"));
        var styles = $"""
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <styleSheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">
            <numFmts count="7">{numFmts}</numFmts>
            <fonts count="2"><font><sz val="11"/><name val="Calibri"/></font><font><b/><sz val="11"/><name val="Calibri"/></font></fonts>
            <fills count="2"><fill><patternFill patternType="none"/></fill><fill><patternFill patternType="gray125"/></fill></fills>
            <borders count="1"><border><left/><right/><top/><bottom/><diagonal/></border></borders>
            <cellStyleXfs count="1"><xf numFmtId="0" fontId="0" fillId="0" borderId="0"/></cellStyleXfs>
            <cellXfs count="16">{xfs}</cellXfs>
            </styleSheet>
            """;

        using var output = new MemoryStream();
        using (var zip = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true))
        {
            void Add(string path, string xml)
            {
                using var w = new StreamWriter(zip.CreateEntry(path, CompressionLevel.Optimal).Open(), new UTF8Encoding(false));
                w.Write(xml);
            }
            Add("[Content_Types].xml", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
                <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
                <Default Extension="xml" ContentType="application/xml"/>
                <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
                <Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>
                <Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/>
                </Types>
                """);
            Add("_rels/.rels", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
                </Relationships>
                """);
            Add("xl/workbook.xml", $"""
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">
                <sheets><sheet name="Report" sheetId="1" r:id="rId1"/></sheets>
                {(r.Rows.Count > 0 ? $"<definedNames><definedName name=\"_xlnm._FilterDatabase\" localSheetId=\"0\" hidden=\"1\">Report!$A${head}:${lastCol}${head + r.Rows.Count}</definedName></definedNames>" : "")}
                </workbook>
                """);
            Add("xl/_rels/workbook.xml.rels", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/>
                <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>
                </Relationships>
                """);
            Add("xl/styles.xml", styles);
            Add("xl/worksheets/sheet1.xml", worksheet);
        }
        return output.ToArray();
    }

    // ---- PDF ----

    /// <summary>
    /// A4 landscape table: the heading lines, the header row repeated on every page, the totals row at the end, and
    /// "Page n of m". Columns are sized to their contents; when they do not fit the font shrinks (down to 6pt) and
    /// then the widest columns are cut with "...".
    /// </summary>
    private static byte[] Pdf(VoucherReportResult r, IReadOnlyList<string> title, string printed)
    {
        const double margin = 28, padX = 3, minFont = 6;
        using var doc = new PdfDocument();
        doc.Info.Title = title.Count > 1 ? title[1] : "Report";
        var probe = doc.AddPage();
        probe.Size = PageSize.A4;
        probe.Orientation = PageOrientation.Landscape;
        var pageWidth = probe.Width.Point;
        var pageHeight = probe.Height.Point;
        var usable = pageWidth - 2 * margin;
        doc.Pages.Remove(probe);

        var totals = HasTotals(r) ? r.Totals.Select((t, i) => t ?? (i == 0 ? new VoucherReportCell("Total") : new VoucherReportCell(""))).ToList() : null;
        var numeric = Enumerable.Range(0, r.Columns.Count).Select(r.IsNumeric).ToArray();

        // Natural widths at a given size, then pick the size that fits (or the smallest).
        double size = 8;
        double[] widths;
        while (true)
        {
            widths = Measure(r, totals, size);
            if (widths.Sum() <= usable || size <= minFont) break;
            size -= 0.5;
        }
        // Still too wide: take width from the widest columns first.
        while (widths.Sum() > usable + 0.5)
        {
            var widest = Array.IndexOf(widths, widths.Max());
            var second = widths.Where((_, i) => i != widest).DefaultIfEmpty(0).Max();
            widths[widest] = Math.Max(Math.Max(second, 30), widths[widest] - (widths.Sum() - usable));
            if (widths.All(w => w <= 30)) break;
        }

        var font = new XFont("Arial", size, XFontStyleEx.Regular);
        var bold = new XFont("Arial", size, XFontStyleEx.Bold);
        var titleFont = new XFont("Arial", 11, XFontStyleEx.Bold);
        var subFont = new XFont("Arial", 8.5, XFontStyleEx.Regular);
        var rowHeight = size * 1.9;
        var grid = new XPen(XColor.FromArgb(200, 200, 200), 0.5);
        var headFill = new XSolidBrush(XColor.FromArgb(235, 238, 242));

        var pages = new List<PdfPage>();
        XGraphics? gfx = null;
        double y = 0;

        void NewPage()
        {
            gfx?.Dispose();
            var page = doc.AddPage();
            page.Size = PageSize.A4;
            page.Orientation = PageOrientation.Landscape;
            pages.Add(page);
            gfx = XGraphics.FromPdfPage(page);
            y = margin;
            if (pages.Count == 1)
            {
                for (var i = 0; i < title.Count; i++)
                {
                    gfx.DrawString(title[i], i == 0 ? titleFont : subFont, XBrushes.Black, new XPoint(margin, y + (i == 0 ? 11 : 9)));
                    y += i == 0 ? 16 : 12;
                }
                y += 6;
            }
            DrawRow(r.Columns.Select(c => new VoucherReportCell(c.Label)).ToList(), bold, headFill, header: true);
        }

        void DrawRow(IReadOnlyList<VoucherReportCell> cells, XFont f, XBrush? fill, bool header = false)
        {
            var x = margin;
            if (fill is not null)
                gfx!.DrawRectangle(fill, margin, y, widths.Sum(), rowHeight);
            for (var i = 0; i < widths.Length; i++)
            {
                gfx!.DrawRectangle(grid, x, y, widths[i], rowHeight);
                var text = Fit(gfx, cells[i].Text, f, widths[i] - 2 * padX);
                var right = numeric[i] && !header;
                gfx.DrawString(text, f, XBrushes.Black, new XRect(x + padX, y, widths[i] - 2 * padX, rowHeight),
                    right ? XStringFormats.CenterRight : XStringFormats.CenterLeft);
                x += widths[i];
            }
            y += rowHeight;
        }

        NewPage();
        foreach (var row in r.Rows)
        {
            if (y + rowHeight > pageHeight - margin - 12)
                NewPage();
            DrawRow(row.Cells, row.Emphasis ? bold : font, null);
        }
        if (totals is not null)
        {
            if (y + rowHeight > pageHeight - margin - 12)
                NewPage();
            DrawRow(totals, bold, headFill);
        }
        gfx?.Dispose();

        for (var i = 0; i < pages.Count; i++)
        {
            using var g = XGraphics.FromPdfPage(pages[i], XGraphicsPdfPageOptions.Append);
            Footer(g, margin, usable, pageHeight, printed, $"Page {i + 1} of {pages.Count}");
        }

        using var output = new MemoryStream();
        doc.Save(output, false);
        return output.ToArray();
    }

    private static double[] Measure(VoucherReportResult r, IReadOnlyList<VoucherReportCell>? totals, double size)
    {
        var font = new XFont("Arial", size, XFontStyleEx.Regular);
        var bold = new XFont("Arial", size, XFontStyleEx.Bold);
        using var measure = XGraphics.CreateMeasureContext(new XSize(2000, 2000), XGraphicsUnit.Point, XPageDirection.Downwards);
        return r.Columns.Select((c, i) =>
        {
            var w = measure.MeasureString(c.Label, bold).Width;
            foreach (var row in r.Rows)
                w = Math.Max(w, measure.MeasureString(row.Cells[i].Text, row.Emphasis ? bold : font).Width);
            if (totals is not null)
                w = Math.Max(w, measure.MeasureString(totals[i].Text, bold).Width);
            return w + 2 * 3 + 1;
        }).ToArray();
    }

    /// <summary>The text cut with "..." to fit the width.</summary>
    private static string Fit(XGraphics gfx, string text, XFont font, double width)
    {
        text = text.Replace('\r', ' ').Replace('\n', ' ');
        if (gfx.MeasureString(text, font).Width <= width)
            return text;
        var lo = 0;
        var hi = text.Length;
        while (lo < hi)
        {
            var mid = (lo + hi + 1) / 2;
            if (gfx.MeasureString(text[..mid] + "...", font).Width <= width) lo = mid; else hi = mid - 1;
        }
        return lo == 0 ? "" : text[..lo] + "...";
    }
}
