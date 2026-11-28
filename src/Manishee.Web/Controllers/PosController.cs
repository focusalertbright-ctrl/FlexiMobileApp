using Manishee.Data.Common;
using Manishee.Services.Security;
using Microsoft.AspNetCore.Mvc;

namespace Manishee.Web.Controllers;

/// <summary>The point of sale screen's lists filled on the server (the item and customer lists load when needed).</summary>
public sealed class PosViewModel
{
    /// <summary>The Sales Man Master, for the Sales Man box.</summary>
    public required IReadOnlyList<Manishee.Domain.Masters.LookupItem> Salesmen { get; init; }

    /// <summary>Master Settings › Search by Name / Code (the customer box shows "Code (Name)" when accounts go by code).</summary>
    public required Manishee.Domain.Masters.MasterSearchModes SearchModes { get; init; }
}

/// <summary>
/// Point of sale (desktop Sales › Pos → frm_pos, voucher type 4101). The screen's layout and the item lookup so far;
/// nothing is calculated or saved yet.
/// </summary>
[Route("Pos")]
public sealed class PosController(ICurrentUser user, ILookupRepository lookups) : Controller
{
    private bool CanView => user.HasRight("Pos", "view");

    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        if (!CanView)
            return Forbid();
        ViewData["Title"] = "Point of Sale";
        ViewData["FullScreen"] = true;
        return View(new PosViewModel { Salesmen = await lookups.SalesmenAsync(ct), SearchModes = await lookups.SearchModesAsync(ct) });
    }

    /// <summary>
    /// "Item Search By" List: every item (fl_productmaster) for the Item dropdown — its name, and the text shown in the
    /// list ("Code (Name)" in code order when Product Master searches by code).
    /// </summary>
    [HttpGet("Items")]
    public async Task<IActionResult> Items(CancellationToken ct) =>
        CanView ? Json((await lookups.ProductsAsync(ct)).Select(p => new { id = p.Id, name = p.Name, text = p.Text })) : Forbid();

    /// <summary>"Item Search By" Text: the item named exactly as typed (Enter), or 404 when there is none.</summary>
    [HttpGet("Item")]
    public async Task<IActionResult> Item(string? name, CancellationToken ct)
    {
        if (!CanView)
            return Forbid();
        return await lookups.ProductByNameAsync(name ?? "", ct) is { } p ? Json(new { id = p.Id, name = p.Name }) : NotFound();
    }

    /// <summary>The customer search: every account with its code and mobile.</summary>
    [HttpGet("Customers")]
    public async Task<IActionResult> Customers(CancellationToken ct) =>
        CanView ? Json((await lookups.CustomersAsync(ct)).Select(c => new { id = c.Id, name = c.Name, code = c.Code, mobile = c.Mobile })) : Forbid();

    /// <summary>Barcode typed or scanned (Enter): the item with that barcode, or 404.</summary>
    [HttpGet("ItemByBarcode")]
    public async Task<IActionResult> ItemByBarcode(string? code, CancellationToken ct)
    {
        if (!CanView)
            return Forbid();
        return await lookups.ProductByBarcodeAsync(code ?? "", ct) is { } p ? Json(new { id = p.Id, name = p.Name }) : NotFound();
    }

    /// <summary>
    /// What the item line needs once an item is chosen: its units with the sales unit to select (Product Master), and
    /// its MRP — from Product Master › Rates on the bill date (today when no date is given): the Selling Rate for a retail
    /// price, Rate1 for a wholesale price (<paramref name="price"/> "Wholesale") — and the sales tax of that rate row with
    /// its percentages (null when it has none).
    /// </summary>
    [HttpGet("ItemInfo")]
    public async Task<IActionResult> ItemInfo(int item, DateTime? date, string? price, CancellationToken ct)
    {
        if (!CanView)
            return Forbid();
        var (units, sales) = await lookups.ProductUnitsAsync(item, ct);
        var day = date ?? DateTime.Today;
        var wholesale = string.Equals(price, "Wholesale", StringComparison.OrdinalIgnoreCase);
        var mrp = await lookups.ProductSellingRateAsync(item, day, wholesale, ct);
        var tax = await lookups.ProductSalesTaxAsync(item, day, ct);
        return Json(new
        {
            units = units.Select(u => new { id = u.Id, name = u.Name }), salesUnit = sales, mrp,
            tax = tax is null ? null : new { id = tax.Id, name = tax.Name, cgst = tax.Cgst, sgst = tax.Sgst, igst = tax.Igst, cess = tax.Cess }
        });
    }
}
