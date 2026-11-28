using Manishee.Data.Reports;
using Manishee.Data.Vouchers;
using Manishee.Domain.Reports;
using Manishee.Domain.Vouchers;
using Manishee.Services.Security;

namespace Manishee.Services.Reports;

/// <summary>A report run: the view, its filter and the grouped rows.</summary>
public sealed class VoucherReport
{
    public required VoucherDefinition Type { get; init; }
    public required VoucherReportMode Mode { get; init; }
    public required VoucherReportFilter Filter { get; init; }
    public required VoucherReportResult Result { get; init; }

    /// <summary>The year-wise view covers every year (the desktop ignores the dates for it).</summary>
    public bool AllDates => Mode == VoucherReportMode.Year;
}

public interface IVoucherReportService
{
    /// <summary>Reports follow the voucher type's view right (the desktop has no separate report rights).</summary>
    bool CanView(VoucherDefinition type);

    Task<VoucherReport> RunAsync(VoucherDefinition type, VoucherReportMode mode, VoucherReportFilter filter, CancellationToken ct = default);

    /// <summary>A filter dropdown's choices: what this report run covers (see <see cref="IVoucherReportRepository.OptionsAsync"/>).</summary>
    Task<IReadOnlyList<ReportFilterOption>> OptionsAsync(VoucherReport report, ReportFilterField field, CancellationToken ct = default);
}

public sealed class VoucherReportService(IVoucherReportRepository reports, IVoucherRepository vouchers, ICurrentUser user) : IVoucherReportService
{
    /// <summary>The desktop's Report menu right: "Sales Report,view", "Purchase Bill Report,view", ...</summary>
    public bool CanView(VoucherDefinition type) => user.HasRight(type.ReportRightsItem, "view");

    public async Task<VoucherReport> RunAsync(VoucherDefinition type, VoucherReportMode mode, VoucherReportFilter filter, CancellationToken ct = default)
    {
        if (!VoucherReportModes.For(type).Contains(mode))
            mode = VoucherReportMode.Voucher;
        var settings = await vouchers.SettingsAsync(type.Index, ct);
        var columns = await ColumnsAsync(type, mode, ct);
        // Text columns beyond the line's own (address, HSN code, custom fields): read from where they are.
        var wanted = columns.Where(c => c.Visible && c.IsText && !VoucherReportBuilder.IsBuiltIn(c.Name)).Select(c => c.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        List<ReportSourceColumn> texts = wanted.Count == 0 ? [] : (await reports.SourceColumnsAsync(type.Index, ct)).Where(s => wanted.Contains(s.Name)).ToList();
        var lines = await reports.LinesAsync(type, filter, mode == VoucherReportMode.Year, ct, texts);
        // A line's net: its add-to-net columns (frm_salinv's body total; the desktop report's pronetamount).
        var netColumns = settings.NetColumns.Select(c => c.DbName).ToList();
        double LineNet(VoucherReportLine l) => netColumns.Count > 0 ? netColumns.Sum(c => l[c]) : l["fgross"];
        return new VoucherReport
        {
            Type = type, Mode = mode, Filter = filter,
            Result = VoucherReportBuilder.Build(mode, columns, lines, LineNet)
        };
    }

    /// <summary>
    /// A view's columns (fl_reportvchcolumn). The desktop has no Opening Balance report, so the company has no report
    /// settings for it: it takes the Journal report's (the same kind of account lines), its number column captioned
    /// "Opening Balance No"; without those either, Date, number, Account and Debit Amount (the desktop's journal defaults).
    /// </summary>
    private async Task<IReadOnlyList<VoucherReportColumn>> ColumnsAsync(VoucherDefinition type, VoucherReportMode mode, CancellationToken ct)
    {
        var columns = await reports.ColumnsAsync(type.Index, mode, ct);
        if (columns.Count > 0 || type.Index != VoucherTypes.OpeningBalance.Index)
            return columns;
        columns = await reports.ColumnsAsync(VoucherTypes.Journal.Index, mode, ct);
        if (columns.Count == 0)
            columns = mode is VoucherReportMode.Voucher or VoucherReportMode.Detail
                ? [new(1, "Date", "Date", 1, true, true, "String", null), new(2, "InvoiceNo", type.NumberLabel, 2, true, true, "String", null),
                   new(3, "fdebitacc1", "Account", 3, true, true, "Int32", null), new(4, "fdebitamount", "Debit Amount", 4, true, true, "Double", null)]
                : [new(1, "fdebitacc1", "Account", 1, true, true, "Int32", null), new(2, "fdebitamount", "Debit Amount", 2, true, true, "Double", null)];
        return columns.Select(c => c.Name.Equals("InvoiceNo", StringComparison.OrdinalIgnoreCase) ? c with { Label = type.NumberLabel } : c).ToList();
    }

    public Task<IReadOnlyList<ReportFilterOption>> OptionsAsync(VoucherReport report, ReportFilterField field, CancellationToken ct = default) =>
        reports.OptionsAsync(report.Type, report.Filter, report.AllDates, field, ct);
}
