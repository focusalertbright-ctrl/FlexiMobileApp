using Manishee.Data.Reports;
using Manishee.Domain.Reports;
using Manishee.Services.Security;

namespace Manishee.Services.Reports;

public interface IAgeingReportService
{
    /// <summary>The desktop's Report menu right: "Receivables,view" / "Payables,view".</summary>
    bool CanView(AgeingSide side);

    Task<IReadOnlyList<ReportFilterOption>> PartiesAsync(AgeingSide side, CancellationToken ct = default);

    Task<AgeingReport> RunAsync(AgeingSide side, AgeingView view, int partyId, DateTime from, DateTime to, CancellationToken ct = default);
}

public sealed class AgeingReportService(IAgeingReportRepository reports, ICurrentUser user) : IAgeingReportService
{
    public bool CanView(AgeingSide side) => user.HasRight(AgeingReports.RightsItem(side), "view");

    public Task<IReadOnlyList<ReportFilterOption>> PartiesAsync(AgeingSide side, CancellationToken ct = default) => reports.PartiesAsync(side, ct);

    public async Task<AgeingReport> RunAsync(AgeingSide side, AgeingView view, int partyId, DateTime from, DateTime to, CancellationToken ct = default)
    {
        var bills = partyId > 0 ? await reports.BillsAsync(side, partyId, from, to, ct) : [];
        var result = AgeingReportBuilder.Build(side, view, bills, out var rowBills);
        return new AgeingReport { Side = side, View = view, From = from, To = to, PartyId = partyId, Result = result, RowBills = rowBills };
    }
}
