namespace Adita.Varesma.Domain.Inventory.Loans;

using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

public abstract record LoanError(string Code, string Message) : DomainError(Code, Message);

public sealed record LoanDuplicateItemError(Guid ItemId)
    : LoanError(DomainErrorCodes.LoanDuplicateItem, string.Format(DomainErrorMessages.LoanDuplicateItem, ItemId));

public sealed record LoanEmptyItemsError()
    : LoanError(DomainErrorCodes.LoanEmptyItems, DomainErrorMessages.LoanEmptyItems);

public sealed record LoanIncompleteReturnError(Guid LoanId)
    : LoanError(DomainErrorCodes.LoanIncompleteReturn, string.Format(DomainErrorMessages.LoanIncompleteReturn, LoanId));

public sealed record LoanInvalidApproverError(Guid ApproverId)
    : LoanError(DomainErrorCodes.LoanInvalidApprover, string.Format(DomainErrorMessages.LoanInvalidApprover, ApproverId));

public sealed record LoanInvalidBorrowerError(Guid BorrowerId)
    : LoanError(DomainErrorCodes.LoanInvalidBorrower, string.Format(DomainErrorMessages.LoanInvalidBorrower, BorrowerId));

public sealed record LoanInvalidDateRangeError()
    : LoanError(DomainErrorCodes.LoanInvalidDateRange, DomainErrorMessages.LoanInvalidDateRange);

public sealed record LoanInvalidItemQtyError()
    : LoanError(DomainErrorCodes.LoanInvalidItemQty, DomainErrorMessages.LoanInvalidItemQty);

public sealed record LoanInvalidNumberError()
    : LoanError(DomainErrorCodes.LoanInvalidNumber, DomainErrorMessages.LoanInvalidNumber);

public sealed record LoanInvalidPurposeError()
    : LoanError(DomainErrorCodes.LoanInvalidPurpose, DomainErrorMessages.LoanInvalidPurpose);

public sealed record LoanInvalidRejectionError()
    : LoanError(DomainErrorCodes.LoanInvalidRejection, DomainErrorMessages.LoanInvalidRejection);

public sealed record LoanInvalidStatusError()
    : LoanError(DomainErrorCodes.LoanInvalidStatus, DomainErrorMessages.LoanInvalidStatus);

public sealed record LoanItemNotFoundError(Guid ItemId)
    : LoanError(DomainErrorCodes.LoanItemNotFound, string.Format(DomainErrorMessages.LoanItemNotFound, ItemId));

public sealed record LoanMismatchReturnQtyError(Guid ItemId)
    : LoanError(DomainErrorCodes.LoanMismatchReturnQty, string.Format(DomainErrorMessages.LoanMismatchReturnQty, ItemId));

public sealed record LoanNotFoundError(Guid LoanId)
    : LoanError(DomainErrorCodes.LoanNotFound, string.Format(DomainErrorMessages.LoanNotFound, LoanId));