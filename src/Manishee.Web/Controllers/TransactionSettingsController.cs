using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Domain.TreeMasters;
using Manishee.Services.Settings;
using Microsoft.AspNetCore.Mvc;

namespace Manishee.Web.Controllers;

public sealed class TransactionSettingsViewModel
{
    public required IReadOnlyList<LookupItem> VoucherTypes { get; init; }
    public int VoucherType { get; init; }
    public TransactionSettingsEdit? Settings { get; init; }
    public TransactionSettingsLookups? Lookups { get; init; }

    /// <summary>Desktop nodes are connected: the settings cannot be updated now.</summary>
    public bool NodesWorking { get; init; }

    /// <summary>The tab to show after a save ("header" or "voucher").</summary>
    public string Tab { get; init; } = "header";
}

public sealed class TransactionComboValuesViewModel
{
    public required int VoucherType { get; init; }
    public required string VoucherName { get; init; }
    public required bool Body { get; init; }
    public required int Column { get; init; }
    public required string FieldName { get; init; }
    public required IReadOnlyList<ComboValueInput> Values { get; init; }
}

/// <summary>Admin › Transaction Settings (frm_salesinvoice_transactionsettings).</summary>
public sealed class TransactionSettingsController(ITransactionSettingsService service) : Controller
{
    private const int VoucherFormValueLimit = 8192;

