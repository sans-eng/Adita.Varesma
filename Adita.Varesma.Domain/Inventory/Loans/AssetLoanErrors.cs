namespace Adita.Varesma.Domain.Inventory.Loans;

using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

public abstract record AssetLoanError(string Code, string Message) : DomainError(Code, Message);

public sealed record AssetLoanDuplicateItemError(Guid ItemId)
    : AssetLoanError(DomainErrorCodes.LoanDuplicateItem, string.Format(DomainErrorMessages.LoanDuplicateItem, ItemId));

public sealed record AssetLoanEmptyItemsError()
    : AssetLoanError(DomainErrorCodes.LoanEmptyItems, DomainErrorMessages.LoanEmptyItems);

public sealed record AssetLoanIncompleteReturnError(Guid LoanId)
    : AssetLoanError(DomainErrorCodes.LoanIncompleteReturn, string.Format(DomainErrorMessages.LoanIncompleteReturn, LoanId));

public sealed record AssetLoanInvalidApproverError(Guid ApproverId)
    : AssetLoanError(DomainErrorCodes.LoanInvalidApprover, string.Format(DomainErrorMessages.LoanInvalidApprover, ApproverId));

public sealed record AssetLoanInvalidBorrowerError(Guid BorrowerId)
    : AssetLoanError(DomainErrorCodes.LoanInvalidBorrower, string.Format(DomainErrorMessages.LoanInvalidBorrower, BorrowerId));

public sealed record AssetLoanInvalidDateRangeError()
    : AssetLoanError(DomainErrorCodes.LoanInvalidDateRange, DomainErrorMessages.LoanInvalidDateRange);

public sealed record AssetLoanInvalidItemQtyError()
    : AssetLoanError(DomainErrorCodes.LoanInvalidItemQty, DomainErrorMessages.LoanInvalidItemQty);

public sealed record AssetLoanInvalidNumberError()
    : AssetLoanError(DomainErrorCodes.LoanInvalidNumber, DomainErrorMessages.LoanInvalidNumber);

public sealed record AssetLoanInvalidPurposeError()
    : AssetLoanError(DomainErrorCodes.LoanInvalidPurpose, DomainErrorMessages.LoanInvalidPurpose);

public sealed record AssetLoanInvalidRejectionError()
    : AssetLoanError(DomainErrorCodes.LoanInvalidRejection, DomainErrorMessages.LoanInvalidRejection);

public sealed record AssetLoanInvalidStatusError()
    : AssetLoanError(DomainErrorCodes.LoanInvalidStatus, DomainErrorMessages.LoanInvalidStatus);

public sealed record AssetLoanItemNotFoundError(Guid ItemId)
    : AssetLoanError(DomainErrorCodes.LoanItemNotFound, string.Format(DomainErrorMessages.LoanItemNotFound, ItemId));

public sealed record AssetLoanMismatchReturnQtyError(Guid ItemId)
    : AssetLoanError(DomainErrorCodes.LoanMismatchReturnQty, string.Format(DomainErrorMessages.LoanMismatchReturnQty, ItemId));

public sealed record AssetLoanNotFoundError(Guid LoanId)
    : AssetLoanError(DomainErrorCodes.LoanNotFound, string.Format(DomainErrorMessages.LoanNotFound, LoanId));

public sealed record AssetLoanAssetNotFoundError(Guid AssetId)
    : AssetLoanError(DomainErrorCodes.AssetNotFound, string.Format(DomainErrorMessages.AssetNotFound, AssetId));

public sealed record AssetLoanResidentNotFoundError(Guid ResidentId)
    : AssetLoanError(DomainErrorCodes.ResidentNotFound, string.Format(DomainErrorMessages.ResidentNotFound, ResidentId));

public sealed record AssetLoanInsufficientStockError(Guid AssetId, int AvailableQty)
    : AssetLoanError(DomainErrorCodes.AssetInsufficientStock, string.Format(DomainErrorMessages.AssetInsufficientStock, AssetId, AvailableQty));
public sealed record AssetLoanNotBorrowableError(Guid AssetId)
    : AssetLoanError(DomainErrorCodes.AssetNotBorrowable, string.Format(DomainErrorMessages.AssetNotBorrowable, AssetId));