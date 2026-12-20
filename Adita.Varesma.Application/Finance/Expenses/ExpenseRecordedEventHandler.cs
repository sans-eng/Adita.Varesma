using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Finance.CashAccounts;
using Adita.Varesma.Domain.Finance.Expenses;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Application.Finance.Expenses;

internal sealed class ExpenseRecordedEventHandler : IDomainEventHandler<ExpenseRecordedEvent>
{
    #region Private Fields

    private readonly IRepository<CashAccount> _cashAccountRepository;
    private readonly IRepository<CashBookEntry> _cashBookRepository;

    #endregion Private Fields

    #region Constructors

    public ExpenseRecordedEventHandler(
        IRepository<CashAccount> cashAccountRepository,
        IRepository<CashBookEntry> cashBookRepository)
    {
        _cashAccountRepository = cashAccountRepository;
        _cashBookRepository = cashBookRepository;
    }

    #endregion Constructors

    #region Public Methods

    public async Task HandleAsync(ExpenseRecordedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var cashAccount = await _cashAccountRepository.GetByIdAsync(domainEvent.CashAccountId, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.CashNotFoundOnExpenseRecorded, DomainExceptionCodes.CashNotFound);

        cashAccount.Withdraw(domainEvent.Amount);

        _cashBookRepository.Add(new CashBookEntry(
            cashAccount.Id,
            TransactionType.Expense,
            domainEvent.Amount,
            cashAccount.CurrentBalance,
            domainEvent.Title,
            $"EXP-{domainEvent.ExpenseId.ToString("N")[..8].ToUpperInvariant()}"));
    }

    #endregion Public Methods
}