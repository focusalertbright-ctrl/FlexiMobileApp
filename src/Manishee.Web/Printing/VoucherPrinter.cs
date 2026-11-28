using Manishee.Data.Vouchers;
using Manishee.Domain.Vouchers;
using Microsoft.Reporting.NETCore;

namespace Manishee.Web.Printing;

public sealed class PrintOptions
{
    /// <summary>The desktop's ReportsDirectory (registry HKCU\Software\TManishee); only "Default" layouts are read from it.</summary>
    public string ReportsDirectory { get; set; } = "";
}

public sealed record PrintResult(byte[] Content, string FileName, string ContentType);

/// <summary>A layout with the report parameters it asks for (e.g. CopyType: 1 Original, 2 Duplicate, 3 Triplicate).</summary>
public sealed record PrintLayoutInfo(int Id, string Name, bool IsDefault, IReadOnlyList<string> Parameters);

/// <summary>
/// Renders a voucher with one of the company's own RDLC layouts, as the desktop's Report form does: the layout XML from
/// fl_printsettings (a "Default" layout already on disk wins, as the desktop does not overwrite it), the same data sets,
/// PDF output, and the voucher marked as printed.
/// </summary>
public sealed class VoucherPrinter(IVoucherPrintRepository repository, Microsoft.Extensions.Options.IOptions<PrintOptions> options, ILogger<VoucherPrinter> logger)
{
    private static readonly Dictionary<string, (string Format, string Extension, string ContentType)> Formats = new(StringComparer.OrdinalIgnoreCase)
    {
        ["pdf"] = ("PDF", "pdf", "application/pdf"),
        ["word"] = ("WORDOPENXML", "docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document"),
        ["excel"] = ("EXCELOPENXML", "xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
    };

    public async Task<IReadOnlyList<PrintLayoutInfo>> LayoutsAsync(VoucherDefinition type, CancellationToken ct)
    {
        var result = new List<PrintLayoutInfo>();
        foreach (var l in await repository.LayoutsAsync(type.Index, ct))
        {
            var layout = await repository.LayoutAsync(type.Index, l.Id, ct);
            if (layout is not null)
                result.Add(new PrintLayoutInfo(l.Id, l.Name, l.IsDefault, PromptedParameters(layout.Value.Xml)));
        }
        return result;
    }

    /// <summary>Report parameters without a default value: the desktop's viewer prompts for them.</summary>
    private static IReadOnlyList<string> PromptedParameters(string xml)
    {
        var names = new List<string>();
        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(xml, @"<ReportParameter Name=""([^""]+)"">(.*?)</ReportParameter>", System.Text.RegularExpressions.RegexOptions.Singleline))
            if (!m.Groups[2].Value.Contains("<DefaultValue>", StringComparison.Ordinal))
                names.Add(m.Groups[1].Value);
        return names;
    }

    public async Task<PrintResult?> RenderAsync(VoucherDefinition type, VoucherSettings settings, int id, int layoutId, IReadOnlyDictionary<string, string> parameters, string format, CancellationToken ct)
    {
        var layout = await repository.LayoutAsync(type.Index, layoutId, ct);
        if (layout is null)
            return null;
        var data = await repository.DataAsync(type, settings, id, ct);
        if (data is null)
            return null;

        var xml = layout.Value.Xml;
        if (layout.Value.Name == "Default" && options.Value.ReportsDirectory.Length > 0)
        {
            var path = Path.Combine(options.Value.ReportsDirectory, repository.DatabaseName, type.Index.ToString(), "Default.rdlc");
            if (File.Exists(path))
                xml = await File.ReadAllTextAsync(path, ct);
        }

        if (!Formats.TryGetValue(format, out var output))
            output = Formats["pdf"];
        var prompted = PromptedParameters(xml);

        byte[] Render(IReadOnlyDictionary<string, string> values)
        {
            var report = new LocalReport();
            using (var reader = new StringReader(xml))
                report.LoadReportDefinition(reader);
            foreach (var (name, table) in data.DataSets)
                report.DataSources.Add(new ReportDataSource(name, table));
            // Prompted parameters: the value asked for (CopyType), otherwise empty instead of failing.
            if (prompted.Count > 0)
                report.SetParameters(prompted.Select(p => new ReportParameter(p, values.TryGetValue(p, out var v) ? v : "")));
            try
            {
                return output.Format == "PDF" ? report.Render(output.Format, PdfDeviceInfo(xml)) : report.Render(output.Format);
            }
            catch (LocalProcessingException ex)
            {
                logger.LogError(ex, "Rendering layout {Layout} for {Type} {Number} failed", layout.Value.Name, type.Title, data.Number);
                throw new InvalidOperationException($"The print layout \"{layout.Value.Name}\" could not be rendered: {ex.InnerException?.Message ?? ex.Message}", ex);
            }
        }

        byte[] content;
        if (prompted.Contains(CopyTypeParameter) && !parameters.ContainsKey(CopyTypeParameter))
        {
            // A layout with copy labels prints Original, Duplicate and Triplicate in one document (one PDF, the copies
            // in order); Word / Excel exports hold one copy, the original.
            var copies = output.Format == "PDF" ? CopyTypes : CopyTypes[..1];
            var parts = copies.Select(c => Render(new Dictionary<string, string>(parameters) { [CopyTypeParameter] = c })).ToList();
            content = parts.Count == 1 ? parts[0] : MergePdf(parts);
        }
        else
            content = Render(parameters);
        await repository.MarkPrintedAsync(type, id, ct);
        var safe = string.Concat(data.Number.Select(ch => Path.GetInvalidFileNameChars().Contains(ch) ? '-' : ch));
        return new PrintResult(content, $"{type.Title.Replace(" ", "")}-{safe}.{output.Extension}", output.ContentType);
    }

