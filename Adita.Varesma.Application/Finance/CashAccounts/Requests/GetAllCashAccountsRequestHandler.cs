using Adita.Varesma.Application.Abstractions.Finance.CashAccounts;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.CashAccounts.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts.Requests;

public sealed class GetAllCashAccountsRequestHandler(
    ICashAccountQueryService cashAccountQueryService)
    : IRequestHandler<GetAllCashAccountsRequest, Outcome<GetAllCashAccountsResponse>>
{
    #region Private Fields

    private readonly ICashAccountQueryService _cashAccountQueryService = cashAccountQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetAllCashAccountsResponse>> Handle(
        GetAllCashAccountsRequest request,
        CancellationToken cancellationToken)
    {
        var cashAccounts = await _cashAccountQueryService.GetAllAsync(
            request.IsActive,
            cancellationToken);

        return new GetAllCashAccountsResponse(cashAccounts);
    }

    #endregion Public Methods
}