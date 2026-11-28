using System.Text.RegularExpressions;
using Manishee.Data.Settings;
using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Services.Licensing;
using Manishee.Services.Security;

namespace Manishee.Services.Settings;

/// <summary>The voucher types the Admin settings screens offer (ICommonFunctions.LoadVoucherType).</summary>
public interface IVoucherTypeChoices
{
    Task<IReadOnlyList<LookupItem>> ListAsync(CancellationToken ct = default);
}

/// <summary>
/// The licensed modules decide the menu positions (1, or 1 and 2) and version 1.1 its voucher ranges, as the desktop's
/// frm_main.modulesw and lbl_versioncontrol do. Without a license the desktop's list comes out empty; here it falls back to
/// both positions.
/// </summary>
public sealed class VoucherTypeChoices(IFinancialYearSettingRepository repository, ILicenseService licenses) : IVoucherTypeChoices
{
    public async Task<IReadOnlyList<LookupItem>> ListAsync(CancellationToken ct = default)
    {
        var modules = 2;
        var version11 = true;
        try
        {
            var status = await licenses.StatusAsync(ct);
            if (status.License is { Modules: 1 or 2 } license)
                modules = license.Modules;
            var version = licenses.About().Version;
            version11 = version is "Version" or "Version 1.1";
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            // The license store unreadable: the defaults above.
        }
        return await repository.VoucherTypesAsync(modules, version11, ct);
    }
}

/// <summary>What the screen shows for a voucher type and year.</summary>
public sealed class FinancialYearSettingInput
{
    public int VoucherType { get; set; }
    public int YearId { get; set; }

    /// <summary>The stored row (txt_mid); 0 when none is saved yet.</summary>
    public int Id { get; set; }
    public string? VoucherNo { get; set; }
    public string? Prefix { get; set; }
    public string? Suffix { get; set; }

    /// <summary>com_billadtmt index: -1 none, 0 Manual, 1 selection.</summary>
    public int BillwiseAdjustment { get; set; } = -1;

    /// <summary>chk_costcenter: each cost center numbers this voucher on its own.</summary>
    public bool CostCenterNumbering { get; set; }
    public List<CostCenterNumberingInput> CostCenters { get; set; } = [];
}

public sealed class CostCenterNumberingInput
{
    public int CostCenterId { get; set; }
    public string? CostCenter { get; set; }
    public string? VoucherNo { get; set; }
    public string? Prefix { get; set; }
    public string? Suffix { get; set; }
    public int BillwiseAdjustment { get; set; } = -1;
}

public interface IFinancialYearSettingService
{
    /// <summary>The Admin menu right "FinancialYear Setting,view".</summary>
    bool CanView { get; }

    Task<IReadOnlyList<LookupItem>> VoucherTypesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LookupItem>> FinancialYearsAsync(CancellationToken ct = default);

    /// <summary>LoadingMethod: the saved numbering of the voucher type and year (empty when none), with the cost centers'.</summary>
    Task<FinancialYearSettingInput> LoadAsync(int voucherType, int yearId, CancellationToken ct = default);

    Task<Result<int>> SaveAsync(FinancialYearSettingInput input, CancellationToken ct = default);
}

