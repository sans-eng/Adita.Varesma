using Adita.Varesma.Domain.Finance.CashAccounts;

namespace Adita.Varesma.Application.Finance.CashAccounts
{
    public sealed record CashBookEntryDto(
      Guid Id,
      Guid CashAccountId,
      string CashAccountName,
      TransactionType Type,
      decimal Amount,
      decimal BalanceAfter,
      string Description,
      string? ReferenceCode,
      DateTime TransactionDateUtc);
}
