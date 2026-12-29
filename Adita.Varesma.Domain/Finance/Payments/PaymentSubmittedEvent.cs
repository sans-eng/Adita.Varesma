using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Finance.Payments
{
    public sealed record PaymentSubmittedEvent(
        Guid PaymentId,
        Guid BillId,
        decimal Amount) : DomainEvent;
}
