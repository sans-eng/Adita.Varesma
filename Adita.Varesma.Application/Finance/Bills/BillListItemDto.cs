using Adita.Varesma.Domain.Finance.Bills;

namespace Adita.Varesma.Application.Finance.Bills
{
    public sealed record BillListItemDto(
     Guid Id,
     string BillNumber,
     Guid HouseholdId,
     string HouseNumber,
     string? HeadOfHouseholdName,
     string Title,
     int PeriodMonth,
     int PeriodYear,
     decimal Amount,
     decimal PaidAmount,
     decimal RemainingAmount,
     DateOnly DueDate,
     BillStatus Status);
}
