using System.Globalization;
using Manishee.Domain.Masters;
using Manishee.Domain.Security;
using Manishee.Services.Masters;

namespace Manishee.Web.Controllers;

/// <summary>Web replacement for frm_currencymaster (currency photo not editable on the web yet).</summary>
public sealed class CurrencyController(ICurrencyService service)
    : MasterCrudController<CurrencyMaster, CurrencyInput>(service)
{
    protected override string RightsModule => Modules.CurrencyMaster;
    protected override string Title => "Currency Master";
    protected override string Module => "Currency";
    protected override string DetailHeader => "Conversion Rate";
    protected override bool ShowStatus => false;

    protected override CurrencyInput ToInput(CurrencyMaster entity) => CurrencyInput.From(entity);

    protected override Task<IReadOnlyList<(string Label, string Value)>> DeleteDetailsAsync(CurrencyMaster c, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<(string, string)>>(
        [
            ("Code", c.Code),
            ("Symbol", c.Symbol),
            ("AccDecimal", c.AccDecimal.ToString(CultureInfo.InvariantCulture)),
            ("Conversion Rate", c.ConversionRate.ToString(CultureInfo.InvariantCulture))
        ]);
}
