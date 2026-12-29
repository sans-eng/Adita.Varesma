using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Finance.Bills
{
    public sealed record BillCreatedEvent(
        Guid BillId,
        Guid HouseholdId,
        string BillNumber,
        string Title,
        decimal Amount,
        DateOnly DueDate) : DomainEvent;
}
