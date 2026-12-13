using Adita.Varesma.Application.Finance.CashAccounts.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts.Requests;

public sealed record GetAllCashAccountsRequest(
    bool? IsActive = null) : IRequest<GetAllCashAccountsResponse>;