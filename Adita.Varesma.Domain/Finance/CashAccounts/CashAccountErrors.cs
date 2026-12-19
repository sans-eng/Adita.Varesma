namespace Adita.Varesma.Domain.Finance.CashAccounts;

using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

public abstract record CashError(string Code, string Message) : DomainError(Code, Message);

public sealed record CashEmptyNameError()
    : CashError(DomainErrorCodes.CashEmptyName, DomainErrorMessages.CashEmptyName);

public sealed record CashInactiveAccountError(Guid AccountId)
    : CashError(DomainErrorCodes.CashInactiveAccount, string.Format(DomainErrorMessages.CashInactiveAccount, AccountId));

public sealed record CashInsufficientBalanceError(decimal AvailableBalance, decimal RequestedAmount)
    : CashError(DomainErrorCodes.CashInsufficientBalance, string.Format(DomainErrorMessages.CashInsufficientBalance, AvailableBalance, RequestedAmount));

public sealed record CashInvalidAmountError()
    : CashError(DomainErrorCodes.CashInvalidAmount, DomainErrorMessages.CashInvalidAmount);

public sealed record CashNotFoundError(Guid AccountId)
    : CashError(DomainErrorCodes.CashNotFound, string.Format(DomainErrorMessages.CashNotFound, AccountId));

public abstract record CashBookError(string Code, string Message) : DomainError(Code, Message);

public sealed record CashBookEmptyDescriptionError()
    : CashBookError(DomainErrorCodes.CashBookEmptyDescription, DomainErrorMessages.CashBookEmptyDescription);

public sealed record CashBookInvalidAccountError(Guid AccountId)
    : CashBookError(DomainErrorCodes.CashBookInvalidAccount, string.Format(DomainErrorMessages.CashBookInvalidAccount, AccountId));

public sealed record CashBookInvalidAmountError()
    : CashBookError(DomainErrorCodes.CashBookInvalidAmount, DomainErrorMessages.CashBookInvalidAmount);