/// <summary>
/// frm_fsetting: a voucher type's starting number, prefix, suffix and bill-wise adjustment for a financial year
/// (fl_financialyearsetting), and optionally per cost center (fl_financialyearsetting1). Spaces are removed from the
/// number, prefix and suffix, as the desktop does since 2023.
/// </summary>
public sealed partial class FinancialYearSettingService(IFinancialYearSettingRepository repository, IVoucherTypeChoices voucherTypes, ICurrentUser user)
    : IFinancialYearSettingService
{
    public const string RightsItem = "FinancialYear Setting";
    public static readonly IReadOnlyList<string> Adjustments = ["Manual", "selection"];

    public bool CanView => user.HasRight(RightsItem, "view");

    public Task<IReadOnlyList<LookupItem>> VoucherTypesAsync(CancellationToken ct = default) => voucherTypes.ListAsync(ct);

    public Task<IReadOnlyList<LookupItem>> FinancialYearsAsync(CancellationToken ct = default) => repository.FinancialYearsAsync(ct);

    public async Task<FinancialYearSettingInput> LoadAsync(int voucherType, int yearId, CancellationToken ct = default)
    {
        var input = new FinancialYearSettingInput { VoucherType = voucherType, YearId = yearId };
        if (voucherType <= 0 || yearId <= 0)
            return input;
        if (await repository.GetAsync(voucherType, yearId, ct) is { } row)
        {
            input.Id = row.Id;
            input.VoucherNo = row.VoucherNo;
            input.Prefix = row.Prefix;
            input.Suffix = row.Suffix;
            input.BillwiseAdjustment = row.BillwiseAdjustment is 0 or 1 ? row.BillwiseAdjustment : -1;
        }
        var (rows, enabled) = await repository.CostCentersAsync(voucherType, yearId, ct);
        input.CostCenterNumbering = enabled;
        input.CostCenters = rows.Select(r => new CostCenterNumberingInput
        {
            CostCenterId = r.CostCenterId, CostCenter = r.CostCenter, VoucherNo = r.VoucherNo, Prefix = r.Prefix, Suffix = r.Suffix,
            BillwiseAdjustment = r.BillwiseAdjustment is 0 or 1 ? r.BillwiseAdjustment : -1
        }).ToList();
        return input;
    }

    public async Task<Result<int>> SaveAsync(FinancialYearSettingInput input, CancellationToken ct = default)
    {
        if (!CanView)
            return Result<int>.From(Result.Forbidden("You dont have rights to change the FinancialYear Setting"));
        if ((await voucherTypes.ListAsync(ct)).All(v => v.Id != input.VoucherType))
            return Result<int>.From(Result.Invalid(nameof(input.VoucherType), "Select Voucher Name"));
        if ((await repository.FinancialYearsAsync(ct)).All(y => y.Id != input.YearId))
            return Result<int>.From(Result.Invalid(nameof(input.YearId), "Select Financial Year"));

        var errors = new Dictionary<string, string>();
        string Clean(string? s, string field, int max)
        {
            var v = NoSpace().Replace(s ?? "", "");
            if (v.Length > max) errors[field] = $"Up to {max} characters.";
            return v;
        }
        var vno = Clean(input.VoucherNo, nameof(input.VoucherNo), 100);
        var prefix = Clean(input.Prefix, nameof(input.Prefix), 10);
        var suffix = Clean(input.Suffix, nameof(input.Suffix), 10);
        // The stored row of this voucher type and year (the id on the form is not trusted).
        var stored = await repository.GetAsync(input.VoucherType, input.YearId, ct);
        var known = (await repository.CostCentersAsync(input.VoucherType, input.YearId, ct)).Rows.Select(r => r.CostCenterId).ToHashSet();
        var costCenters = new List<CostCenterNumbering>();
        for (var i = 0; i < input.CostCenters.Count; i++)
        {
            var c = input.CostCenters[i];
            if (!known.Contains(c.CostCenterId)) continue;
            costCenters.Add(new CostCenterNumbering(c.CostCenterId, "",
                Clean(c.VoucherNo, $"CostCenters[{i}].VoucherNo", 100), Clean(c.Prefix, $"CostCenters[{i}].Prefix", 10),
                Clean(c.Suffix, $"CostCenters[{i}].Suffix", 10), c.BillwiseAdjustment is 0 or 1 ? c.BillwiseAdjustment : 0));
        }
        if (errors.Count > 0)
            return Result<int>.From(Result.Invalid(errors));

        var id = await repository.SaveAsync(input.VoucherType, input.YearId,
            new FinancialYearSettingRow(stored?.Id ?? 0, vno, prefix, suffix, input.BillwiseAdjustment is 0 or 1 ? input.BillwiseAdjustment : -1),
            input.CostCenterNumbering, costCenters, ct);
        return id > 0 ? Result<int>.Ok(id) : Result<int>.From(Result.Conflict("Save Failed"));
    }

    [GeneratedRegex(@"\s")]
    private static partial Regex NoSpace();
}
