using Adita.Varesma.Application.Abstractions.Inventory.Loans;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Inventory.Loans.Responses;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Requests;

public sealed class CountAssetLoansInYearRequestHandler(
    IAssetLoanQueryService assetLoanQueryService)
    : IRequestHandler<CountAssetLoansInYearRequest, Outcome<CountAssetLoansInYearResponse>>
{
    #region Private Fields

    private readonly IAssetLoanQueryService _assetLoanQueryService = assetLoanQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<CountAssetLoansInYearResponse>> Handle(
        CountAssetLoansInYearRequest request,
        CancellationToken cancellationToken)
    {
        var count = await _assetLoanQueryService.CountLoansInYearAsync(
            request.Year,
            cancellationToken);

        return new CountAssetLoansInYearResponse(count);
    }

    #endregion Public Methods
}