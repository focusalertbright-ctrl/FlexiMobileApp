using Manishee.Data.Reports;
using Manishee.Domain.Common;
using Manishee.Domain.Reports;
using Manishee.Domain.Vouchers;
using Manishee.Services.Security;

namespace Manishee.Services.Reports;

/// <summary>A report view's settings as the screen shows them, with the columns that can be chosen.</summary>
public sealed class VoucherReportSettings
{
    public required VoucherDefinition Type { get; init; }
    public required VoucherReportSettingsInput Input { get; init; }
    public required IReadOnlyList<ReportSourceColumn> Columns { get; init; }
}

/// <summary>
/// The voucher report's "Setting" (frm_reportsetting_report.lbl_setting → frm_setting_reportform): the columns of each
/// view of a voucher type's report (fl_reportvchcolumn) and its Where / Group by / Order by (fl_reportconditionsetting).
/// </summary>
public interface IVoucherReportSettingsService
{
    /// <summary>The desktop shows "Setting" to the Administrator only; the report itself must be viewable too.</summary>
    bool CanEdit(VoucherDefinition type);

    Task<VoucherReportSettings> GetAsync(VoucherDefinition type, VoucherReportMode mode, CancellationToken ct = default);

    Task<Result> SaveAsync(VoucherDefinition type, VoucherReportSettingsInput input, CancellationToken ct = default);
}

public sealed class VoucherReportSettingsService(IVoucherReportRepository reports, IVoucherReportService reportService, ICurrentUser user)
    : IVoucherReportSettingsService
{
    public bool CanEdit(VoucherDefinition type) => user.UserId == UserAdminService.AdministratorId && reportService.CanView(type);

    private static VoucherReportMode Mode(VoucherDefinition type, VoucherReportMode mode) =>
        VoucherReportModes.For(type).Contains(mode) ? mode : VoucherReportMode.Voucher;

    public async Task<VoucherReportSettings> GetAsync(VoucherDefinition type, VoucherReportMode mode, CancellationToken ct = default)
    {
        mode = Mode(type, mode);
        return new VoucherReportSettings
        {
            Type = type,
            Input = await reports.SettingsAsync(type.Index, mode, ct),
            Columns = await reports.SourceColumnsAsync(type.Index, ct)
        };
    }

    public async Task<Result> SaveAsync(VoucherDefinition type, VoucherReportSettingsInput input, CancellationToken ct = default)
    {
        if (!CanEdit(type))
            return Result.Forbidden("Only the Administrator can change the report settings.");
        input.Mode = Mode(type, input.Mode);
        var (rows, errors) = VoucherReportSettingOptions.Check(input, await reports.SourceColumnsAsync(type.Index, ct));
        if (errors.Count > 0)
            return Result.Invalid(errors);
        await reports.SaveSettingsAsync(type.Index, input.Mode, rows, input.Where?.Trim() ?? "", input.GroupBy?.Trim() ?? "", input.OrderBy?.Trim() ?? "", ct);
        return Result.Ok();
    }
}
