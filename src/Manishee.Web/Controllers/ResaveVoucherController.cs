using Manishee.Data.Vouchers;
using Manishee.Domain.Common;
using Manishee.Domain.Vouchers;
using Manishee.Services.Vouchers;
using Manishee.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace Manishee.Web.Controllers;

public sealed class ResaveVoucherViewModel
{
    /// <summary>The voucher types to choose from: (type, caption from Transaction Settings).</summary>
    public required IReadOnlyList<(VoucherDefinition Type, string Caption)> Types { get; init; }
    public int VoucherType { get; init; }

    /// <summary>The chosen type's vouchers in the selected year, in register order.</summary>
    public IReadOnlyList<VoucherNumberItem> Vouchers { get; init; } = [];
}

/// <summary>
/// Resave › Resave Voucher (frm_choose_voucher, then frm_salinv with continrflg 1): choose the voucher type and the voucher
/// to start from; Resave saves it again and goes on with every voucher after it in the year (btn_next, then Re&amp;save, until
/// the last). Each one goes through the voucher's own save rules, without the stock check, and a suspended voucher stays
/// suspended. Needs "Resave Voucher,view" and the voucher type's edit right.
/// </summary>
public sealed class ResaveVoucherController(IVoucherViewService vouchers, IVoucherWriteService writer, IMenuAccessProvider menuAccess) : Controller
{
    public const string RightsItem = "Resave Voucher";

    /// <summary>Vouchers saved per request: the page sends the list in batches and shows progress between them.</summary>
    public const int BatchSize = 10;

    /// <summary>frm_choose_voucher LoadVoucherType: the licensed voucher types the user may open and edit, by name.</summary>
    private async Task<IReadOnlyList<(VoucherDefinition Type, string Caption)>?> TypesAsync(CancellationToken ct)
    {
        var menu = await menuAccess.GetAsync(ct);
        if (!menu.Shows(RightsItem))
            return null;
        return VoucherTypes.All
            .Where(t => menu.Shows(t.RightsItem) && writer.Rights(t).Edit)
            .Select(t => (t, menu.Caption(t)))
            .OrderBy(t => t.Item2, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? type, CancellationToken ct)
    {
        if (await TypesAsync(ct) is not { } types)
            return Forbid();
        var chosen = types.FirstOrDefault(t => t.Type.Index == type).Type;
        ViewData["Title"] = "Resave Voucher";
        return View(new ResaveVoucherViewModel
        {
            Types = types,
            VoucherType = chosen?.Index ?? 0,
            Vouchers = chosen is null ? [] : await vouchers.NumbersAsync(chosen, ct)
        });
    }

    /// <summary>Resaves the given vouchers of the type in order; one result per voucher (a failure does not stop the rest).</summary>
    [HttpPost]
    public async Task<IActionResult> Run(int type, [FromForm] int[] ids, CancellationToken ct)
    {
        if (await TypesAsync(ct) is not { } types)
            return Forbid();
        var chosen = types.FirstOrDefault(t => t.Type.Index == type).Type;
        if (chosen is null)
            return BadRequest("Select a voucher type.");
        if (ids.Length is 0 or > BatchSize)
            return BadRequest($"Send 1 to {BatchSize} vouchers at a time.");

        var results = new List<object>();
        foreach (var id in ids)
        {
            Result<VoucherSaveResult> result;
            try
            {
                result = await writer.ResaveAsync(chosen, id, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // One voucher the database refuses is reported; the rest still go.
                results.Add(new { id, ok = false, number = (string?)null, message = (string?)$"Could not be saved: {ex.Message}" });
                continue;
            }
            results.Add(result.Succeeded
                ? new { id, ok = true, number = result.Value!.Number, message = (string?)null }
                : new { id, ok = false, number = (string?)null, message = Message(result) });
        }
        return Json(results);
    }

    private static string Message(Result<VoucherSaveResult> result)
    {
        var errors = result.FieldErrors.Select(e => e.Value).Prepend(result.Error).OfType<string>().Distinct().ToList();
        return errors.Count > 0 ? string.Join(" ", errors) : "Could not be saved.";
    }
}
