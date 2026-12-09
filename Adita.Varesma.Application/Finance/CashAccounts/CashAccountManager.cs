using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Finance.CashAccounts;
using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Application.Finance.CashAccounts;

public sealed class CashAccountManager
{
    #region Private Fields

    private readonly IRepository<CashAccount> _cashAccountRepository;
    private readonly IRepository<CashBookEntry> _cashBookRepository;
    private readonly IUnitOfWork _unitOfWork;

    #endregion Private Fields

    #region Constructors

    public CashAccountManager(
        IRepository<CashAccount> cashAccountRepository,
        IRepository<CashBookEntry> cashBookRepository,
        IUnitOfWork unitOfWork)
    {
        _cashAccountRepository = cashAccountRepository;
        _cashBookRepository = cashBookRepository;
        _unitOfWork = unitOfWork;
    }

    #endregion Constructors

    #region Public Methods

    public async Task<Guid> CreateAsync(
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

    public async Task UpdateInfoAsync(
        Guid id,
        string name,
        string? accountNumber,
        CancellationToken cancellationToken = default)
    {
        var account = await _cashAccountRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(DomainMessages.CashNotFound, DomainExceptionCodes.CashNotFound);

        account.UpdateInfo(name, accountNumber);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RecordManualAdjustmentAsync(
        Guid cashAccountId,
        TransactionType type,
        decimal amount,
        string description,
        string? referenceCode = null,
        CancellationToken cancellationToken = default)
    {
        var account = await _cashAccountRepository.GetByIdAsync(cashAccountId, cancellationToken)
            ?? throw new DomainException(DomainMessages.CashNotFound, DomainExceptionCodes.CashNotFound);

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
    }

    public async Task SetActiveStatusAsync(Guid id, bool isActive, CancellationToken cancellationToken = default)
    {
        var account = await _cashAccountRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(DomainMessages.CashNotFound, DomainExceptionCodes.CashNotFound);

        if (isActive)
            account.Activate();
        else
            account.Deactivate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion Public Methods
}