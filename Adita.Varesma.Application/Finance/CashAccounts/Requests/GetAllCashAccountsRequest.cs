using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.CashAccounts.Responses;
using Adita.Varesma.Domain.Finance.CashAccounts;
using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts.Requests;

public sealed record GetAllCashAccountsRequest(
    bool? IsActive = null) : IRequest<Outcome<GetAllCashAccountsResponse>>;