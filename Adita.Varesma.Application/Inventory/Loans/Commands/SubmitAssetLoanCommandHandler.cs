using Adita.Varesma.Application.Abstractions.Inventory.Loans;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Extensions;
using Adita.Varesma.Application.Inventory.Loans;
using Adita.Varesma.Application.Inventory.Loans.Responses;
using Adita.Varesma.Domain.Inventory.Loans;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed class SubmitAssetLoanCommandHandler(
    IAssetLoanManager assetLoanManager)
    : IRequestHandler<SubmitAssetLoanCommand, Outcome<SubmitAssetLoanResponse, AssetLoanError>>
{
    #region Private Fields

    private readonly IAssetLoanManager _assetLoanManager = assetLoanManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<SubmitAssetLoanResponse, AssetLoanError>> Handle(
        SubmitAssetLoanCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _assetLoanManager.SubmitAsync(
            request.BorrowerResidentId,
            request.Purpose,
            request.BorrowDate,
            request.ExpectedReturnDate,
            request.Items,
            cancellationToken);

        return result.Map(loanId => new SubmitAssetLoanResponse(loanId));
    }

    #endregion Public Methods
}