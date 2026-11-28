using System.Globalization;
using Manishee.Domain.Reports;
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace Manishee.Web.Printing;

/// <summary>
/// A summary report's graph as a PDF (one A4 landscape page, drawn as vectors): the same bars as on screen
/// (<see cref="VoucherReportChart.Bars"/>), periods as columns, masters as horizontal bars, under the report's heading.
/// </summary>
public static class ReportChartExport
{
    private static readonly XColor Blue = XColor.FromArgb(0x1f, 0x5f, 0xa8), Green = XColor.FromArgb(0x2e, 0x9c, 0x5a);

    /// <param name="title">Company, report and period, as on the report PDF.</param>
    /// <param name="printed">Who exported it and when, in the page footer.</param>
    public static byte[] Pdf(VoucherReportChart chart, bool quantity, IReadOnlyList<string> title, string printed)
    {
        ReportExport.EnsureFonts();
        const double margin = 28;
        using var doc = new PdfDocument();
        doc.Info.Title = (title.Count > 1 ? title[1] : "Report") + " graph";
        var page = doc.AddPage();
        page.Size = PageSize.A4;
        page.Orientation = PageOrientation.Landscape;
        using var gfx = XGraphics.FromPdfPage(page);
        var width = page.Width.Point - 2 * margin;
        var height = page.Height.Point;

        var titleFont = new XFont("Arial", 11, XFontStyleEx.Bold);
        var subFont = new XFont("Arial", 8.5, XFontStyleEx.Regular);
        var font = new XFont("Arial", 7.5, XFontStyleEx.Regular);
        var y = margin;
        for (var i = 0; i < title.Count; i++)
        {
            gfx.DrawString(title[i], i == 0 ? titleFont : subFont, XBrushes.Black, new XPoint(margin, y + (i == 0 ? 11 : 9)));
            y += i == 0 ? 16 : 12;
        }
        gfx.DrawString("Graph by " + (quantity ? "quantity" : "value"), subFont, XBrushes.Gray, new XPoint(margin, y + 9));
        y += 22;

        var bars = chart.Bars(quantity);
        string Text(double v) => quantity ? v.ToString("#,##0.###", CultureInfo.InvariantCulture) : v.ToString("#,##0.00", CultureInfo.InvariantCulture);
        var (low, high, step) = Scale(bars.Select(b => b.Value).DefaultIfEmpty(0).Min(), bars.Select(b => b.Value).DefaultIfEmpty(0).Max());
        var brush = new XSolidBrush(quantity ? Green : Blue);
        var grid = new XPen(XColor.FromArgb(220, 220, 220), 0.5);
        var axis = new XPen(XColor.FromArgb(120, 120, 120), 0.8);
        var bottom = height - margin - 14;
        var ticks = Enumerable.Range(0, (int)Math.Round((high - low) / step) + 1).Select(i => low + i * step).ToList();
        var tickWidth = ticks.Max(t => gfx.MeasureString(Text(t), font).Width);

        if (chart.ByPeriod)
        {
            // Columns in date order; the labels turn to a slant when they do not fit under their column.
            var labelWidth = bars.Select(b => gfx.MeasureString(b.Label, font).Width).DefaultIfEmpty(0).Max();
            var left = margin + tickWidth + 6;
            var plotWidth = margin + width - left;
            var slot = plotWidth / Math.Max(bars.Count, 1);
            var slant = labelWidth > slot - 4;
            var labelHeight = slant ? labelWidth * 0.71 + 8 : 14;
            var top = y;
            var plotBottom = bottom - labelHeight;
            double Y(double v) => plotBottom - (v - low) / (high - low) * (plotBottom - top);
            foreach (var t in ticks)
            {
                gfx.DrawLine(grid, left, Y(t), left + plotWidth, Y(t));
                gfx.DrawString(Text(t), font, XBrushes.Gray, new XRect(margin, Y(t) - 5, tickWidth, 10), XStringFormats.CenterRight);
            }
            var barWidth = Math.Min(slot * 0.7, 40);
            for (var i = 0; i < bars.Count; i++)
            {
                var cx = left + slot * (i + 0.5);
                var (a, b) = (Y(Math.Max(bars[i].Value, 0)), Y(Math.Min(bars[i].Value, 0)));
                gfx.DrawRectangle(brush, cx - barWidth / 2, a, barWidth, Math.Max(b - a, 0.5));
                if (slant)
                {
                    var state = gfx.Save();
                    gfx.RotateAtTransform(-45, new XPoint(cx, plotBottom + 6));
                    var w = gfx.MeasureString(bars[i].Label, font).Width;
                    gfx.DrawString(bars[i].Label, font, XBrushes.Black, new XRect(cx - w, plotBottom + 1, w, 10), XStringFormats.CenterRight);
                    gfx.Restore(state);
                }
                else
                    gfx.DrawString(bars[i].Label, font, XBrushes.Black, new XRect(cx - slot / 2, plotBottom + 2, slot, 10), XStringFormats.Center);
            }
            gfx.DrawLine(axis, left, Y(0), left + plotWidth, Y(0));
        }
        else
        {
            // Horizontal bars, largest first; the name on the left, the figure at the bar's end.
            var labelWidth = Math.Min(bars.Select(b => gfx.MeasureString(b.Label, font).Width).DefaultIfEmpty(0).Max(), width * 0.3);
            var valueWidth = bars.Select(b => gfx.MeasureString(Text(b.Value), font).Width).DefaultIfEmpty(0).Max() + 6;
            var left = margin + labelWidth + 6;
            var plotWidth = margin + width - left - valueWidth;
            var top = y;
            var plotBottom = bottom - 12;
            var slot = Math.Min((plotBottom - top) / Math.Max(bars.Count, 1), 28);
            double X(double v) => left + (v - low) / (high - low) * plotWidth;
            var chartBottom = top + slot * bars.Count;
            foreach (var t in ticks)
            {
                gfx.DrawLine(grid, X(t), top, X(t), chartBottom);
                gfx.DrawString(Text(t), font, XBrushes.Gray, new XRect(X(t) - 40, chartBottom + 2, 80, 10), XStringFormats.Center);
            }
            for (var i = 0; i < bars.Count; i++)
            {
                var cy = top + slot * (i + 0.5);
                var (a, b) = (X(Math.Min(bars[i].Value, 0)), X(Math.Max(bars[i].Value, 0)));
                gfx.DrawRectangle(brush, a, cy - slot * 0.35, Math.Max(b - a, 0.5), slot * 0.7);
                gfx.DrawString(Fit(gfx, bars[i].Label, font, labelWidth), font, XBrushes.Black, new XRect(margin, cy - 5, labelWidth, 10), XStringFormats.CenterRight);
                gfx.DrawString(Text(bars[i].Value), font, XBrushes.Black, new XRect(b + 3, cy - 5, valueWidth, 10), XStringFormats.CenterLeft);
            }
            gfx.DrawLine(axis, X(0), top, X(0), chartBottom);
        }
        ReportExport.Footer(gfx, margin, width, height, printed, null);

        using var output = new MemoryStream();
        doc.Save(output, false);
        return output.ToArray();
    }

    /// <summary>An axis from <paramref name="min"/> to <paramref name="max"/> (always taking in 0) in about five round steps.</summary>
    private static (double Low, double High, double Step) Scale(double min, double max)
    {
        min = Math.Min(min, 0);
        max = Math.Max(max, 0);
        if (max - min < 1e-9)
            max = min + 1;
        var raw = (max - min) / 5;
        var power = Math.Pow(10, Math.Floor(Math.Log10(raw)));
        var step = new[] { 1, 2, 2.5, 5, 10 }.Select(m => m * power).First(s => s >= raw);
        return (Math.Floor(min / step) * step, Math.Ceiling(max / step) * step, step);
    }

    private static string Fit(XGraphics gfx, string text, XFont font, double width)
    {
        if (gfx.MeasureString(text, font).Width <= width)
            return text;
        while (text.Length > 1 && gfx.MeasureString(text + "...", font).Width > width)
            text = text[..^1];
        return text + "...";
    }
}
