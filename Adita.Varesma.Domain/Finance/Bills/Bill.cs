using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Domain.Finance.Bills
{
    public class Bill : AggregateRoot<Guid>
    {
        #region Constructors
        private Bill() { }

        public Bill(
            Guid householdId,
            string billNumber,
            string title,
            int periodMonth,
            int periodYear,
            decimal amount,
            DateOnly dueDate,
            Guid? recurringBillId = null) : base(Guid.CreateVersion7())
        {
            if (householdId == Guid.Empty)
                throw new DomainException(DomainErrorMessages.BillInvalidHousehold, DomainErrorCodes.BillInvalidHousehold);

            if (string.IsNullOrWhiteSpace(billNumber))
                throw new DomainException(DomainErrorMessages.BillEmptyNumber, DomainErrorCodes.BillEmptyNumber);

            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException(DomainErrorMessages.BillEmptyTitle, DomainErrorCodes.BillEmptyTitle);

            if (periodMonth is < 1 or > 12)
                throw new DomainException(DomainErrorMessages.BillInvalidPeriodMonth, DomainErrorCodes.BillInvalidPeriodMonth);

            if (amount <= 0)
                throw new DomainException(DomainErrorMessages.BillInvalidAmount, DomainErrorCodes.BillInvalidAmount);

            HouseholdId = householdId;
            RecurringBillId = recurringBillId;
            BillNumber = billNumber.Trim();
            Title = title.Trim();
            PeriodMonth = periodMonth;
            PeriodYear = periodYear;
            Amount = amount;
            PaidAmount = 0;
            DueDate = dueDate;
            Status = BillStatus.Unpaid;

            AddDomainEvent(new BillCreatedEvent(Id, HouseholdId, BillNumber, Title, Amount, DueDate));
        }
        #endregion Constructors

        #region Public properties
        public Guid HouseholdId { get; private set; }
        public Guid? RecurringBillId { get; private set; }
        public string BillNumber { get; private set; } = null!;
        public string Title { get; private set; } = null!;
        public int PeriodMonth { get; private set; }
        public int PeriodYear { get; private set; }
        public decimal Amount { get; private set; }
        public decimal PaidAmount { get; private set; }
        public DateOnly DueDate { get; private set; }
        public BillStatus Status { get; private set; }
        public DateTime? OverdueMarkedAtUtc { get; private set; }

        public decimal RemainingAmount => Amount - PaidAmount;
        #endregion Public properties

        #region Public methods
        public void ApplyPayment(decimal paymentAmount)
        {
            if (Status is BillStatus.Paid or BillStatus.Cancelled)
                throw new DomainException(DomainErrorMessages.BillAlreadyClosed, DomainErrorCodes.BillAlreadyClosed);

            if (paymentAmount <= 0)
                throw new DomainException(DomainErrorMessages.BillInvalidPaymentAmount, DomainErrorCodes.BillInvalidPaymentAmount);

            if (PaidAmount + paymentAmount > Amount)
                throw new DomainException(DomainErrorMessages.BillOverpayment, DomainErrorCodes.BillOverpayment);

            PaidAmount += paymentAmount;
            Status = PaidAmount == Amount ? BillStatus.Paid : BillStatus.PartiallyPaid;
        }

        public void Cancel()
        {
            if (Status == BillStatus.Cancelled)
                throw new DomainException(DomainErrorMessages.BillAlreadyCancelled, DomainErrorCodes.BillAlreadyCancelled);

            if (PaidAmount > 0)
                throw new DomainException(DomainErrorMessages.BillHasPayments, DomainErrorCodes.BillHasPayments);

            Status = BillStatus.Cancelled;
        }

        public bool MarkOverdue(DateOnly today)
        {
            if (OverdueMarkedAtUtc.HasValue || Status is BillStatus.Paid or BillStatus.Cancelled || DueDate >= today)
                return false;

            OverdueMarkedAtUtc = DateTime.UtcNow;

            AddDomainEvent(new BillOverdueEvent(Id, HouseholdId, BillNumber, Title, RemainingAmount, DueDate));
            return true;
        }
        #endregion Public methods
    }
}
