using Adita.Varesma.Application.Abstractions.Inventory.Loans;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Inventory.Loans;
using Adita.Varesma.Domain.Inventory.Loans;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed class CompleteAssetLoanReturnCommandHandler(
    IAssetLoanManager assetLoanManager)
    : IRequestHandler<CompleteAssetLoanReturnCommand, Outcome<Unit, AssetLoanError>>
{
    #region Private Fields

    private readonly IAssetLoanManager _assetLoanManager = assetLoanManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, AssetLoanError>> Handle(
        CompleteAssetLoanReturnCommand request,
        CancellationToken cancellationToken)
    {
        return await _assetLoanManager.CompleteReturnAsync(
            request.LoanId,
            request.ReturnedItems,
            cancellationToken);
    }

    #endregion Public Methods
}