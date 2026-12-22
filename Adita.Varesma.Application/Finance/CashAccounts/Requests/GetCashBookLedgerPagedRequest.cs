using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.CashAccounts.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts.Requests;

public sealed record GetCashBookLedgerPagedRequest(
    CashBookEntryQueryFilter Filter) : IRequest<Outcome<GetCashBookLedgerPagedResponse>>;