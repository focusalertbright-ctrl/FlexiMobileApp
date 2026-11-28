using Manishee.Data.Masters;
using Manishee.Domain.Masters;
using Manishee.Domain.Security;
using Manishee.Services.Security;

namespace Manishee.Services.Masters;

public interface IUnitService : IMasterService<UnitMaster, UnitInput>;

/// <summary>Business rules extracted from frm_unitsmaster.cs.</summary>
public sealed class UnitService(IUnitRepository repository, ICurrentUser user, TimeProvider clock)
    : MasterServiceBase<UnitMaster, UnitInput>(repository, user, clock), IUnitService
{
    protected override string Module => "Unit";
    protected override string RightsModule => Modules.UnitMaster;

    protected override UnitMaster ToEntity(UnitInput input, UnitMaster? existing) => input.ToEntity(existing);
}