    [HttpGet]
    public async Task<IActionResult> Index(int? type, string? tab, CancellationToken ct)
    {
        if (!service.CanView)
            return Forbid();
        if (type is not > 0)
            return await ViewAsync(0, null, tab, ct);
        var result = await service.GetAsync(type.Value, ct);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Index));
        }
        return await ViewAsync(type.Value, result.Value, tab, ct);
    }

    /// <summary>Header Custom Settings › Update.</summary>
    [HttpPost]
    public async Task<IActionResult> Header(int type, [Bind(Prefix = "Header")] TransactionHeaderInput input, CancellationToken ct)
    {
        if (!service.CanView)
            return Forbid();
        var result = await service.SaveHeaderAsync(type, input, ct);
        if (result.Succeeded)
        {
            TempData["Success"] = "Updated";
            return RedirectToAction(nameof(Index), new { type, tab = "header" });
        }
        return await FailedAsync(type, result, "Header", s => s.Header.Title = input.Title, input, null, ct);
    }

    /// <summary>
    /// Voucher Settings › Update. The tab posts ~13 values for each of the ~143 body columns plus the footer rows
    /// (≈1,900 values), over ASP.NET Core's default limit of 1,024 form values, which refused the post with 400.
    /// </summary>
    [HttpPost]
    [RequestFormLimits(ValueCountLimit = VoucherFormValueLimit)]
    public async Task<IActionResult> Voucher(int type, [Bind(Prefix = "Voucher")] TransactionVoucherInput input, CancellationToken ct)
    {
        if (!service.CanView)
            return Forbid();
        var result = await service.SaveVoucherAsync(type, input, ct);
        if (result.Succeeded)
        {
            TempData["Success"] = "Updated";
            return RedirectToAction(nameof(Index), new { type, tab = "voucher" });
        }
        return await FailedAsync(type, result, "Voucher", _ => { }, null, input, ct);
    }

    /// <summary>A Combobox field's values (frm_custommastervoucher): header custom field N, or body row N.</summary>
    [HttpGet]
    public async Task<IActionResult> Values(int type, bool body, int column, CancellationToken ct)
    {
        if (!service.CanView)
            return Forbid();
        var result = await service.ComboValuesAsync(type, body, column, ct);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Index), new { type });
        }
        var settings = (await service.GetAsync(type, ct)).Value!;
        var name = body ? settings.Voucher.Body.ElementAtOrDefault(column - 1)?.FieldName : settings.Header.Custom.ElementAtOrDefault(column - 1)?.Name;
        ViewData["Title"] = "Combobox Values";
        return View("Values", new TransactionComboValuesViewModel
        {
            VoucherType = type, VoucherName = (await service.VoucherTypesAsync(ct)).FirstOrDefault(v => v.Id == type)?.Name ?? type.ToString(),
            Body = body, Column = column, FieldName = string.IsNullOrWhiteSpace(name) ? $"fcustom{column}" : name, Values = result.Value!
        });
    }

    [HttpPost]
    public async Task<IActionResult> Values(int type, bool body, int column, [Bind(Prefix = "Values")] List<ComboValueInput> values, CancellationToken ct)
    {
        if (!service.CanView)
            return Forbid();
        var result = await service.SaveComboValuesAsync(type, body, column, values ?? [], ct);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded ? "Saved" : result.Error ?? "Not Saved";
        return RedirectToAction(nameof(Index), new { type, tab = body ? "voucher" : "header" });
    }

    /// <summary>A refused save: the screen again with what was posted and the messages.</summary>
    private async Task<IActionResult> FailedAsync(int type, Result result, string prefix, Action<TransactionSettingsEdit> keep,
        TransactionHeaderInput? header, TransactionVoucherInput? voucher, CancellationToken ct)
    {
        if (result.Status is ResultStatus.Forbidden or ResultStatus.NotFound)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Index), new { type });
        }
        foreach (var (key, message) in result.FieldErrors)
            ModelState.AddModelError(key.Length == 0 ? "" : $"{prefix}.{key}", message);
        if (result.Error is not null)
            ModelState.AddModelError("", result.Error);
        var current = (await service.GetAsync(type, ct)).Value!;
        // Show what was posted on the tab that was saved; the other tab as stored.
        var shown = new TransactionSettingsEdit
        {
            VoucherType = current.VoucherType, Kind = current.Kind, BodyFromDefaults = current.BodyFromDefaults,
            Header = header ?? current.Header,
            Voucher = voucher is null ? current.Voucher : Merge(current.Voucher, voucher)
        };
        keep(shown);
        return await ViewAsync(type, shown, prefix == "Header" ? "header" : "voucher", ct);
    }

    /// <summary>The posted voucher tab over the stored one (rows the post lacks stay as stored).</summary>
    private static TransactionVoucherInput Merge(TransactionVoucherInput stored, TransactionVoucherInput posted)
    {
        if (posted.Body.Count == 0) posted.Body = stored.Body;
        else
        {
            var names = posted.Body.Select(b => b.DbName).ToHashSet();
            posted.Body.AddRange(stored.Body.Where(b => !names.Contains(b.DbName)));
        }
        if (posted.Footer.Count < stored.Footer.Count) posted.Footer = stored.Footer;
        for (var i = 0; i < posted.Footer.Count; i++)
        {
            posted.Footer[i].DbName = stored.Footer[i].DbName;
            posted.Footer[i].Type = stored.Footer[i].Type;
        }
        return posted;
    }

    private async Task<IActionResult> ViewAsync(int type, TransactionSettingsEdit? settings, string? tab, CancellationToken ct)
    {
        ViewData["Title"] = "Transaction Settings";
        ViewData["WideLayout"] = true;
        // Opened for a voucher that is not in the licensed list (from the voucher, as frm_salinv does): list it too.
        var voucherTypes = await service.VoucherTypesAsync(ct);
        if (type > 0 && voucherTypes.All(v => v.Id != type) && Manishee.Domain.Vouchers.VoucherTypes.All.FirstOrDefault(t => t.Index == type) is { } extra)
            voucherTypes = [.. voucherTypes, new LookupItem(extra.Index, extra.Title)];
        return View("Index", new TransactionSettingsViewModel
        {
            VoucherTypes = voucherTypes, VoucherType = type, Settings = settings,
            Lookups = settings is null ? null : await service.LookupsAsync(ct),
            NodesWorking = settings is not null && await service.NodesWorkingAsync(ct),
            Tab = tab == "voucher" ? "voucher" : "header"
        });
    }
}
