namespace Adita.Varesma.Application.Finance.CashAccounts
{
    public sealed record CashAccountSummaryDto(
     Guid Id,
     string Name,
     string? AccountNumber,
     decimal CurrentBalance,
     bool IsActive);
}
