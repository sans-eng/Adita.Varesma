namespace Adita.Varesma.Domain.Finance.Expenses;

using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

public abstract record ExpenseError(string Code, string Message) : DomainError(Code, Message);

public sealed record ExpenseEmptyCategoryError()
    : ExpenseError(DomainErrorCodes.ExpenseEmptyCategory, DomainErrorMessages.ExpenseEmptyCategory);

public sealed record ExpenseEmptyTitleError()
    : ExpenseError(DomainErrorCodes.ExpenseEmptyTitle, DomainErrorMessages.ExpenseEmptyTitle);

public sealed record ExpenseInvalidAmountError()
    : ExpenseError(DomainErrorCodes.ExpenseInvalidAmount, DomainErrorMessages.ExpenseInvalidAmount);

public sealed record ExpenseInvalidCashAccountError(Guid AccountId)
    : ExpenseError(DomainErrorCodes.ExpenseInvalidCashAccount, string.Format(DomainErrorMessages.ExpenseInvalidCashAccount, AccountId));

public sealed record ExpenseInvalidRecorderError(Guid RecorderId)
    : ExpenseError(DomainErrorCodes.ExpenseInvalidRecorder, string.Format(DomainErrorMessages.ExpenseInvalidRecorder, RecorderId));