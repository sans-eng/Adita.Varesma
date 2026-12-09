using Adita.Varesma.Domain.Primitives;

namespace Adita.Varesma.Domain.Finance.Expenses
{
    public sealed record ExpenseRecordedEvent(
    Guid ExpenseId,
    Guid CashAccountId,
    decimal Amount,
    string Title) : DomainEvent;
}
