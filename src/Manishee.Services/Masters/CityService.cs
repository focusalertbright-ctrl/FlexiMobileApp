using Manishee.Data.Common;
using Manishee.Data.Masters;
using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Domain.Security;
using Manishee.Services.Security;

namespace Manishee.Services.Masters;

public interface ICityService : IMasterService<CityMaster, CityInput>;

/// <summary>Business rules extracted from frm_city.cs.</summary>
public sealed class CityService(ICityRepository repository, ILookupRepository lookups, ICurrentUser user, TimeProvider clock)
    : MasterServiceBase<CityMaster, CityInput>(repository, user, clock), ICityService
{
    protected override string Module => "City";
    protected override string RightsModule => Modules.CityMaster;

    protected override CityMaster ToEntity(CityInput input, CityMaster? existing) => input.ToEntity(existing);

    /// <summary>The desktop limits state/country to its dropdowns; a posted form can send any id.</summary>
    protected override async Task<Result?> ValidateMoreAsync(CityMaster city, CancellationToken ct)
    {
        if (!(await lookups.StatesAsync(ct)).Any(s => s.Id == city.StateId))
            return Result.Invalid(nameof(CityInput.StateId), "Select State");
        if (!(await lookups.CountriesAsync(ct)).Any(c => c.Id == city.CountryId))
            return Result.Invalid(nameof(CityInput.CountryId), "Select Country");
        return null;
    }
}
