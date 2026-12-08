using Adita.Varesma.Domain.Abstractions;

namespace Adita.Varesma.Domain.Finances.Payments
{
    public sealed record PaymentVerifiedEvent(
        Guid EventId,
        Guid PaymentId,
        Guid BillId,
        Guid CashAccountId,
        decimal Amount,
        DateTime OccurredOnUtc) : IDomainEvent;
}
