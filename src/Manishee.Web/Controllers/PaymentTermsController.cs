using Manishee.Domain.Masters;
using Manishee.Domain.Security;
using Manishee.Services.Masters;

namespace Manishee.Web.Controllers;

/// <summary>Web replacement for frm_paymentterms.</summary>
public sealed class PaymentTermsController(IPaymentTermService service)
    : MasterCrudController<PaymentTerm, PaymentTermInput>(service)
{
    protected override string RightsModule => Modules.PaymentTerms;
    protected override string Title => "Payment Terms";
    protected override string Module => "Payment Term";
    protected override string DetailHeader => "Credit Days";

    protected override PaymentTermInput ToInput(PaymentTerm entity) => PaymentTermInput.From(entity);

    protected override Task<IReadOnlyList<(string Label, string Value)>> DeleteDetailsAsync(PaymentTerm term, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<(string, string)>>(
        [
            ("Code", term.Code),
            ("Credit Days", term.CreditDays.ToString()),
            ("Status", ActiveText(term.IsActive))
        ]);
}
