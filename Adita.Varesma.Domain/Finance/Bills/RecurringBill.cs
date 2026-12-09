using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Domain.Finance.Bills
{
    public class RecurringBill : Entity<Guid>
    {
        #region Constructors
        private RecurringBill() { }

        public RecurringBill(string title, decimal defaultAmount, int dueDayOfMonth)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException(DomainMessages.RecurringBillEmptyTitle, DomainExceptionCodes.RecurringBillEmptyTitle);

            if (defaultAmount <= 0)
                throw new DomainException(DomainMessages.RecurringBillInvalidAmount, DomainExceptionCodes.RecurringBillInvalidAmount);

            if (dueDayOfMonth is < 1 or > 28)
                throw new DomainException(DomainMessages.RecurringBillInvalidDueDay, DomainExceptionCodes.RecurringBillInvalidDueDay);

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
                throw new DomainException(DomainMessages.RecurringBillEmptyTitle, DomainExceptionCodes.RecurringBillEmptyTitle);

            if (defaultAmount <= 0)
                throw new DomainException(DomainMessages.RecurringBillInvalidAmount, DomainExceptionCodes.RecurringBillInvalidAmount);

            if (dueDayOfMonth is < 1 or > 28)
                throw new DomainException(DomainMessages.RecurringBillInvalidDueDay, DomainExceptionCodes.RecurringBillInvalidDueDay);

            Title = title.Trim();
            DefaultAmount = defaultAmount;
            DueDayOfMonth = dueDayOfMonth;
        }

        public void Deactivate() => IsActive = false;

        public void Activate() => IsActive = true;
        #endregion Public methods
    }
}
