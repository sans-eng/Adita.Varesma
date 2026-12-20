using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Finance.Bills;
using Adita.Varesma.Domain.Finance.CashAccounts;
using Adita.Varesma.Domain.Finance.Payments;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Application.Finance.Payments;

internal sealed class PaymentVerifiedEventHandler : IDomainEventHandler<PaymentVerifiedEvent>
{
    #region Private Fields

    private readonly IRepository<Bill> _billRepository;
    private readonly IRepository<CashAccount> _cashAccountRepository;
    private readonly IRepository<CashBookEntry> _cashBookRepository;

    #endregion Private Fields

    #region Constructors

    public PaymentVerifiedEventHandler(
        IRepository<Bill> billRepository,
        IRepository<CashAccount> cashAccountRepository,
        IRepository<CashBookEntry> cashBookRepository)
    {
        _billRepository = billRepository;
        _cashAccountRepository = cashAccountRepository;
        _cashBookRepository = cashBookRepository;
    }

    #endregion Constructors

    #region Public Methods

    public async Task HandleAsync(PaymentVerifiedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var bill = await _billRepository.GetByIdAsync(domainEvent.BillId, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.BillNotFoundOnPaymentVerified, DomainExceptionCodes.BillNotFound);

        var cashAccount = await _cashAccountRepository.GetByIdAsync(domainEvent.CashAccountId, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.CashNotFoundOnPaymentVerified, DomainExceptionCodes.CashNotFound);

        bill.ApplyPayment(domainEvent.Amount);
        cashAccount.Deposit(domainEvent.Amount);

        _cashBookRepository.Add(new CashBookEntry(
            cashAccount.Id,
            TransactionType.Income,
            domainEvent.Amount,
            cashAccount.CurrentBalance,
            $"Pembayaran tagihan {bill.BillNumber} - {bill.Title}",
            bill.BillNumber));
    }

    #endregion Public Methods
}