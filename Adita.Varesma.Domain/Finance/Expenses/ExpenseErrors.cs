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

public sealed record ExpenseCashSourceAccountNotFound(DateOnly ExpenseDate)
    : ExpenseError(DomainErrorCodes.ExpenseCashSourceAccountNotFound, string.Format(DomainErrorMessages.ExpenseCashSourceAccountNotFound, ExpenseDate));

public sealed record ExpenseCashInactiveAccountError(Guid AccountId)
    : ExpenseError(DomainErrorCodes.CashInactiveAccount, string.Format(DomainErrorMessages.CashInactiveAccountForExpense, AccountId));

public sealed record ExpenseCashInsufficientBalanceError(Guid AccountId, decimal CurrentBalance, decimal ExpenseAmount)
    : ExpenseError(DomainErrorCodes.CashInsufficientBalance, string.Format(DomainErrorMessages.CashInsufficientBalanceForExpense, AccountId, CurrentBalance, ExpenseAmount));