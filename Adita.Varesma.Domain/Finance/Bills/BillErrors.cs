namespace Adita.Varesma.Domain.Finance.Bills;

using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

public abstract record BillError(string Code, string Message) : DomainError(Code, Message);

public sealed record BillAlreadyCancelledError(Guid BillId)
    : BillError(DomainErrorCodes.BillAlreadyCancelled, string.Format(DomainErrorMessages.BillAlreadyCancelled, BillId));

public sealed record BillAlreadyClosedError(Guid BillId)
    : BillError(DomainErrorCodes.BillAlreadyClosed, string.Format(DomainErrorMessages.BillAlreadyClosed, BillId));

public sealed record BillEmptyNumberError()
    : BillError(DomainErrorCodes.BillEmptyNumber, DomainErrorMessages.BillEmptyNumber);

public sealed record BillEmptyTitleError()
    : BillError(DomainErrorCodes.BillEmptyTitle, DomainErrorMessages.BillEmptyTitle);

public sealed record BillHasPaymentsError(Guid BillId)
    : BillError(DomainErrorCodes.BillHasPayments, string.Format(DomainErrorMessages.BillHasPayments, BillId));

public sealed record BillInvalidAmountError()
    : BillError(DomainErrorCodes.BillInvalidAmount, DomainErrorMessages.BillInvalidAmount);

public sealed record BillInvalidHouseholdError(Guid HouseholdId)
    : BillError(DomainErrorCodes.BillInvalidHousehold, string.Format(DomainErrorMessages.BillInvalidHousehold, HouseholdId));

public sealed record BillInvalidPaymentAmountError()
    : BillError(DomainErrorCodes.BillInvalidPaymentAmount, DomainErrorMessages.BillInvalidPaymentAmount);

public sealed record BillInvalidPeriodMonthError()
    : BillError(DomainErrorCodes.BillInvalidPeriodMonth, DomainErrorMessages.BillInvalidPeriodMonth);

public sealed record BillNotFoundError(Guid BillId)
    : BillError(DomainErrorCodes.BillNotFound, string.Format(DomainErrorMessages.BillNotFound, BillId));

public sealed record BillOverpaymentError(decimal RemainingAmount)
    : BillError(DomainErrorCodes.BillOverpayment, string.Format(DomainErrorMessages.BillOverpayment, RemainingAmount));

public sealed record BillRecurringBillNotFoundError(Guid RecurringBillId)
    : BillError(DomainErrorCodes.RecurringBillNotFound, string.Format(DomainErrorMessages.RecurringBillNotFound, RecurringBillId));

public sealed record BillRecurringBillInactive(decimal RemainingAmount)
    : BillError(DomainErrorCodes.RecurringBillInactive, string.Format(DomainErrorMessages.RecurringBillInactive, RemainingAmount));