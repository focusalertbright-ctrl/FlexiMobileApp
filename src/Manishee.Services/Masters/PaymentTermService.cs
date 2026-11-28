using Manishee.Data.Masters;
using Manishee.Domain.Masters;
using Manishee.Domain.Security;
using Manishee.Services.Security;

namespace Manishee.Services.Masters;

public interface IPaymentTermService : IMasterService<PaymentTerm, PaymentTermInput>;

/// <summary>Business rules extracted from frm_paymentterms.cs.</summary>
public sealed class PaymentTermService(IPaymentTermRepository repository, ICurrentUser user, TimeProvider clock)
    : MasterServiceBase<PaymentTerm, PaymentTermInput>(repository, user, clock), IPaymentTermService
{
    protected override string Module => "Payment Term";
    protected override string RightsModule => Modules.PaymentTerms;

    protected override PaymentTerm ToEntity(PaymentTermInput input, PaymentTerm? existing) => input.ToEntity(existing);
}
