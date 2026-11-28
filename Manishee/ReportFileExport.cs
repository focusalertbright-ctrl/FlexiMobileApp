using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security;
using System.Text;
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace Manishee
{
    /// <summary>One cell of an exported report: its text as shown, and its number when it is one.</summary>
    public sealed class ReportCell
    {
        public ReportCell(string text, double? number = null)
        {
            Text = text ?? "";
            Number = number;
        }

        public string Text { get; private set; }
        public double? Number { get; private set; }
    }

    public sealed class ReportRow
    {
        public ReportRow(List<ReportCell> cells, bool bold = false)
        {
            Cells = cells;
            Bold = bold;
        }

        public List<ReportCell> Cells { get; private set; }

        /// <summary>A sub total or total inside the rows (the ageing reports' "Sub Total" / "Total"), written bold.</summary>
        public bool Bold { get; private set; }
    }

    /// <summary>
    /// A report as it is exported, the same in the web version (Manishee.Web ReportExport): the heading lines (company, report and
    /// view, period), the column captions, every row (not just the page on screen) and the totals row.
    /// </summary>
    public sealed class ReportTable
    {
        public ReportTable()
        {
            Heading = new List<string>();
            Headers = new List<string>();
            Numeric = new List<bool>();
            Rows = new List<ReportRow>();
        }

        public List<string> Heading { get; private set; }
        public List<string> Headers { get; private set; }

        /// <summary>Per column: numbers, right aligned and summed.</summary>
        public List<bool> Numeric { get; private set; }

        public List<ReportRow> Rows { get; private set; }

        /// <summary>The totals row (null cells are blank; the first, when blank, says "Total"); null when there is none.</summary>
        public List<ReportCell> Totals { get; set; }

        /// <summary>"Printed by ... on ...": the PDF's page footer and a line under the sheet's heading.</summary>
        public string Printed { get; set; }

        public bool HasTotals
        {
            get { return Rows.Count > 0 && Totals != null && Totals.Any(t => t != null); }
        }

        /// <summary>"Printed by user on dd-MM-yyyy hh:mm tt", as the web version writes it.</summary>
        public static string PrintedLine()
        {
            string user = "";
            try
            {
                user = frm_main.instance.lbl_uname.Text.Trim();
            }
            catch
            {
                user = "";
            }
            return "Printed by " + user + " on " + DateTime.Now.ToString("dd-MM-yyyy hh:mm tt", CultureInfo.InvariantCulture);
        }

        /// <summary>A cell of a database value: numbers keep their value (two decimals shown), dates dd-MM-yyyy.</summary>
        public static ReportCell CellOf(object value, bool numeric)
        {
            if (value == null || value == DBNull.Value)
                return new ReportCell("");
            if (value is DateTime)
                return new ReportCell(((DateTime)value).ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));
            if (numeric)
            {
                double n;
                if (value is IConvertible && !(value is string))
                {
                    try
                    {
                        n = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                        return new ReportCell(Format(n), n);
                    }
                    catch
                    {
                        // not a number after all
                    }
                }
                if (TryNumber(value.ToString(), out n))
                    return new ReportCell(Format(n), n);
            }
            return new ReportCell(value.ToString().Trim());
        }

        /// <summary>A shown amount ("1,23,456.50", "-12.00") read back as a number.</summary>
        public static bool TryNumber(string text, out double number)
        {
            string s = (text ?? "").Trim().Replace(",", "");
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out number) && !double.IsNaN(number) && !double.IsInfinity(number);
        }

        public static string Format(double n)
        {
            return n.ToString("#,##0.00", CultureInfo.InvariantCulture);
        }
    }

    /// <summary>
    /// Report export to Excel (.xlsx, written directly: Office is not needed), PDF (A4 landscape, PDFsharp) and CSV — the
    /// same files the web version gives. Numbers stay numbers in Excel and CSV.
    /// </summary>
    public static class ReportFileExport
    {
        public const string SaveFilter = "Excel Workbook (*.xlsx)|*.xlsx|PDF (*.pdf)|*.pdf|CSV (*.csv)|*.csv";

        /// <summary>By the file's extension: .xlsx, .pdf or .csv.</summary>
        public static void Save(ReportTable table, string path)
        {
            string ext = (Path.GetExtension(path) ?? "").ToLowerInvariant();
            byte[] bytes;
            if (ext == ".pdf")
                bytes = Pdf(table);
            else if (ext == ".csv")
                bytes = Csv(table);
            else
                bytes = Xlsx(table);
            File.WriteAllBytes(path, bytes);
        }

        // ---- CSV ----

        public static byte[] Csv(ReportTable t)
        {
            StringBuilder csv = new StringBuilder();
            csv.AppendLine(string.Join(",", t.Headers.Select(Field)));
            foreach (ReportRow row in t.Rows)
                csv.AppendLine(string.Join(",", row.Cells.Select(CsvValue)));
            if (t.HasTotals)
                csv.AppendLine(string.Join(",", t.Totals.Select((c, i) => i == 0 && c == null ? "Total" : CsvValue(c))));
            byte[] body = Encoding.UTF8.GetBytes(csv.ToString());
            return Encoding.UTF8.GetPreamble().Concat(body).ToArray();
        }

        private static string Field(string s)
        {
            s = s ?? "";
            return s.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
        }

        /// <summary>Numbers without thousands separators, so Excel reads them as numbers.</summary>
        private static string CsvValue(ReportCell c)
        {
            if (c == null)
                return "";
            return c.Number.HasValue ? c.Number.Value.ToString("0.######", CultureInfo.InvariantCulture) : Field(c.Text);
        }

        // ---- Excel ----

        /// <summary>Decimal places a numeric column shows (the most any of its values has), 0-6.</summary>
        private static int[] Decimals(ReportTable t)
        {
            int[] d = new int[t.Headers.Count];
            for (int col = 0; col < t.Headers.Count; col++)
            {
                List<ReportCell> list = t.Rows.Where(r => col < r.Cells.Count).Select(r => r.Cells[col]).ToList();
                if (t.Totals != null && col < t.Totals.Count && t.Totals[col] != null)
                    list.Add(t.Totals[col]);
                d[col] = list.Where(c => c.Number.HasValue)
                    .Select(c => c.Text.LastIndexOf('.') >= 0 ? Math.Min(c.Text.Length - c.Text.LastIndexOf('.') - 1, 6) : 0)
                    .DefaultIfEmpty(0).Max();
            }
            return d;
        }

        /// <summary>
        /// A minimal Office Open XML workbook: the heading lines (company bold) and a blank row, then the bold frozen header row
        /// with a filter, numbers with their decimals, bold total rows, columns sized to their contents.
        /// Styles: 0 text, 1 bold, 2+d number with d decimals, 9+d bold number.
        /// </summary>
        public static byte[] Xlsx(ReportTable t)
        {
            List<string> heading = new List<string>(t.Heading);
            if (!string.IsNullOrEmpty(t.Printed))
                heading.Add(t.Printed);
            int top = heading.Count + 1;
            int[] decimals = Decimals(t);
            double[] widths = t.Headers.Select(h => (double)h.Length).ToArray();
            StringBuilder sheet = new StringBuilder();

            Action<int, IList<ReportCell>, bool> row = (index, cells, bold) =>
            {
                sheet.Append("<row r=\"" + index + "\">");
                for (int i = 0; i < cells.Count && i < t.Headers.Count; i++)
                {
                    ReportCell cell = cells[i];
                    if (cell == null) continue;
                    string at = Col(i) + index;
                    widths[i] = Math.Max(widths[i], cell.Text.Length);
                    if (cell.Number.HasValue)
                        sheet.Append("<c r=\"" + at + "\" s=\"" + ((bold ? 9 : 2) + decimals[i]) + "\"><v>" + cell.Number.Value.ToString("R", CultureInfo.InvariantCulture) + "</v></c>");
                    else if (cell.Text.Length > 0)
                        sheet.Append("<c r=\"" + at + "\" t=\"inlineStr\"" + (bold ? " s=\"1\"" : "") + "><is><t xml:space=\"preserve\">" + Esc(cell.Text) + "</t></is></c>");
                }
                sheet.Append("</row>");
            };

            for (int h = 0; h < heading.Count; h++)
                sheet.Append("<row r=\"" + (h + 1) + "\"><c r=\"A" + (h + 1) + "\" t=\"inlineStr\"" + (h == 0 ? " s=\"1\"" : "") + "><is><t xml:space=\"preserve\">"
                    + Esc(heading[h]) + "</t></is></c></row>");
            int head = top + 1;
            row(head, t.Headers.Select(c => new ReportCell(c)).ToList(), true);
            for (int n = 0; n < t.Rows.Count; n++)
                row(head + 1 + n, t.Rows[n].Cells, t.Rows[n].Bold);
            if (t.HasTotals)
                row(head + t.Rows.Count + 1, t.Totals.Select((c, i) => c ?? (i == 0 ? new ReportCell("Total") : null)).ToList(), true);

            string cols = string.Concat(widths.Select((w, i) => "<col min=\"" + (i + 1) + "\" max=\"" + (i + 1) + "\" width=\""
                + Math.Min(Math.Max(w + 2, 6), 60).ToString(CultureInfo.InvariantCulture) + "\" customWidth=\"1\"/>"));
            string lastCol = Col(Math.Max(t.Headers.Count - 1, 0));
            string filter = "A" + head + ":" + lastCol + (head + t.Rows.Count);
            string worksheet = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                + "<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">"
                + "<sheetViews><sheetView workbookViewId=\"0\"><pane ySplit=\"" + head + "\" topLeftCell=\"A" + (head + 1) + "\" activePane=\"bottomLeft\" state=\"frozen\"/></sheetView></sheetViews>"
                + "<cols>" + cols + "</cols><sheetData>" + sheet + "</sheetData>"
                + (t.Rows.Count > 0 ? "<autoFilter ref=\"" + filter + "\"/>" : "")
                + "</worksheet>";

            Func<int, string> fmt = d => d == 0 ? "#,##0" : "#,##0." + new string('0', d);
            string numFmts = string.Concat(Enumerable.Range(0, 7).Select(d => "<numFmt numFmtId=\"" + (164 + d) + "\" formatCode=\"" + fmt(d) + "\"/>"));
            string xfs = "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>"
                + "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\"/>"
                + string.Concat(Enumerable.Range(0, 7).Select(d => "<xf numFmtId=\"" + (164 + d) + "\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>"))
                + string.Concat(Enumerable.Range(0, 7).Select(d => "<xf numFmtId=\"" + (164 + d) + "\" fontId=\"1\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\"/>"));
            string styles = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                + "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">"
                + "<numFmts count=\"7\">" + numFmts + "</numFmts>"
                + "<fonts count=\"2\"><font><sz val=\"11\"/><name val=\"Calibri\"/></font><font><b/><sz val=\"11\"/><name val=\"Calibri\"/></font></fonts>"
                + "<fills count=\"2\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill></fills>"
                + "<borders count=\"1\"><border><left/><right/><top/><bottom/><diagonal/></border></borders>"
                + "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>"
                + "<cellXfs count=\"16\">" + xfs + "</cellXfs></styleSheet>";
            string workbook = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                + "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">"
                + "<sheets><sheet name=\"Report\" sheetId=\"1\" r:id=\"rId1\"/></sheets>"
                + (t.Rows.Count > 0 ? "<definedNames><definedName name=\"_xlnm._FilterDatabase\" localSheetId=\"0\" hidden=\"1\">Report!$A$" + head + ":$" + lastCol + "$" + (head + t.Rows.Count) + "</definedName></definedNames>" : "")
                + "</workbook>";

            using (MemoryStream output = new MemoryStream())
            {
                using (ZipArchive zip = new ZipArchive(output, ZipArchiveMode.Create, true))
                {
                    Action<string, string> add = (path, xml) =>
                    {
                        using (StreamWriter w = new StreamWriter(zip.CreateEntry(path, CompressionLevel.Optimal).Open(), new UTF8Encoding(false)))
                            w.Write(xml);
                    };
                    add("[Content_Types].xml", "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                        + "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">"
                        + "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>"
                        + "<Default Extension=\"xml\" ContentType=\"application/xml\"/>"
                        + "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>"
                        + "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>"
                        + "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>"
                        + "</Types>");
                    add("_rels/.rels", "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                        + "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">"
                        + "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>"
                        + "</Relationships>");
                    add("xl/workbook.xml", workbook);
                    add("xl/_rels/workbook.xml.rels", "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                        + "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">"
                        + "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>"
                        + "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>"
                        + "</Relationships>");
                    add("xl/styles.xml", styles);
                    add("xl/worksheets/sheet1.xml", worksheet);
                }
                return output.ToArray();
            }
        }

        private static string Col(int i)
        {
            string s = "";
            for (i++; i > 0; i = (i - 1) / 26)
                s = (char)('A' + (i - 1) % 26) + s;
            return s;
        }

        private static string Esc(string s)
        {
            string clean = new string((s ?? "").Where(ch => ch == '\t' || ch == '\n' || ch == '\r' || ch >= ' ').ToArray());
            return SecurityElement.Escape(clean) ?? "";
        }

        // ---- PDF ----

        /// <summary>Fonts with Unicode encoding, so Tamil and other non-Latin names print.</summary>
        internal static XFont Font(double size, bool bold)
        {
            return new XFont("Arial", size, bold ? XFontStyle.Bold : XFontStyle.Regular, new XPdfFontOptions(PdfFontEncoding.Unicode));
        }

        /// <summary>The foot of an exported page: who printed it and when on the left, "Page n of m" on the right.</summary>
        internal static void Footer(XGraphics g, double margin, double width, double pageHeight, string printed, string page)
        {
            XFont font = Font(8.5, false);
            XRect at = new XRect(margin, pageHeight - margin, width, 12);
            if (!string.IsNullOrEmpty(printed))
                g.DrawString(printed, font, XBrushes.Gray, at, XStringFormats.CenterLeft);
            if (page != null)
                g.DrawString(page, font, XBrushes.Gray, at, XStringFormats.CenterRight);
        }

        /// <summary>
        /// A4 landscape: the heading, the header row repeated on every page, bold total rows, "Page n of m". Columns are sized
        /// to their contents; when they do not fit the font shrinks (down to 6pt), then the widest columns are cut with "...".
        /// </summary>
        public static byte[] Pdf(ReportTable t)
        {
            const double margin = 28, padX = 3, minFont = 6;
            PdfDocument doc = new PdfDocument();
            doc.Info.Title = t.Heading.Count > 1 ? t.Heading[1] : "Report";

            PdfPage probe = doc.AddPage();
            probe.Size = PageSize.A4;
            probe.Orientation = PageOrientation.Landscape;
            double pageWidth = probe.Width.Point;
            double pageHeight = probe.Height.Point;
            double usable = pageWidth - 2 * margin;

            List<ReportCell> totals = t.HasTotals ? t.Totals.Select((c, i) => c ?? new ReportCell(i == 0 ? "Total" : "")).ToList() : null;
            int columns = t.Headers.Count;

            double size = 8;
            double[] widths;
            using (XGraphics measure = XGraphics.FromPdfPage(probe))
            {
                while (true)
                {
                    widths = Measure(measure, t, totals, size);
                    if (widths.Sum() <= usable || size <= minFont) break;
                    size -= 0.5;
                }
            }
            doc.Pages.Remove(probe);
            // Still too wide: take width from the widest columns first.
            while (columns > 0 && widths.Sum() > usable + 0.5)
            {
                int widest = Array.IndexOf(widths, widths.Max());
                double second = widths.Where((_, i) => i != widest).DefaultIfEmpty(0).Max();
                widths[widest] = Math.Max(Math.Max(second, 30), widths[widest] - (widths.Sum() - usable));
                if (widths.All(w => w <= 30)) break;
            }

            XFont font = Font(size, false), bold = Font(size, true), titleFont = Font(11, true), subFont = Font(8.5, false);
            double rowHeight = size * 1.9;
            XPen grid = new XPen(XColor.FromArgb(200, 200, 200), 0.5);
            XBrush headFill = new XSolidBrush(XColor.FromArgb(235, 238, 242));
            List<PdfPage> pages = new List<PdfPage>();
            XGraphics gfx = null;
            double y = 0;

            Action<IList<ReportCell>, XFont, XBrush, bool> drawRow = (cells, f, fill, header) =>
            {
                double x = margin;
                if (fill != null)
                    gfx.DrawRectangle(fill, margin, y, widths.Sum(), rowHeight);
                for (int i = 0; i < widths.Length; i++)
                {
                    gfx.DrawRectangle(grid, x, y, widths[i], rowHeight);
                    string text = Fit(gfx, i < cells.Count && cells[i] != null ? cells[i].Text : "", f, widths[i] - 2 * padX);
                    bool right = t.Numeric[i] && !header;
                    gfx.DrawString(text, f, XBrushes.Black, new XRect(x + padX, y, widths[i] - 2 * padX, rowHeight),
                        right ? XStringFormats.CenterRight : XStringFormats.CenterLeft);
                    x += widths[i];
                }
                y += rowHeight;
            };
            Action newPage = () =>
            {
                if (gfx != null) gfx.Dispose();
                PdfPage page = doc.AddPage();
                page.Size = PageSize.A4;
                page.Orientation = PageOrientation.Landscape;
                pages.Add(page);
                gfx = XGraphics.FromPdfPage(page);
                y = margin;
                if (pages.Count == 1)
                {
                    for (int i = 0; i < t.Heading.Count; i++)
                    {
                        gfx.DrawString(t.Heading[i], i == 0 ? titleFont : subFont, XBrushes.Black, new XPoint(margin, y + (i == 0 ? 11 : 9)));
                        y += i == 0 ? 16 : 12;
                    }
                    y += 6;
                }
                drawRow(t.Headers.Select(h => new ReportCell(h)).ToList(), bold, headFill, true);
            };

            newPage();
            foreach (ReportRow r in t.Rows)
            {
                if (y + rowHeight > pageHeight - margin - 12)
                    newPage();
                drawRow(r.Cells, r.Bold ? bold : font, null, false);
            }
            if (totals != null)
            {
                if (y + rowHeight > pageHeight - margin - 12)
                    newPage();
                drawRow(totals, bold, headFill, false);
            }
            if (gfx != null) gfx.Dispose();

            for (int i = 0; i < pages.Count; i++)
            {
                using (XGraphics g = XGraphics.FromPdfPage(pages[i], XGraphicsPdfPageOptions.Append))
                    Footer(g, margin, usable, pageHeight, t.Printed, "Page " + (i + 1) + " of " + pages.Count);
            }

            using (MemoryStream output = new MemoryStream())
            {
                doc.Save(output, false);
                return output.ToArray();
            }
        }

        private static double[] Measure(XGraphics g, ReportTable t, List<ReportCell> totals, double size)
        {
            XFont font = Font(size, false), bold = Font(size, true);
            return t.Headers.Select((h, i) =>
            {
                double w = g.MeasureString(h, bold).Width;
                foreach (ReportRow r in t.Rows)
                    if (i < r.Cells.Count)
                        w = Math.Max(w, g.MeasureString(r.Cells[i].Text, r.Bold ? bold : font).Width);
                if (totals != null && i < totals.Count)
                    w = Math.Max(w, g.MeasureString(totals[i].Text, bold).Width);
                return w + 2 * 3 + 1;
            }).ToArray();
        }

        /// <summary>The text cut with "..." to fit the width.</summary>
        private static string Fit(XGraphics gfx, string text, XFont font, double width)
        {
            text = (text ?? "").Replace('\r', ' ').Replace('\n', ' ');
            if (text.Length == 0 || gfx.MeasureString(text, font).Width <= width)
                return text;
            int lo = 0, hi = text.Length;
            while (lo < hi)
            {
                int mid = (lo + hi + 1) / 2;
                if (gfx.MeasureString(text.Substring(0, mid) + "...", font).Width <= width) lo = mid; else hi = mid - 1;
            }
            return lo == 0 ? "" : text.Substring(0, lo) + "...";
        }
    }
}
