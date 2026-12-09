using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Finance.CashAccounts;
using Adita.Varesma.Domain.Finance.Expenses;
using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Application.Finance.Expenses;

public sealed class ExpenseManager
{
    #region Private Fields

    private readonly IRepository<Expense> _expenseRepository;
    private readonly IRepository<CashAccount> _cashAccountRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    #endregion Private Fields

    #region Constructors

    public ExpenseManager(
        IRepository<Expense> expenseRepository,
        IRepository<CashAccount> cashAccountRepository,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _expenseRepository = expenseRepository;
        _cashAccountRepository = cashAccountRepository;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    #endregion Constructors

    #region Public Methods

    public async Task<Guid> RecordAsync(
        Guid cashAccountId,
        string category,
        string title,
        decimal amount,
        DateOnly expenseDate,
        string? receiptImagePath = null,
        CancellationToken cancellationToken = default)
    {
        var cashAccount = await _cashAccountRepository.GetByIdAsync(cashAccountId, cancellationToken)
            ?? throw new DomainException(DomainMessages.CashSourceAccountNotFound, DomainExceptionCodes.CashNotFound);

        if (!cashAccount.IsActive)
            throw new DomainException(DomainMessages.CashInactiveAccountForExpense, DomainExceptionCodes.CashInactiveAccount);

        if (cashAccount.CurrentBalance < amount)
            throw new DomainException(DomainMessages.CashInsufficientBalanceForExpense, DomainExceptionCodes.CashInsufficientBalance);

        var expense = new Expense(
            cashAccountId,
            category,
            title,
            amount,
            expenseDate,
            _currentUser.UserId,
            receiptImagePath);

        _expenseRepository.Add(expense);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return expense.Id;
    }

    #endregion Public Methods
}