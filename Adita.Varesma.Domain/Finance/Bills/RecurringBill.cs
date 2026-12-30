using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Domain.Finance.Bills
{
    public class RecurringBill : Entity<Guid>
    {
        #region Constructors
        private RecurringBill() { }

        public RecurringBill(string title, decimal defaultAmount, int dueDayOfMonth) : base(Guid.CreateVersion7())
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException(DomainErrorMessages.RecurringBillEmptyTitle, DomainErrorCodes.RecurringBillEmptyTitle);

            if (defaultAmount <= 0)
                throw new DomainException(DomainErrorMessages.RecurringBillInvalidAmount, DomainErrorCodes.RecurringBillInvalidAmount);

            if (dueDayOfMonth is < 1 or > 28)
                throw new DomainException(DomainErrorMessages.RecurringBillInvalidDueDay, DomainErrorCodes.RecurringBillInvalidDueDay);

            Title = title.Trim();
            DefaultAmount = defaultAmount;
            DueDayOfMonth = dueDayOfMonth;
            IsActive = true;
        }
        #endregion Constructors

        #region Public properties
        public string Title { get; private set; } = null!;
        public decimal DefaultAmount { get; private set; }
        public int DueDayOfMonth { get; private set; }
        public bool IsActive { get; private set; }
        #endregion Public properties

        #region Public methods
        public void Update(string title, decimal defaultAmount, int dueDayOfMonth)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException(DomainErrorMessages.RecurringBillEmptyTitle, DomainErrorCodes.RecurringBillEmptyTitle);

            if (defaultAmount <= 0)
                throw new DomainException(DomainErrorMessages.RecurringBillInvalidAmount, DomainErrorCodes.RecurringBillInvalidAmount);

            if (dueDayOfMonth is < 1 or > 28)
                throw new DomainException(DomainErrorMessages.RecurringBillInvalidDueDay, DomainErrorCodes.RecurringBillInvalidDueDay);

            Title = title.Trim();
            DefaultAmount = defaultAmount;
            DueDayOfMonth = dueDayOfMonth;
        }

        public void Deactivate() => IsActive = false;

        public void Activate() => IsActive = true;
        #endregion Public methods
    }
}
