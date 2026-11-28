using Manishee.Domain.Masters;
using Manishee.Domain.Security;
using Manishee.Services.Masters;

namespace Manishee.Web.Controllers;

/// <summary>Web replacement for frm_area.</summary>
public sealed class AreaController(IAreaService service)
    : MasterCrudController<AreaMaster, AreaInput>(service)
{
    protected override string RightsModule => Modules.AreaMaster;
    protected override string Title => "Area Master";
    protected override string Module => "Area";
    protected override string DetailHeader => "Pin";

    protected override AreaInput ToInput(AreaMaster entity) => AreaInput.From(entity);

    protected override Task<IReadOnlyList<(string Label, string Value)>> DeleteDetailsAsync(AreaMaster area, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<(string, string)>>(
        [
            ("Code", area.Code),
            ("Print Name", area.PrintName),
            ("Address", area.Address),
            ("Pin", area.Pin),
            ("Status", ActiveText(area.IsActive))
        ]);
}
