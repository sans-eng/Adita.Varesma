using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Domain.Finance.CashAccounts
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
            string? referenceCode = null) : base(Guid.CreateVersion7())
        {
            if (cashAccountId == Guid.Empty)
                throw new DomainException(DomainErrorMessages.CashBookInvalidAccount, DomainErrorCodes.CashBookInvalidAccount);

            if (amount <= 0)
                throw new DomainException(DomainErrorMessages.CashBookInvalidAmount, DomainErrorCodes.CashBookInvalidAmount);

            if (string.IsNullOrWhiteSpace(description))
                throw new DomainException(DomainErrorMessages.CashBookEmptyDescription, DomainErrorCodes.CashBookEmptyDescription);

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
