using Adita.Varesma.Application.Abstractions;

namespace Adita.Varesma.Application.Finance.CashAccounts.Responses;

public sealed record GetCashBookLedgerPagedResponse(
    PagedResult<CashBookEntryDto> Result);