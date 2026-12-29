using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Finance.Payments
{
    public sealed record PaymentRejectedEvent(
        Guid PaymentId,
        Guid BillId,
        decimal Amount,
        string Reason) : DomainEvent;
}
