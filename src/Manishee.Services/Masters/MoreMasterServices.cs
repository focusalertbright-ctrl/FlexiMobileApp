using Manishee.Data.Common;
using Manishee.Data.Masters;
using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Domain.Security;
using Manishee.Services.Security;

namespace Manishee.Services.Masters;

public interface IAreaService : IMasterService<AreaMaster, AreaInput>;

/// <summary>Business rules extracted from frm_area.cs.</summary>
public sealed class AreaService(IAreaRepository repository, ICurrentUser user, TimeProvider clock)
    : MasterServiceBase<AreaMaster, AreaInput>(repository, user, clock), IAreaService
{
    protected override string Module => "Area";
    protected override string RightsModule => Modules.AreaMaster;

    protected override AreaMaster ToEntity(AreaInput input, AreaMaster? existing) => input.ToEntity(existing);
}

public interface ICurrencyService : IMasterService<CurrencyMaster, CurrencyInput>;

/// <summary>Business rules extracted from frm_currencymaster.cs.</summary>
public sealed class CurrencyService(ICurrencyRepository repository, ICurrentUser user, TimeProvider clock)
    : MasterServiceBase<CurrencyMaster, CurrencyInput>(repository, user, clock), ICurrencyService
{
    protected override string Module => "Currency";
    protected override string RightsModule => Modules.CurrencyMaster;

    protected override CurrencyMaster ToEntity(CurrencyInput input, CurrencyMaster? existing) => input.ToEntity(existing);
}

public interface ISalesmanService : IMasterService<SalesmanMaster, SalesmanInput>;

/// <summary>
/// Business rules extracted from frm_salesman (frm_sales_man.cs). The desktop only saves when a
/// code is entered (its whole save block sits inside "if code != ''"); here code is optional as intended.
/// </summary>
public sealed class SalesmanService(ISalesmanRepository repository, ILookupRepository lookups, ICurrentUser user, TimeProvider clock)
    : MasterServiceBase<SalesmanMaster, SalesmanInput>(repository, user, clock), ISalesmanService
{
    protected override string Module => "Sales Man";
    protected override string RightsModule => Modules.SalesmanMaster;

    protected override SalesmanMaster ToEntity(SalesmanInput input, SalesmanMaster? existing) =>
        input.ToEntity(existing, Now.Date);

    /// <summary>Area/city/state/country are optional (desktop checks are commented out), but must exist when chosen.</summary>
    protected override async Task<Result?> ValidateMoreAsync(SalesmanMaster s, CancellationToken ct)
    {
        if (s.AreaId != 0 && !(await lookups.AreasAsync(ct)).Any(x => x.Id == s.AreaId))
            return Result.Invalid(nameof(SalesmanInput.AreaId), "Select Area");
        if (s.CityId != 0 && !(await lookups.CitiesAsync(ct)).Any(x => x.Id == s.CityId))
            return Result.Invalid(nameof(SalesmanInput.CityId), "Select City");
        if (s.StateId != 0 && !(await lookups.StatesAsync(ct)).Any(x => x.Id == s.StateId))
            return Result.Invalid(nameof(SalesmanInput.StateId), "Select State");
        if (s.CountryId != 0 && !(await lookups.CountriesAsync(ct)).Any(x => x.Id == s.CountryId))
            return Result.Invalid(nameof(SalesmanInput.CountryId), "Select Country");
        return null;
    }
}

public interface ITaxService : IMasterService<TaxMaster, TaxInput>;

/// <summary>Business rules extracted from frm_taxmaster.cs.</summary>
public sealed class TaxService(ITaxRepository repository, ICurrentUser user, TimeProvider clock)
    : MasterServiceBase<TaxMaster, TaxInput>(repository, user, clock), ITaxService
{
    protected override string Module => "Tax";
    protected override string RightsModule => Modules.TaxMaster;

    protected override TaxMaster ToEntity(TaxInput input, TaxMaster? existing) => input.ToEntity(existing);

    /// <summary>Taxable and RCM taxes need CGST, SGST and IGST (desktop: "Please enter cgst" ...).</summary>
    protected override Task<Result?> ValidateMoreAsync(TaxMaster tax, CancellationToken ct)
    {
        Result? result = null;
        if (TaxTypes.RequiresGst(tax.TaxType))
        {
            if (tax.Cgst == 0) result = Result.Invalid(nameof(TaxInput.Cgst), "Please enter cgst");
            else if (tax.Sgst == 0) result = Result.Invalid(nameof(TaxInput.Sgst), "Please enter sgst");
            else if (tax.Igst == 0) result = Result.Invalid(nameof(TaxInput.Igst), "Please enter igst");
        }
        return Task.FromResult(result);
    }
}
