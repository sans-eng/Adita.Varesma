namespace Adita.Varesma.Application.Finance.Bills
{
    public sealed record RecurringBillDto(
     Guid Id,
     string Title,
     decimal DefaultAmount,
     int DueDayOfMonth,
     bool IsActive);
}
