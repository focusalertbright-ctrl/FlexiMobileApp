using System.Text.Json;
using Manishee.Data.Printing;
using Manishee.Domain.Masters;
using Manishee.Services.Settings;
using Microsoft.AspNetCore.Mvc;

namespace Manishee.Web.Controllers;

public sealed class PrintSettingsViewModel
{
    public required IReadOnlyList<LookupItem> VoucherTypes { get; init; }
    public required IReadOnlyList<string> FileNames { get; init; }

    /// <summary>Null until a voucher type and a name are chosen (the desktop loads on leaving the name box).</summary>
    public PrintDesignState? State { get; init; }
    public int VoucherType { get; init; }
    public string FileName { get; init; } = "";
}

/// <summary>The three grids as the page posts them back.</summary>
public sealed class PrintDesignGrids
{
    public PrintDesignGrid Body { get; set; } = new();
    public PrintDesignGrid Footer { get; set; } = new();
    public PrintDesignGrid Custom { get; set; } = new();
}

/// <summary>
/// Admin › Print Settings (frm_reportsettings): choose the voucher type and a layout name (an existing design or a new
/// name), set the options and grids, Save. The layout is built from the voucher type's "Default" layout, as the desktop does.
/// </summary>
public sealed class PrintSettingsController(IPrintDesignService service) : Controller
{
    private const int MaxForm = 32 * 1024 * 1024;

    [HttpGet]
    public async Task<IActionResult> Index(int? type, string? file, CancellationToken ct)
    {
        if (!service.CanView)
            return Forbid();
        var voucherType = type ?? 0;
        var name = file?.Trim() ?? "";
        var state = voucherType > 0 && name.Length > 0 ? service.Load(voucherType, name) : null;
        return await ShowAsync(voucherType, name, state, ct);
    }

    [HttpPost]
    [RequestSizeLimit(MaxForm)]
    [RequestFormLimits(ValueLengthLimit = MaxForm)]
    public async Task<IActionResult> Index([Bind(Prefix = "State")] PrintDesignState state, string? grids, CancellationToken ct)
    {
        if (!service.CanView)
            return Forbid();
        try
        {
            var g = JsonSerializer.Deserialize<PrintDesignGrids>(grids ?? "{}") ?? new PrintDesignGrids();
            state.Body = g.Body;
            state.Footer = g.Footer;
            state.Custom = g.Custom;
        }
        catch (JsonException)
        {
            return BadRequest();
        }
        state.FileName = state.FileName?.Trim() ?? "";
        state.HeadingText ??= "";
        state.DocName ??= "";
        state.DocFormula ??= "";
        var result = service.Save(state);
        if (result.Saved)
        {
            TempData["Success"] = result.Message;
            // The saved name is stored without dots (String.Concat(filename.Split('.'))).
            return RedirectToAction(nameof(Index), new { type = state.VoucherType, file = string.Concat(state.FileName.Split('.')) });
        }
        ModelState.AddModelError("", result.Message);
        return await ShowAsync(state.VoucherType, state.FileName, state, ct);
    }

    private async Task<IActionResult> ShowAsync(int type, string file, PrintDesignState? state, CancellationToken ct)
    {
        ViewData["Title"] = "Print Settings";
        ViewData["Compact"] = true;
        return View(new PrintSettingsViewModel
        {
            VoucherTypes = await service.VoucherTypesAsync(ct), FileNames = await service.FileNamesAsync(type, ct),
            State = state, VoucherType = type, FileName = file
        });
    }
}
