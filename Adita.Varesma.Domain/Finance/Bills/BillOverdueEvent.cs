using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Finance.Bills
{
    public sealed record BillOverdueEvent(
        Guid BillId,
        Guid HouseholdId,
        string BillNumber,
        string Title,
        decimal RemainingAmount,
        DateOnly DueDate) : DomainEvent;
}
