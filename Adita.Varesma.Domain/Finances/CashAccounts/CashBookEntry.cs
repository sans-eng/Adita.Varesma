using Adita.Varesma.Domain.Primitives;

namespace Adita.Varesma.Domain.Finances.CashAccounts
{
    public class CashBookEntry : Entity<Guid>
    {
        #region Constructors
        private CashBookEntry() { }

        public CashBookEntry(
            Guid cashAccountId,
            TransactionType type,
            decimal amount,
            decimal balanceAfter,
            string description,
            string? referenceCode = null)
        {
            if (cashAccountId == Guid.Empty)
                throw new DomainException("Akun kas wajib dipilih.", "CASHBOOK.INVALID_ACCOUNT");

            if (amount <= 0)
                throw new DomainException("Nominal mutasi harus lebih dari 0.", "CASHBOOK.INVALID_AMOUNT");

            if (string.IsNullOrWhiteSpace(description))
                throw new DomainException("Keterangan mutasi wajib diisi.", "CASHBOOK.EMPTY_DESCRIPTION");

            CashAccountId = cashAccountId;
            Type = type;
            Amount = amount;
            BalanceAfter = balanceAfter;
            Description = description.Trim();
            ReferenceCode = string.IsNullOrWhiteSpace(referenceCode) ? null : referenceCode.Trim();
            TransactionDateUtc = DateTime.UtcNow;
        }
        #endregion Constructors

        #region Public properties
        public Guid CashAccountId { get; private set; }
        public TransactionType Type { get; private set; }
        public decimal Amount { get; private set; }
        public decimal BalanceAfter { get; private set; }
        public string Description { get; private set; } = null!;
        public string? ReferenceCode { get; private set; }
        public DateTime TransactionDateUtc { get; private set; }
        #endregion Public properties
    }
}
