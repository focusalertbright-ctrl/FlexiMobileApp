using Manishee.Data.Common;
using Manishee.Domain.Masters;
using Manishee.Domain.Security;
using Manishee.Services.Masters;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Manishee.Web.Controllers;

/// <summary>Web replacement for frm_city.</summary>
public sealed class CityController(ICityService service, ILookupRepository lookups)
    : MasterCrudController<CityMaster, CityInput>(service)
{
    /// <summary>frm_city.loaddefault selects country 1 for a new city.</summary>
    private const int DefaultCountryId = 1;

    protected override string RightsModule => Modules.CityMaster;
    protected override string Title => "City Master";
    protected override string Module => "City";
    protected override string DetailHeader => "State";

    protected override CityInput ToInput(CityMaster entity) => CityInput.From(entity);
    protected override CityInput NewInput() => new() { CountryId = DefaultCountryId };

    protected override async Task PrepareFormAsync(CancellationToken ct)
    {
        ViewData["States"] = new SelectList(await lookups.StatesAsync(ct), nameof(LookupItem.Id), nameof(LookupItem.Name));
        ViewData["Countries"] = new SelectList(await lookups.CountriesAsync(ct), nameof(LookupItem.Id), nameof(LookupItem.Name));
    }

    protected override async Task<IReadOnlyList<(string Label, string Value)>> DeleteDetailsAsync(CityMaster city, CancellationToken ct) =>
    [
        ("City Code", city.Code),
        ("State", NameOf(await lookups.StatesAsync(ct), city.StateId)),
        ("Status", ActiveText(city.IsActive))
    ];
}
