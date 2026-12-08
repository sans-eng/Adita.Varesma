using Adita.Varesma.Domain.Primitives;

namespace Adita.Varesma.Domain.Finances.Payments
{
    public class Payment : AggregateRoot<int>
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
                throw new DomainException("Tagihan wajib dipilih.", "PAYMENT.INVALID_BILL");

            if (cashAccountId == Guid.Empty)
                throw new DomainException("Akun kas tujuan wajib dipilih.", "PAYMENT.INVALID_CASH_ACCOUNT");

            if (amount <= 0)
                throw new DomainException("Nominal pembayaran harus lebih dari 0.", "PAYMENT.INVALID_AMOUNT");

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
                throw new DomainException("ID verifikator tidak valid.", "PAYMENT.INVALID_VERIFIER");

            if (Status != PaymentStatus.PendingVerification)
                throw new DomainException("Hanya pembayaran berstatus menunggu verifikasi yang bisa disetujui.", "PAYMENT.INVALID_STATUS");

            Status = PaymentStatus.Verified;
            VerifiedByUserId = verifierUserId;

            AddDomainEvent(new PaymentVerifiedEvent(Id, BillId, CashAccountId, Amount, DateTime.UtcNow));
        }

        public void Reject(string reason)
        {
            if (Status != PaymentStatus.PendingVerification)
                throw new DomainException("Status pembayaran tidak valid untuk ditolak.", "PAYMENT.INVALID_STATUS");

            if (string.IsNullOrWhiteSpace(reason))
                throw new DomainException("Alasan penolakan wajib diisi.", "PAYMENT.EMPTY_REJECTION_REASON");

            Status = PaymentStatus.Rejected;
            RejectionReason = reason.Trim();
        }
    }
        #endregion Public methods
}
}

