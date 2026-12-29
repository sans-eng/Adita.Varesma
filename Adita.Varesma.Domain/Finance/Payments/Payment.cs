using Adita.Varesma.Domain.Common;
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
            string? proofImagePath = null) : base(Guid.CreateVersion7())
        {
            if (billId == Guid.Empty)
                throw new DomainException(DomainErrorMessages.PaymentInvalidBill, DomainErrorCodes.PaymentInvalidBill);

            if (cashAccountId == Guid.Empty)
                throw new DomainException(DomainErrorMessages.PaymentInvalidCashAccount, DomainErrorCodes.PaymentInvalidCashAccount);

            if (amount <= 0)
                throw new DomainException(DomainErrorMessages.PaymentInvalidAmount, DomainErrorCodes.PaymentInvalidAmount);

            BillId = billId;
            CashAccountId = cashAccountId;
            Amount = amount;
            Method = method;
            ProofImagePath = string.IsNullOrWhiteSpace(proofImagePath) ? null : proofImagePath.Trim();
            PaidAtUtc = DateTime.UtcNow;
            Status = PaymentStatus.PendingVerification;

            AddDomainEvent(new PaymentSubmittedEvent(Id, BillId, Amount));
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
                throw new DomainException(DomainErrorMessages.PaymentInvalidVerifier, DomainErrorCodes.PaymentInvalidVerifier);

            if (Status != PaymentStatus.PendingVerification)
                throw new DomainException(DomainErrorMessages.PaymentInvalidStatus, DomainErrorCodes.PaymentInvalidStatus);

            Status = PaymentStatus.Verified;
            VerifiedByUserId = verifierUserId;

            AddDomainEvent(new PaymentVerifiedEvent(Id, BillId, CashAccountId, Amount));
        }

        public void Reject(string reason)
        {
            if (Status != PaymentStatus.PendingVerification)
                throw new DomainException(DomainErrorMessages.PaymentInvalidStatus, DomainErrorCodes.PaymentInvalidStatus);

            if (string.IsNullOrWhiteSpace(reason))
                throw new DomainException(DomainErrorMessages.PaymentEmptyRejectionReason, DomainErrorCodes.PaymentEmptyRejectionReason);

            Status = PaymentStatus.Rejected;
            RejectionReason = reason.Trim();

            AddDomainEvent(new PaymentRejectedEvent(Id, BillId, Amount, RejectionReason));
        }
    }
        #endregion Public methods
}

