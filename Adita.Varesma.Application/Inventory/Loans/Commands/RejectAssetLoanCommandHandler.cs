using Adita.Varesma.Application.Abstractions.Inventory.Loans;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Inventory.Loans;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed class RejectAssetLoanCommandHandler(
    IAssetLoanManager assetLoanManager)
    : IRequestHandler<RejectAssetLoanCommand, Outcome<Unit, AssetLoanError>>
{
    #region Private Fields

    private readonly IAssetLoanManager _assetLoanManager = assetLoanManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, AssetLoanError>> Handle(
        RejectAssetLoanCommand request,
        CancellationToken cancellationToken)
    {
        return await _assetLoanManager.RejectAsync(
            request.LoanId,
            request.Reason,
            cancellationToken);
    }

    #endregion Public Methods
}