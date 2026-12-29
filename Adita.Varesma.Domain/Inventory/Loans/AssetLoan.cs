using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Domain.Inventory.Loans
{
    public class AssetLoan : AggregateRoot<Guid>
    {
        #region Constants

        public const int MaxLoanNumberLength = 50;
        public const int MaxPurposeLength = 250;
        public const int MaxRejectionReasonLength = 250;

        #endregion Constants

        #region Private Fields

        private readonly List<AssetLoanItem> _items = [];

        #endregion Private Fields

        #region Constructors

        public AssetLoan(
            string loanNumber,
            Guid borrowerResidentId,
            string purpose,
            DateOnly borrowDate,
            DateOnly expectedReturnDate) : base(Guid.CreateVersion7())
        {
            if (string.IsNullOrWhiteSpace(loanNumber) || loanNumber.Trim().Length > MaxLoanNumberLength)
                throw new DomainException(string.Format(DomainErrorMessages.LoanInvalidNumber, MaxLoanNumberLength), DomainErrorCodes.LoanInvalidNumber);

            if (borrowerResidentId == Guid.Empty)
                throw new DomainException(DomainErrorMessages.LoanInvalidBorrower, DomainErrorCodes.LoanInvalidBorrower);

            if (string.IsNullOrWhiteSpace(purpose) || purpose.Trim().Length > MaxPurposeLength)
                throw new DomainException(string.Format(DomainErrorMessages.LoanInvalidPurpose, MaxPurposeLength), DomainErrorCodes.LoanInvalidPurpose);

            if (expectedReturnDate < borrowDate)
                throw new DomainException(DomainErrorMessages.LoanInvalidDateRange, DomainErrorCodes.LoanInvalidDateRange);

            LoanNumber = loanNumber.Trim();
            BorrowerResidentId = borrowerResidentId;
            Purpose = purpose.Trim();
            BorrowDate = borrowDate;
            ExpectedReturnDate = expectedReturnDate;
            Status = LoanStatus.Requested;

            AddDomainEvent(new AssetLoanSubmittedEvent(Id, LoanNumber, BorrowerResidentId, BorrowDate, ExpectedReturnDate));
        }

        private AssetLoan() { }

        #endregion Constructors

        #region Public Properties

        public string LoanNumber { get; private set; } = null!;
        public Guid BorrowerResidentId { get; private set; }
        public string Purpose { get; private set; } = null!;
        public DateOnly BorrowDate { get; private set; }
        public DateOnly ExpectedReturnDate { get; private set; }
        public DateTime? ActualReturnedAtUtc { get; private set; }
        public LoanStatus Status { get; private set; }
        public string? RejectionReason { get; private set; }
        public Guid? ApprovedByUserId { get; private set; }
        public DateTime? OverdueMarkedAtUtc { get; private set; }
        public IReadOnlyCollection<AssetLoanItem> Items => _items.AsReadOnly();

        #endregion Public Properties

        #region Public Methods

        public void AddItem(Guid assetId, int quantity)
        {
            EnsureStatus(LoanStatus.Requested, DomainErrorMessages.LoanItemEditLocked);

            if (_items.Any(i => i.AssetId == assetId))
                throw new DomainException(DomainErrorMessages.LoanDuplicateItem, DomainErrorCodes.LoanDuplicateItem);

            _items.Add(new AssetLoanItem(Id, assetId, quantity));
        }

        public void RemoveItem(Guid assetId)
        {
            EnsureStatus(LoanStatus.Requested, DomainErrorMessages.LoanItemRemoveLocked);

            var item = _items.FirstOrDefault(i => i.AssetId == assetId)
                ?? throw new DomainException(DomainErrorMessages.LoanItemNotFound, DomainErrorCodes.LoanItemNotFound);

            _items.Remove(item);
        }

        public void Approve(Guid approverUserId)
        {
            EnsureStatus(LoanStatus.Requested, DomainErrorMessages.LoanInvalidStatus);

            if (approverUserId == Guid.Empty)
                throw new DomainException(DomainErrorMessages.LoanInvalidApprover, DomainErrorCodes.LoanInvalidApprover);

            if (_items.Count == 0)
                throw new DomainException(DomainErrorMessages.LoanEmptyItems, DomainErrorCodes.LoanEmptyItems);

            Status = LoanStatus.Approved;
            ApprovedByUserId = approverUserId;

            AddDomainEvent(new AssetLoanApprovedEvent(Id, LoanNumber, BorrowerResidentId, approverUserId));
        }

        public void MarkAsBorrowed()
        {
            EnsureStatus(LoanStatus.Approved, string.Format(DomainErrorMessages.LoanNotApproved, Id));
            Status = LoanStatus.Borrowed;

            AddDomainEvent(new AssetLoanBorrowedEvent(Id, LoanNumber, BorrowerResidentId, ExpectedReturnDate));
        }

        public void ReturnItem(Guid assetId, int goodQuantity, int damagedQuantity, string? conditionNote = null)
        {
            EnsureStatus(LoanStatus.Borrowed, string.Format(DomainErrorMessages.LoanNotBorrowed, Id));

            var item = _items.FirstOrDefault(i => i.AssetId == assetId)
                ?? throw new DomainException(DomainErrorMessages.LoanItemNotFound, DomainErrorCodes.LoanItemNotFound);

            item.RecordReturn(goodQuantity, damagedQuantity, conditionNote);
        }

        public void CompleteReturn()
        {
            EnsureStatus(LoanStatus.Borrowed, DomainErrorMessages.LoanInvalidStatus);

            if (_items.Any(i => (i.ReturnedGoodQuantity + i.ReturnedDamagedQuantity) != i.RequestedQuantity))
                throw new DomainException(DomainErrorMessages.LoanIncompleteReturn, DomainErrorCodes.LoanIncompleteReturn);

            Status = LoanStatus.Returned;
            ActualReturnedAtUtc = DateTime.UtcNow;

            AddDomainEvent(new AssetLoanReturnedEvent(Id, LoanNumber, BorrowerResidentId, _items.Sum(i => i.ReturnedDamagedQuantity)));
        }

        public bool MarkOverdue(DateOnly today)
        {
            if (Status != LoanStatus.Borrowed || OverdueMarkedAtUtc.HasValue || ExpectedReturnDate >= today)
                return false;

            OverdueMarkedAtUtc = DateTime.UtcNow;

            AddDomainEvent(new AssetLoanOverdueEvent(Id, LoanNumber, BorrowerResidentId, ExpectedReturnDate));
            return true;
        }

        public void Reject(string reason)
        {
            EnsureStatus(LoanStatus.Requested, DomainErrorMessages.LoanInvalidStatus);

            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length > MaxRejectionReasonLength)
                throw new DomainException(string.Format(DomainErrorMessages.LoanInvalidRejection, MaxRejectionReasonLength), DomainErrorCodes.LoanInvalidRejection);

            Status = LoanStatus.Rejected;
            RejectionReason = reason.Trim();

            AddDomainEvent(new AssetLoanRejectedEvent(Id, LoanNumber, BorrowerResidentId, RejectionReason));
        }

        public void Cancel()
        {
            EnsureStatus(LoanStatus.Requested, string.Format(DomainErrorMessages.LoanCannotCancel, Id));
            Status = LoanStatus.Cancelled;

            AddDomainEvent(new AssetLoanCanceledEvent(Id, LoanNumber, BorrowerResidentId));
        }

        #endregion Public Methods

        #region Private Methods

        private void EnsureStatus(LoanStatus expected, string errorMessage)
        {
            if (Status != expected)
                throw new DomainException(errorMessage, DomainExceptionCodes.LoanInvalidStatus);
        }

        #endregion Private Methods
    }
}
