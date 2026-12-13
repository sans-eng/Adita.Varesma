using Adita.Varesma.Application.Inventory.Loans;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed class RejectAssetLoanCommandHandler(
    AssetLoanManager assetLoanManager)
    : IRequestHandler<RejectAssetLoanCommand>
{
    #region Private Fields

    private readonly AssetLoanManager _assetLoanManager = assetLoanManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        RejectAssetLoanCommand request,
        CancellationToken cancellationToken)
    {
        await _assetLoanManager.RejectAsync(
            request.LoanId,
            request.Reason,
            cancellationToken);
    }

    #endregion Public Methods
}