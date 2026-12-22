using Adita.Varesma.Application.Abstractions.Inventory.Loans;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Inventory.Loans.Responses;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Requests;

public sealed class GetAssetLoanDetailByIdRequestHandler(
    IAssetLoanQueryService assetLoanQueryService)
    : IRequestHandler<GetAssetLoanDetailByIdRequest, Outcome<GetAssetLoanDetailByIdResponse>>
{
    #region Private Fields

    private readonly IAssetLoanQueryService _assetLoanQueryService = assetLoanQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetAssetLoanDetailByIdResponse>> Handle(
        GetAssetLoanDetailByIdRequest request,
        CancellationToken cancellationToken)
    {
        var loan = await _assetLoanQueryService.GetDetailByIdAsync(
            request.Id,
            cancellationToken);

        return new GetAssetLoanDetailByIdResponse(loan);
    }

    #endregion Public Methods
}