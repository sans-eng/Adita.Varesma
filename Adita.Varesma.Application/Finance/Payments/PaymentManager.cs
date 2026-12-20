using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Finance.Payments;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Finance.Bills;
using Adita.Varesma.Domain.Finance.CashAccounts;
using Adita.Varesma.Domain.Finance.Payments;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Application.Finance.Payments;

public sealed class PaymentManager(
    IRepository<Payment> paymentRepository,
    IRepository<Bill> billRepository,
    IRepository<CashAccount> cashAccountRepository,
    IPaymentQueryService paymentQueryService,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork)
{
    #region Private Fields

    private readonly IRepository<Payment> _paymentRepository = paymentRepository;
    private readonly IRepository<Bill> _billRepository = billRepository;
    private readonly IRepository<CashAccount> _cashAccountRepository = cashAccountRepository;
    private readonly IPaymentQueryService _paymentQueryService = paymentQueryService;
    private readonly ICurrentUser _currentUser = currentUser;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    #endregion Private Fields

    #region Public Methods

    public async Task<Guid> SubmitAsync(
        Guid billId,
        Guid cashAccountId,
        decimal amount,
        PaymentMethod method,
        string? proofImagePath,
        CancellationToken cancellationToken = default)
    {
        var bill = await _billRepository.GetByIdAsync(billId, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.BillNotFoundOnPayment, DomainExceptionCodes.BillNotFound);

        if (amount > bill.RemainingAmount)
            throw new DomainException(DomainErrorMessages.PaymentExceedsRemaining, DomainExceptionCodes.PaymentExceedsRemaining);

        var cashAccount = await _cashAccountRepository.GetByIdAsync(cashAccountId, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.CashNotFound, DomainExceptionCodes.CashNotFound);

        if (!cashAccount.IsActive)
            throw new DomainException(DomainErrorMessages.CashInactiveDestinationAccount, DomainExceptionCodes.CashInactiveAccount);

        if (await _paymentQueryService.HasPendingPaymentForBillAsync(billId, cancellationToken))
            throw new DomainException(DomainErrorMessages.PaymentPendingExists, DomainExceptionCodes.PaymentPendingExists);

        var payment = new Payment(billId, cashAccountId, amount, method, proofImagePath);

        _paymentRepository.Add(payment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return payment.Id;
    }

    public async Task VerifyAsync(Guid paymentId, CancellationToken cancellationToken = default)
    {
        var payment = await _paymentRepository.GetByIdAsync(paymentId, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.PaymentNotFound, DomainExceptionCodes.PaymentNotFound);

        payment.Verify(_currentUser.UserId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RejectAsync(Guid paymentId, string reason, CancellationToken cancellationToken = default)
    {
        var payment = await _paymentRepository.GetByIdAsync(paymentId, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.PaymentNotFound, DomainExceptionCodes.PaymentNotFound);

        payment.Reject(reason);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion Public Methods
}