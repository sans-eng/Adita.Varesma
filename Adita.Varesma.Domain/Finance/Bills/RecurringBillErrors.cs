namespace Adita.Varesma.Domain.Finance.Bills;

using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

public abstract record RecurringBillError(string Code, string Message) : DomainError(Code, Message);

public sealed record RecurringBillEmptyTitleError()
    : RecurringBillError(DomainErrorCodes.RecurringBillEmptyTitle, DomainErrorMessages.RecurringBillEmptyTitle);

public sealed record RecurringBillInactiveError(Guid RecurringBillId)
    : RecurringBillError(DomainErrorCodes.RecurringBillInactive, string.Format(DomainErrorMessages.RecurringBillInactive, RecurringBillId));

public sealed record RecurringBillInvalidAmountError()
    : RecurringBillError(DomainErrorCodes.RecurringBillInvalidAmount, DomainErrorMessages.RecurringBillInvalidAmount);

public sealed record RecurringBillInvalidDueDayError()
    : RecurringBillError(DomainErrorCodes.RecurringBillInvalidDueDay, DomainErrorMessages.RecurringBillInvalidDueDay);

public sealed record RecurringBillNotFoundError(Guid RecurringBillId)
    : RecurringBillError(DomainErrorCodes.RecurringBillNotFound, string.Format(DomainErrorMessages.RecurringBillNotFound, RecurringBillId));