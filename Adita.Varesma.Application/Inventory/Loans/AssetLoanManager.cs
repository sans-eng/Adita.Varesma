using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Inventory.Loans;
using Adita.Varesma.Domain.Households;
using Adita.Varesma.Domain.Inventory.Assets;
using Adita.Varesma.Domain.Inventory.Loans;
using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Application.Inventory.Loans;

public sealed class AssetLoanManager
{
    #region Private Fields

    private readonly IAssetLoanRepository _loanRepository;
    private readonly IRepository<Asset> _assetRepository;
    private readonly IRepository<Resident> _residentRepository;
    private readonly IAssetLoanQueryService _loanQueryService;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    #endregion Private Fields

    #region Constructors

    public AssetLoanManager(
        IAssetLoanRepository loanRepository,
        IRepository<Asset> assetRepository,
        IRepository<Resident> residentRepository,
        IAssetLoanQueryService loanQueryService,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _loanRepository = loanRepository;
        _assetRepository = assetRepository;
        _residentRepository = residentRepository;
        _loanQueryService = loanQueryService;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    #endregion Constructors

    #region Public Methods

    public async Task<Guid> SubmitAsync(
        Guid borrowerResidentId,
        string purpose,
        DateOnly borrowDate,
        DateOnly expectedReturnDate,
        IReadOnlyList<AssetLoanItemInput> items,
        CancellationToken cancellationToken = default)
    {
        if (items.Count == 0)
            throw new DomainException(DomainMessages.LoanItemsRequired, DomainExceptionCodes.LoanEmptyItems);

        _ = await _residentRepository.GetByIdAsync(borrowerResidentId, cancellationToken)
            ?? throw new DomainException(DomainMessages.ResidentBorrowerNotFound, DomainExceptionCodes.ResidentNotFound);

        var year = borrowDate.Year;
        var sequence = await _loanQueryService.CountLoansInYearAsync(year, cancellationToken) + 1;
        var loanNumber = $"PJM/{year}/{sequence:D4}";

        var loan = new AssetLoan(loanNumber, borrowerResidentId, purpose, borrowDate, expectedReturnDate);

        foreach (var item in items)
        {
            var asset = await _assetRepository.GetByIdAsync(item.AssetId, cancellationToken)
                ?? throw new DomainException(DomainMessages.AssetDataNotFound, DomainExceptionCodes.AssetNotFound);

            if (!asset.IsBorrowable)
                throw new DomainException(string.Format(DomainMessages.AssetUnavailableForLoan, asset.Name), DomainExceptionCodes.AssetNotBorrowable);

            if (asset.AvailableQuantity < item.Quantity)
                throw new DomainException(string.Format(DomainMessages.AssetInsufficientStock, asset.Name, asset.AvailableQuantity), DomainExceptionCodes.AssetInsufficientStock);

            loan.AddItem(item.AssetId, item.Quantity);
        }

        _loanRepository.Add(loan);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return loan.Id;
    }

    public async Task ApproveAsync(Guid loanId, CancellationToken cancellationToken = default)
    {
        var loan = await _loanRepository.GetWithItemsByIdAsync(loanId, cancellationToken)
            ?? throw new DomainException(DomainMessages.LoanNotFound, DomainExceptionCodes.LoanNotFound);

        loan.Approve(_currentUser.UserId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkAsBorrowedAsync(Guid loanId, CancellationToken cancellationToken = default)
    {
        var loan = await _loanRepository.GetWithItemsByIdAsync(loanId, cancellationToken)
            ?? throw new DomainException(DomainMessages.LoanNotFound, DomainExceptionCodes.LoanNotFound);

        foreach (var item in loan.Items)
        {
            var asset = await _assetRepository.GetByIdAsync(item.AssetId, cancellationToken)
                ?? throw new DomainException(DomainMessages.AssetDataNotFound, DomainExceptionCodes.AssetNotFound);

            asset.ReserveForLoan(item.RequestedQuantity);
        }

        loan.MarkAsBorrowed();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task CompleteReturnAsync(
        Guid loanId,
        IReadOnlyList<AssetLoanReturnInput> returnedItems,
        CancellationToken cancellationToken = default)
    {
        var loan = await _loanRepository.GetWithItemsByIdAsync(loanId, cancellationToken)
            ?? throw new DomainException(DomainMessages.LoanNotFound, DomainExceptionCodes.LoanNotFound);

        foreach (var returned in returnedItems)
        {
            loan.ReturnItem(returned.AssetId, returned.GoodQuantity, returned.DamagedQuantity, returned.ConditionNote);

            var asset = await _assetRepository.GetByIdAsync(returned.AssetId, cancellationToken)
                ?? throw new DomainException(DomainMessages.AssetDataNotFound, DomainExceptionCodes.AssetNotFound);

            asset.ReturnFromLoan(returned.GoodQuantity, returned.DamagedQuantity);
        }

        loan.CompleteReturn();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RejectAsync(Guid loanId, string reason, CancellationToken cancellationToken = default)
    {
        var loan = await _loanRepository.GetByIdAsync(loanId, cancellationToken)
            ?? throw new DomainException(DomainMessages.LoanNotFound, DomainExceptionCodes.LoanNotFound);

        loan.Reject(reason);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task CancelAsync(Guid loanId, CancellationToken cancellationToken = default)
    {
        var loan = await _loanRepository.GetByIdAsync(loanId, cancellationToken)
            ?? throw new DomainException(DomainMessages.LoanNotFound, DomainExceptionCodes.LoanNotFound);

        loan.Cancel();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion Public Methods
}