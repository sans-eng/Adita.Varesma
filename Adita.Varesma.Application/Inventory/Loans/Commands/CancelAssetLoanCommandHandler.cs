using Adita.Varesma.Application.Inventory.Loans;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed class CancelAssetLoanCommandHandler(
    AssetLoanManager assetLoanManager)
    : IRequestHandler<CancelAssetLoanCommand>
{
    #region Private Fields

    private readonly AssetLoanManager _assetLoanManager = assetLoanManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        CancelAssetLoanCommand request,
        CancellationToken cancellationToken)
    {
        await _assetLoanManager.CancelAsync(
            request.LoanId,
            cancellationToken);
    }

    #endregion Public Methods
}