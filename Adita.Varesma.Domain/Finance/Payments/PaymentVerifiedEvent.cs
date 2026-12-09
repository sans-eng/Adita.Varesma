using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Primitives;

namespace Adita.Varesma.Domain.Finance.Payments
{
    public sealed record PaymentVerifiedEvent(
        Guid PaymentId,
        Guid BillId,
        Guid CashAccountId,
        decimal Amount) : DomainEvent;
}
