using Adita.Varesma.Application.Inventory.Loans;
using Adita.Varesma.Application.Inventory.Loans.Responses;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed class SubmitAssetLoanCommandHandler(
    AssetLoanManager assetLoanManager)
    : IRequestHandler<SubmitAssetLoanCommand, SubmitAssetLoanResponse>
{
    #region Private Fields

    private readonly AssetLoanManager _assetLoanManager = assetLoanManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<SubmitAssetLoanResponse> Handle(
        SubmitAssetLoanCommand request,
        CancellationToken cancellationToken)
    {
        var id = await _assetLoanManager.SubmitAsync(
            request.BorrowerResidentId,
            request.Purpose,
            request.BorrowDate,
            request.ExpectedReturnDate,
            request.Items,
            cancellationToken);

        return new SubmitAssetLoanResponse(id);
    }

    #endregion Public Methods
}