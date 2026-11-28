using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Services.Settings;
using Microsoft.AspNetCore.Mvc;

namespace Manishee.Web.Controllers;

public sealed class FinancialYearSettingViewModel
{
    public required FinancialYearSettingInput Input { get; init; }
    public required IReadOnlyList<LookupItem> VoucherTypes { get; init; }
    public required IReadOnlyList<LookupItem> Years { get; init; }
}

/// <summary>Admin › FinancialYear Setting (frm_fsetting): a voucher type's numbering for a financial year.</summary>
public sealed class FinancialYearSettingController(IFinancialYearSettingService service, Manishee.Services.Vouchers.IVoucherViewService vouchers) : Controller
{
    /// <summary>Choosing the voucher name and year loads their numbering (LoadingMethod on leaving either box).</summary>
    [HttpGet]
    public async Task<IActionResult> Index(int? type, int? year, CancellationToken ct)
    {
        if (!service.CanView)
            return Forbid();
        var years = await service.FinancialYearsAsync(ct);
        // No year chosen: the year logged into (the desktop selects id 1).
        var (_, current) = await vouchers.YearsAsync(ct);
        var yearId = year ?? (years.Any(y => y.Id == current) ? current : years.FirstOrDefault()?.Id ?? 0);
        return await ViewAsync(await service.LoadAsync(type ?? 0, yearId, ct), years, ct);
    }

    [HttpPost]
    public async Task<IActionResult> Index([Bind(Prefix = "Input")] FinancialYearSettingInput input, CancellationToken ct)
    {
        if (!service.CanView)
            return Forbid();
        var result = await service.SaveAsync(input, ct);
        if (result.Succeeded)
        {
            TempData["Success"] = input.Id > 0 ? "Updated Sucessfully" : "Saved Sucessfully";
            return RedirectToAction(nameof(Index), new { type = input.VoucherType, year = input.YearId });
        }
        foreach (var (key, message) in result.FieldErrors)
            ModelState.AddModelError("Input." + key, message);
        if (result.Error is not null)
            ModelState.AddModelError("", result.Error);
        // Keep what was typed; the cost center names come back from the database.
        var names = (await service.LoadAsync(input.VoucherType, input.YearId, ct)).CostCenters.ToDictionary(c => c.CostCenterId, c => c.CostCenter);
        foreach (var c in input.CostCenters)
            c.CostCenter = names.GetValueOrDefault(c.CostCenterId, c.CostCenter);
        return await ViewAsync(input, await service.FinancialYearsAsync(ct), ct);
    }

    private async Task<IActionResult> ViewAsync(FinancialYearSettingInput input, IReadOnlyList<LookupItem> years, CancellationToken ct)
    {
        ViewData["Title"] = "FinancialYear Setting";
        return View(new FinancialYearSettingViewModel { Input = input, VoucherTypes = await service.VoucherTypesAsync(ct), Years = years });
    }
}
