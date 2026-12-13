using Adita.Varesma.Application.Inventory.Loans;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed class ApproveAssetLoanCommandHandler(
    AssetLoanManager assetLoanManager)
    : IRequestHandler<ApproveAssetLoanCommand>
{
    #region Private Fields

    private readonly AssetLoanManager _assetLoanManager = assetLoanManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        ApproveAssetLoanCommand request,
        CancellationToken cancellationToken)
    {
        await _assetLoanManager.ApproveAsync(
            request.LoanId,
            cancellationToken);
    }

    #endregion Public Methods
}