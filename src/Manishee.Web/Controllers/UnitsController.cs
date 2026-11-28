using Manishee.Domain.Masters;
using Manishee.Domain.Security;
using Manishee.Services.Masters;

namespace Manishee.Web.Controllers;

/// <summary>Web replacement for frm_unitsmaster.</summary>
public sealed class UnitsController(IUnitService service)
    : MasterCrudController<UnitMaster, UnitInput>(service)
{
    protected override string RightsModule => Modules.UnitMaster;
    protected override string Title => "Units Master";
    protected override string Module => "Unit";
    protected override string DetailHeader => "Decimal Points";

    protected override UnitInput ToInput(UnitMaster entity) => UnitInput.From(entity);

    protected override Task<IReadOnlyList<(string Label, string Value)>> DeleteDetailsAsync(UnitMaster unit, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<(string, string)>>(
        [
            ("Code", unit.Code),
            ("Decimal Points", unit.DecimalPoints.ToString()),
            ("Status", ActiveText(unit.IsActive))
        ]);
}
