using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Inventory.Loans;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Inventory.Assets;
using Adita.Varesma.Domain.Inventory.Loans;
using Adita.Varesma.Domain.Residency;
using Adita.Varesma.Domain.Resources;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans;

public sealed class AssetLoanManager(
    IAssetLoanRepository loanRepository,
    IRepository<Asset> assetRepository,
    IRepository<Resident> residentRepository,
    IAssetLoanQueryService loanQueryService,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IAssetLoanManager
{
    #region Private Fields

    private readonly IAssetLoanRepository _loanRepository = loanRepository;
    private readonly IRepository<Asset> _assetRepository = assetRepository;
    private readonly IRepository<Resident> _residentRepository = residentRepository;
    private readonly IAssetLoanQueryService _loanQueryService = loanQueryService;
    private readonly ICurrentUser _currentUser = currentUser;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Guid, AssetLoanError>> SubmitAsync(
        Guid borrowerResidentId,
        string purpose,
        DateOnly borrowDate,
        DateOnly expectedReturnDate,
        IReadOnlyList<AssetLoanItemInput> items,
        CancellationToken cancellationToken = default)
    {
        if (items.Count == 0)
        {
            return new AssetLoanEmptyItemsError();
        }

        var borrower = await _residentRepository.GetByIdAsync(borrowerResidentId, cancellationToken);
        if(borrower is null)
        {
            return new AssetLoanInvalidBorrowerError(borrowerResidentId);
        }

        var year = borrowDate.Year;
        var sequence = await _loanQueryService.CountLoansInYearAsync(year, cancellationToken) + 1;
        var loanNumber = $"PJM/{year}/{sequence:D4}";

        var loan = new AssetLoan(loanNumber, borrowerResidentId, purpose, borrowDate, expectedReturnDate);

        foreach (var item in items)
        {
            var asset = await _assetRepository.GetByIdAsync(item.AssetId, cancellationToken);
            if(asset is null)
            {
                return new AssetLoanAssetNotFoundError(item.AssetId);
            }

            if (!asset.IsBorrowable)
            {
                return new AssetLoanNotBorrowableError(item.AssetId);
            }

            if (asset.AvailableQuantity < item.Quantity)
                return new AssetLoanInsufficientStockError(item.AssetId, asset.AvailableQuantity);

            loan.AddItem(item.AssetId, item.Quantity);
        }

        _loanRepository.Add(loan);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return loan.Id;
    }

    public async Task<Outcome<Unit, AssetLoanError>> ApproveAsync(Guid loanId, CancellationToken cancellationToken = default)
    {
        var loan = await _loanRepository.GetWithItemsByIdAsync(loanId, cancellationToken);
        if (loan is null)
        {
            return new AssetLoanNotFoundError(loanId);
        }

        loan.Approve(_currentUser.UserId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    public async Task<Outcome<Unit, AssetLoanError>> MarkAsBorrowedAsync(Guid loanId, CancellationToken cancellationToken = default)
    {
        var loan = await _loanRepository.GetWithItemsByIdAsync(loanId, cancellationToken);
        if (loan is null)
        {
            return new AssetLoanNotFoundError(loanId);
        }

        foreach (var item in loan.Items)
        {
            var asset = await _assetRepository.GetByIdAsync(item.AssetId, cancellationToken);
            if (asset is null)
            {
                return new AssetLoanAssetNotFoundError(item.AssetId);
            }

            asset.ReserveForLoan(item.RequestedQuantity);
        }

        loan.MarkAsBorrowed();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    public async Task<Outcome<Unit, AssetLoanError>> CompleteReturnAsync(
        Guid loanId,
        IReadOnlyList<AssetLoanReturnInput> returnedItems,
        CancellationToken cancellationToken = default)
    {
        var loan = await _loanRepository.GetWithItemsByIdAsync(loanId, cancellationToken);
        if (loan is null)
        {
            return new AssetLoanNotFoundError(loanId);
        }

        foreach (var returned in returnedItems)
        {
            loan.ReturnItem(returned.AssetId, returned.GoodQuantity, returned.DamagedQuantity, returned.ConditionNote);

            var asset = await _assetRepository.GetByIdAsync(returned.AssetId, cancellationToken);
            if (asset is null)
            {
                return new AssetLoanAssetNotFoundError(returned.AssetId);
            }

            asset.ReturnFromLoan(returned.GoodQuantity, returned.DamagedQuantity);
        }

        loan.CompleteReturn();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    public async Task<Outcome<Unit, AssetLoanError>> RejectAsync(Guid loanId, string reason, CancellationToken cancellationToken = default)
    {
        var loan = await _loanRepository.GetByIdAsync(loanId, cancellationToken);
        if (loan is null)
        {
            return new AssetLoanNotFoundError(loanId);
        }

        loan.Reject(reason);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    public async Task<Outcome<Unit, AssetLoanError>> CancelAsync(Guid loanId, CancellationToken cancellationToken = default)
    {
        var loan = await _loanRepository.GetByIdAsync(loanId, cancellationToken);
        if (loan is null)
        {
            return new AssetLoanNotFoundError(loanId);
        }

        loan.Cancel();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    #endregion Public Methods
}