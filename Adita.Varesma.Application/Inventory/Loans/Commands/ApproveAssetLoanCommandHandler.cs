using Adita.Varesma.Application.Abstractions.Inventory.Loans;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Inventory.Loans;
using Adita.Varesma.Domain.Inventory.Loans;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed class ApproveAssetLoanCommandHandler(
    IAssetLoanManager assetLoanManager)
    : IRequestHandler<ApproveAssetLoanCommand, Outcome<Unit, AssetLoanError>>
{
    #region Private Fields

    private readonly IAssetLoanManager _assetLoanManager = assetLoanManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, AssetLoanError>> Handle(
        ApproveAssetLoanCommand request,
        CancellationToken cancellationToken)
    {
        return await _assetLoanManager.ApproveAsync(
             request.LoanId,
             cancellationToken);
    }

    #endregion Public Methods
}