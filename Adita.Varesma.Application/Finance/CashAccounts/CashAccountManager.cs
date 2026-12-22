using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Finance.CashAccounts;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.CashAccounts;
using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts;

public sealed class CashAccountManager(
    IRepository<CashAccount> cashAccountRepository,
    IRepository<CashBookEntry> cashBookRepository,
    IUnitOfWork unitOfWork) : ICashAccountManager
{
    #region Private Fields

    private readonly IRepository<CashAccount> _cashAccountRepository = cashAccountRepository;
    private readonly IRepository<CashBookEntry> _cashBookRepository = cashBookRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Guid, CashError>> CreateAsync(
        string name,
        decimal initialBalance = 0,
        string? accountNumber = null,
        CancellationToken cancellationToken = default)
    {
        var account = new CashAccount(name, initialBalance, accountNumber);
        _cashAccountRepository.Add(account);

        if (initialBalance > 0)
        {
            _cashBookRepository.Add(new CashBookEntry(
                account.Id,
                TransactionType.Income,
                initialBalance,
                account.CurrentBalance,
                "Saldo awal akun kas",
                "INIT"));
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return account.Id;
    }

    public async Task<Outcome<Unit, CashError>> UpdateInfoAsync(
        Guid id,
        string name,
        string? accountNumber,
        CancellationToken cancellationToken = default)
    {
        var account = await _cashAccountRepository.GetByIdAsync(id, cancellationToken);
        if (account is null)
        {
            return new CashNotFoundError(id);
        }

        account.UpdateInfo(name, accountNumber);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    public async Task<Outcome<Unit, CashError>> RecordManualAdjustmentAsync(
        Guid cashAccountId,
        TransactionType type,
        decimal amount,
        string description,
        string? referenceCode = null,
        CancellationToken cancellationToken = default)
    {
        var account = await _cashAccountRepository.GetByIdAsync(cashAccountId, cancellationToken);
        if (account is null)
        {
            return new CashNotFoundError(cashAccountId);
        }

        if (type == TransactionType.Income)
            account.Deposit(amount);
        else
            account.Withdraw(amount);

        _cashBookRepository.Add(new CashBookEntry(
            account.Id,
            type,
            amount,
            account.CurrentBalance,
            description,
            referenceCode));

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    public async Task<Outcome<Unit, CashError>> SetActiveStatusAsync(Guid id, bool isActive, CancellationToken cancellationToken = default)
    {
        var account = await _cashAccountRepository.GetByIdAsync(id, cancellationToken);
        if (account is null)
        {
            return new CashNotFoundError(id);
        }

        if (isActive)
            account.Activate();
        else
            account.Deactivate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    #endregion Public Methods
}