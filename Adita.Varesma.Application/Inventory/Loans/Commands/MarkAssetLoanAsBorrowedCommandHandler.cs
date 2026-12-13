using Adita.Varesma.Application.Inventory.Loans;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed class MarkAssetLoanAsBorrowedCommandHandler(
    AssetLoanManager assetLoanManager)
    : IRequestHandler<MarkAssetLoanAsBorrowedCommand>
{
    #region Private Fields

    private readonly AssetLoanManager _assetLoanManager = assetLoanManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        MarkAssetLoanAsBorrowedCommand request,
        CancellationToken cancellationToken)
    {
        await _assetLoanManager.MarkAsBorrowedAsync(
            request.LoanId,
            cancellationToken);
    }

    #endregion Public Methods
}