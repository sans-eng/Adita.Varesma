using Adita.Varesma.Application.Abstractions.Inventory.Loans;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Inventory.Loans;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed class MarkAssetLoanAsBorrowedCommandHandler(
    IAssetLoanManager assetLoanManager)
    : IRequestHandler<MarkAssetLoanAsBorrowedCommand, Outcome<Unit, AssetLoanError>>
{
    #region Private Fields

    private readonly IAssetLoanManager _assetLoanManager = assetLoanManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, AssetLoanError>> Handle(
        MarkAssetLoanAsBorrowedCommand request,
        CancellationToken cancellationToken)
    {
        return await _assetLoanManager.MarkAsBorrowedAsync(
            request.LoanId,
            cancellationToken);
    }

    #endregion Public Methods
}