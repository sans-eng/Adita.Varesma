namespace Adita.Varesma.Domain.Finance.Payments;

using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

public abstract record PaymentError(string Code, string Message) : DomainError(Code, Message);

public sealed record PaymentEmptyRejectionReasonError()
    : PaymentError(DomainErrorCodes.PaymentEmptyRejectionReason, DomainErrorMessages.PaymentEmptyRejectionReason);

public sealed record PaymentExceedsRemainingError(decimal RemainingAmount)
    : PaymentError(DomainErrorCodes.PaymentExceedsRemaining, string.Format(DomainErrorMessages.PaymentExceedsRemaining, RemainingAmount));

public sealed record PaymentInvalidAmountError()
    : PaymentError(DomainErrorCodes.PaymentInvalidAmount, DomainErrorMessages.PaymentInvalidAmount);

public sealed record PaymentInvalidBillError(Guid BillId)
    : PaymentError(DomainErrorCodes.PaymentInvalidBill, string.Format(DomainErrorMessages.PaymentInvalidBill, BillId));

public sealed record PaymentInvalidCashAccountError(Guid AccountId)
    : PaymentError(DomainErrorCodes.PaymentInvalidCashAccount, string.Format(DomainErrorMessages.PaymentInvalidCashAccount, AccountId));

public sealed record PaymentInvalidStatusError()
    : PaymentError(DomainErrorCodes.PaymentInvalidStatus, DomainErrorMessages.PaymentInvalidStatus);

public sealed record PaymentInvalidVerifierError(Guid VerifierId)
    : PaymentError(DomainErrorCodes.PaymentInvalidVerifier, string.Format(DomainErrorMessages.PaymentInvalidVerifier, VerifierId));

public sealed record PaymentNotFoundError(Guid PaymentId)
    : PaymentError(DomainErrorCodes.PaymentNotFound, string.Format(DomainErrorMessages.PaymentNotFound, PaymentId));

public sealed record PaymentPendingExistsError(Guid BillId)
    : PaymentError(DomainErrorCodes.PaymentPendingExists, string.Format(DomainErrorMessages.PaymentPendingExists, BillId));

public sealed record PaymentBillNotFoundError()
    : PaymentError(DomainErrorCodes.BillNotFound, DomainErrorMessages.BillNotFoundOnPayment);

public sealed record PaymentCashAccountNotFoundError()
    : PaymentError(DomainErrorCodes.CashNotFound, DomainErrorMessages.CashNotFound);

public sealed record PaymentCashAccountInactiveError(Guid AccountId)
    : PaymentError(DomainErrorCodes.CashInactiveAccount, string.Format(DomainErrorMessages.CashInactiveDestinationAccount, AccountId));