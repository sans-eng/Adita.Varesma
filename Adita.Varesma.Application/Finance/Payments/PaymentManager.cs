using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Finance.Payments;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Finance.Bills;
using Adita.Varesma.Domain.Finance.CashAccounts;
using Adita.Varesma.Domain.Finance.Payments;
using Adita.Varesma.Domain.Resources;
using MediatR;

namespace Adita.Varesma.Application.Finance.Payments;

public sealed class PaymentManager(
    IRepository<Payment> paymentRepository,
    IRepository<Bill> billRepository,
    IRepository<CashAccount> cashAccountRepository,
    IPaymentQueryService paymentQueryService,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IPaymentManager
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

    public async Task<Outcome<Guid, PaymentError>> SubmitAsync(
        Guid billId,
        Guid cashAccountId,
        decimal amount,
        PaymentMethod method,
        string? proofImagePath,
        CancellationToken cancellationToken = default)
    {
        var bill = await _billRepository.GetByIdAsync(billId, cancellationToken);
        if(bill is null)
        {
            return new PaymentBillNotFoundError();
        }

        if (amount > bill.RemainingAmount)
        {
            return new PaymentExceedsRemainingError(bill.RemainingAmount);
        }

        var cashAccount = await _cashAccountRepository.GetByIdAsync(cashAccountId, cancellationToken);
        if(cashAccount is null)
        {
            return new PaymentCashAccountNotFoundError();
        }

        if (!cashAccount.IsActive)
            return new PaymentCashAccountInactiveError(cashAccountId);

        if (await _paymentQueryService.HasPendingPaymentForBillAsync(billId, cancellationToken))
            return new PaymentPendingExistsError(billId);

        var payment = new Payment(billId, cashAccountId, amount, method, proofImagePath);

        _paymentRepository.Add(payment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return payment.Id;
    }

    public async Task<Outcome<Unit, PaymentError>> VerifyAsync(Guid paymentId, CancellationToken cancellationToken = default)
    {
        var payment = await _paymentRepository.GetByIdAsync(paymentId, cancellationToken);
        if (payment is null)
        {
            return new PaymentNotFoundError(paymentId);
        }

        payment.Verify(_currentUser.UserId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    public async Task<Outcome<Unit, PaymentError>> RejectAsync(Guid paymentId, string reason, CancellationToken cancellationToken = default)
    {
        var payment = await _paymentRepository.GetByIdAsync(paymentId, cancellationToken);
        if (payment is null)
        {
            return new PaymentNotFoundError(paymentId);
        }

        payment.Reject(reason);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    #endregion Public Methods
}