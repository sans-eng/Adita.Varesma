using Adita.Varesma.Application.Finance.CashAccounts;

namespace Adita.Varesma.Application.Finance.CashAccounts.Responses;

public sealed record GetAllCashAccountsResponse(
    IReadOnlyList<CashAccountSummaryDto> CashAccounts);