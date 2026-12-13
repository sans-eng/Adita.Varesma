using Adita.Varesma.Application.Abstractions.Finance.CashAccounts;
using Adita.Varesma.Application.Finance.CashAccounts.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts.Requests;

public sealed class GetCashBookLedgerPagedRequestHandler(
    ICashAccountQueryService cashAccountQueryService)
    : IRequestHandler<GetCashBookLedgerPagedRequest, GetCashBookLedgerPagedResponse>
{
    #region Private Fields

    private readonly ICashAccountQueryService _cashAccountQueryService = cashAccountQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<GetCashBookLedgerPagedResponse> Handle(
        GetCashBookLedgerPagedRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _cashAccountQueryService.GetLedgerPagedAsync(
            request.Filter,
            cancellationToken);

        return new GetCashBookLedgerPagedResponse(result);
    }

    #endregion Public Methods
}