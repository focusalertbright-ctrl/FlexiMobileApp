using System.Globalization;
using Manishee.Domain.Masters;
using Manishee.Domain.Security;
using Manishee.Services.Masters;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Manishee.Web.Controllers;

/// <summary>Web replacement for frm_taxmaster.</summary>
public sealed class TaxController(ITaxService service)
    : MasterCrudController<TaxMaster, TaxInput>(service)
{
    protected override string RightsModule => Modules.TaxMaster;
    protected override string Title => "Tax Master";
    protected override string Module => "Tax";
    protected override string DetailHeader => "Type · CGST / SGST / IGST";

    protected override TaxInput ToInput(TaxMaster entity) => TaxInput.From(entity);

    protected override Task PrepareFormAsync(CancellationToken ct)
    {
        ViewData["TaxTypes"] = new SelectList(TaxTypes.Names.Select((name, index) => new { Id = index, Name = name }), "Id", "Name");
        return Task.CompletedTask;
    }

    protected override Task<IReadOnlyList<(string Label, string Value)>> DeleteDetailsAsync(TaxMaster tax, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<(string, string)>>(
        [
            ("Code", tax.Code),
            ("Print Description", tax.PrintName),
            ("Tax Type", TaxTypes.NameOf(tax.TaxType)),
            ("CGST / SGST / IGST", string.Join(" / ", new[] { tax.Cgst, tax.Sgst, tax.Igst }.Select(v => v.ToString(CultureInfo.InvariantCulture)))),
            ("Cess", tax.Cess.ToString(CultureInfo.InvariantCulture)),
            ("Status", ActiveText(tax.IsActive))
        ]);
}
