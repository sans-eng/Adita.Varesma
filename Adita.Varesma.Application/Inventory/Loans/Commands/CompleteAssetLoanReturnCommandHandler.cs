using Adita.Varesma.Application.Inventory.Loans;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed class CompleteAssetLoanReturnCommandHandler(
    AssetLoanManager assetLoanManager)
    : IRequestHandler<CompleteAssetLoanReturnCommand>
{
    #region Private Fields

    private readonly AssetLoanManager _assetLoanManager = assetLoanManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        CompleteAssetLoanReturnCommand request,
        CancellationToken cancellationToken)
    {
        await _assetLoanManager.CompleteReturnAsync(
            request.LoanId,
            request.ReturnedItems,
            cancellationToken);
    }

    #endregion Public Methods
}