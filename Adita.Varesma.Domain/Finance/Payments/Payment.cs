using Adita.Varesma.Domain.Finance.Payments;
using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Domain.Finance.Payments
{
    public class Payment : AggregateRoot<Guid>
    {
        #region Constructors
        private Payment() { }

        public Payment(
            Guid billId,
            Guid cashAccountId,
            decimal amount,
            PaymentMethod method,
            string? proofImagePath = null)
        {
            if (billId == Guid.Empty)
                throw new DomainException(DomainMessages.PaymentInvalidBill, DomainExceptionCodes.PaymentInvalidBill);

            if (cashAccountId == Guid.Empty)
                throw new DomainException(DomainMessages.PaymentInvalidCashAccount, DomainExceptionCodes.PaymentInvalidCashAccount);

            if (amount <= 0)
                throw new DomainException(DomainMessages.PaymentInvalidAmount, DomainExceptionCodes.PaymentInvalidAmount);

            BillId = billId;
            CashAccountId = cashAccountId;
            Amount = amount;
            Method = method;
            ProofImagePath = string.IsNullOrWhiteSpace(proofImagePath) ? null : proofImagePath.Trim();
            PaidAtUtc = DateTime.UtcNow;
            Status = PaymentStatus.PendingVerification;
        }
        #endregion Constructors

        #region Public properties
        public Guid BillId { get; private set; }
        public Guid CashAccountId { get; private set; }
        public decimal Amount { get; private set; }
        public PaymentMethod Method { get; private set; }
        public PaymentStatus Status { get; private set; }
        public string? ProofImagePath { get; private set; }
        public string? RejectionReason { get; private set; }
        public DateTime PaidAtUtc { get; private set; }
        public Guid? VerifiedByUserId { get; private set; }
        #endregion Public properties

        #region Public methods
        public void Verify(Guid verifierUserId)
        {
            if (verifierUserId == Guid.Empty)
                throw new DomainException(DomainMessages.PaymentInvalidVerifier, DomainExceptionCodes.PaymentInvalidVerifier);

            if (Status != PaymentStatus.PendingVerification)
                throw new DomainException(DomainMessages.PaymentInvalidStatusForApproval, DomainExceptionCodes.PaymentInvalidStatus);

            Status = PaymentStatus.Verified;
            VerifiedByUserId = verifierUserId;

            AddDomainEvent(new PaymentVerifiedEvent(Id, BillId, CashAccountId, Amount));
        }

        public void Reject(string reason)
        {
            if (Status != PaymentStatus.PendingVerification)
                throw new DomainException(DomainMessages.PaymentInvalidStatusForRejection, DomainExceptionCodes.PaymentInvalidStatus);

            if (string.IsNullOrWhiteSpace(reason))
                throw new DomainException(DomainMessages.PaymentEmptyRejectionReason, DomainExceptionCodes.PaymentEmptyRejectionReason);

            Status = PaymentStatus.Rejected;
            RejectionReason = reason.Trim();
        }
    }
        #endregion Public methods
}

