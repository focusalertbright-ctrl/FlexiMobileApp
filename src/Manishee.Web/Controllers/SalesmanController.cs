using Manishee.Data.Common;
using Manishee.Domain.Masters;
using Manishee.Domain.Security;
using Manishee.Services.Masters;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Manishee.Web.Controllers;

/// <summary>Web replacement for frm_salesman (frm_sales_man.cs).</summary>
public sealed class SalesmanController(ISalesmanService service, ILookupRepository lookups)
    : MasterCrudController<SalesmanMaster, SalesmanInput>(service)
{
    protected override string RightsModule => Modules.SalesmanMaster;
    protected override string Title => "Sales Man Master";
    protected override string Module => "Sales Man";
    protected override string DetailHeader => "Mobile";
    protected override bool ShowStatus => false;

    protected override SalesmanInput ToInput(SalesmanMaster entity) => SalesmanInput.From(entity);

    protected override async Task PrepareFormAsync(CancellationToken ct)
    {
        ViewData["Areas"] = Select(await lookups.AreasAsync(ct));
        ViewData["Cities"] = Select(await lookups.CitiesAsync(ct));
        ViewData["States"] = Select(await lookups.StatesAsync(ct));
        ViewData["Countries"] = Select(await lookups.CountriesAsync(ct));
    }

    protected override async Task<IReadOnlyList<(string Label, string Value)>> DeleteDetailsAsync(SalesmanMaster s, CancellationToken ct) =>
    [
        ("Code", s.Code),
        ("Mobile", s.Mobile),
        ("Email", s.Email),
        ("Area", NameOf(await lookups.AreasAsync(ct), s.AreaId)),
        ("City", NameOf(await lookups.CitiesAsync(ct), s.CityId))
    ];

    private static SelectList Select(IReadOnlyList<LookupItem> items) =>
        new(items, nameof(LookupItem.Id), nameof(LookupItem.Name));
}
