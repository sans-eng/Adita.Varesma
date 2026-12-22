using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Inventory.Loans;
using Adita.Varesma.Domain.Inventory.Loans;
using MediatR;

namespace Adita.Varesma.Application.Abstractions.Inventory.Loans
{
    public interface IAssetLoanManager
    {
        #region Methods
        Task<Outcome<Guid, AssetLoanError>> SubmitAsync(
            Guid borrowerResidentId,
            string purpose,
            DateOnly borrowDate,
            DateOnly expectedReturnDate,
            IReadOnlyList<AssetLoanItemInput> items,
            CancellationToken cancellationToken = default);

        Task<Outcome<Unit, AssetLoanError>> ApproveAsync(Guid loanId, CancellationToken cancellationToken = default);

        Task<Outcome<Unit, AssetLoanError>> MarkAsBorrowedAsync(Guid loanId, CancellationToken cancellationToken = default);

        Task<Outcome<Unit, AssetLoanError>> CompleteReturnAsync(
             Guid loanId,
             IReadOnlyList<AssetLoanReturnInput> returnedItems,
             CancellationToken cancellationToken = default);

        Task<Outcome<Unit, AssetLoanError>> RejectAsync(Guid loanId, string reason, CancellationToken cancellationToken = default);

        Task<Outcome<Unit, AssetLoanError>> CancelAsync(Guid loanId, CancellationToken cancellationToken = default);
        #endregion Methods
    }
}
