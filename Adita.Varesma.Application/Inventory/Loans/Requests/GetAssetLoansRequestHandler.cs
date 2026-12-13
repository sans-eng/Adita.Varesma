using Adita.Varesma.Application.Abstractions.Inventory.Loans;
using Adita.Varesma.Application.Inventory.Loans.Responses;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Requests;

public sealed class GetAssetLoansRequestHandler(
    IAssetLoanQueryService assetLoanQueryService)
    : IRequestHandler<GetAssetLoansRequest, GetAssetLoansResponse>
{
    #region Private Fields

    private readonly IAssetLoanQueryService _assetLoanQueryService = assetLoanQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<GetAssetLoansResponse> Handle(
        GetAssetLoansRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _assetLoanQueryService.GetPagedAsync(
            request.Filter,
            cancellationToken);

        return new GetAssetLoansResponse(result);
    }

    #endregion Public Methods
}