    /// <summary>
    /// Report.btn_send_Click: the PDF the viewer shows (the Original copy), named "{number}_{ddMMyy_HHmm}.pdf", with the
    /// document number and net amount (Dt_Invoice InvoiceNo, fscreenvalue16) and the company name (Dt_companydetails).
    /// </summary>
    public async Task<SendDocument?> SendDocumentAsync(VoucherDefinition type, VoucherSettings settings, int id, int layoutId, DateTime now, CancellationToken ct)
    {
        var data = await repository.DataAsync(type, settings, id, ct);
        if (data is null)
            return null;
        var printed = await RenderAsync(type, settings, id, layoutId, new Dictionary<string, string> { [CopyTypeParameter] = "1" }, "pdf", ct);
        if (printed is null)
            return null;
        static string Cell(System.Data.DataTable t, string column) =>
            t.Rows.Count > 0 && t.Columns.Contains(column) && t.Rows[0][column] is not DBNull and var v
                ? Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture)?.Trim() ?? "" : "";
        var invoice = data.DataSets["Dt_Invoice"];
        var number = Cell(invoice, "InvoiceNo") is { Length: > 0 } n ? n : data.Number;
        var safe = string.Concat(number.Select(ch => Path.GetInvalidFileNameChars().Contains(ch) ? '-' : ch));
        return new SendDocument(printed.Content, $"{safe}_{now:ddMMyy_HHmm}.pdf", number, Cell(invoice, "fscreenvalue16"),
            Cell(data.DataSets["Dt_companydetails"], "companyname"));
    }

    /// <summary>The report parameter of layouts with copy labels (1 Original, 2 Duplicate, 3 Triplicate).</summary>
    public const string CopyTypeParameter = "CopyType";

    private static readonly string[] CopyTypes = ["1", "2", "3"];

    /// <summary>
    /// Report.DeviceInfor: the desktop renders PDFs with the viewer's page settings — page size and margins in whole
    /// hundredths of an inch — not the report's exact sizes. A4 with 1 cm margins becomes 8.27in with 0.39in margins,
    /// which leaves room for a body a little wider than 19 cm; with the exact sizes it would spill onto a second page.
    /// </summary>
    private static string? PdfDeviceInfo(string xml)
    {
        string? Size(string tag) => Inches(System.Text.RegularExpressions.Regex.Match(xml, $"<{tag}>([^<]*)</{tag}>").Groups[1].Value) is { } v
            ? (Math.Round(v * 100, MidpointRounding.AwayFromZero) / 100).ToString(System.Globalization.CultureInfo.InvariantCulture) + "in"
            : null;
        var (width, height) = (Size("PageWidth"), Size("PageHeight"));
        if (width is null || height is null)
            return null;
        string Margin(string tag) => Size(tag) ?? "0in";
        return "<DeviceInfo><OutputFormat>PDF</OutputFormat>"
            + $"<PageWidth>{width}</PageWidth><PageHeight>{height}</PageHeight>"
            + $"<MarginTop>{Margin("TopMargin")}</MarginTop><MarginLeft>{Margin("LeftMargin")}</MarginLeft>"
            + $"<MarginRight>{Margin("RightMargin")}</MarginRight><MarginBottom>{Margin("BottomMargin")}</MarginBottom>"
            + "</DeviceInfo>";
    }

    /// <summary>An RDL size ("21cm", "0.5in", "10mm", "12pt", "1pc") in inches; null when missing or unreadable.</summary>
    private static double? Inches(string size)
    {
        var m = System.Text.RegularExpressions.Regex.Match(size.Trim(), @"^([0-9]*\.?[0-9]+)\s*(cm|mm|in|pt|pc)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        if (!m.Success || !double.TryParse(m.Groups[1].Value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v))
            return null;
        return m.Groups[2].Value.ToLowerInvariant() switch
        {
            "cm" => v / 2.54, "mm" => v / 25.4, "pt" => v / 72, "pc" => v / 6, _ => v
        };
    }

    /// <summary>The pages of several PDFs, in order, as one PDF.</summary>
    private static byte[] MergePdf(IEnumerable<byte[]> parts)
    {
        using var merged = new PdfSharp.Pdf.PdfDocument();
        foreach (var part in parts)
        {
            using var stream = new MemoryStream(part);
            using var doc = PdfSharp.Pdf.IO.PdfReader.Open(stream, PdfSharp.Pdf.IO.PdfDocumentOpenMode.Import);
            foreach (var page in doc.Pages)
                merged.AddPage(page);
        }
        using var result = new MemoryStream();
        merged.Save(result);
        return result.ToArray();
    }
}
