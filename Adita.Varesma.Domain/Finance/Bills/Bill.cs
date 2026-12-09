using Adita.Varesma.Domain.Households;
using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Domain.Finance.Bills
{
    public class Bill : Entity<Guid>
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
            Guid? recurringBillId = null)
        {
            if (householdId == Guid.Empty)
                throw new DomainException(DomainMessages.BillInvalidHousehold, DomainExceptionCodes.BillInvalidHousehold);

            if (string.IsNullOrWhiteSpace(billNumber))
                throw new DomainException(DomainMessages.BillEmptyNumber, DomainExceptionCodes.BillEmptyNumber);

            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException(DomainMessages.BillEmptyTitle, DomainExceptionCodes.BillEmptyTitle);

            if (periodMonth is < 1 or > 12)
                throw new DomainException(DomainMessages.BillInvalidPeriodMonth, DomainExceptionCodes.BillInvalidPeriodMonth);

            if (amount <= 0)
                throw new DomainException(DomainMessages.BillInvalidAmount, DomainExceptionCodes.BillInvalidAmount);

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

        public decimal RemainingAmount => Amount - PaidAmount;
        #endregion Public properties

        #region Public methods
        public void ApplyPayment(decimal paymentAmount)
        {
            if (Status is BillStatus.Paid or BillStatus.Cancelled)
                throw new DomainException(DomainMessages.BillAlreadyClosed, DomainExceptionCodes.BillAlreadyClosed);

            if (paymentAmount <= 0)
                throw new DomainException(DomainMessages.BillInvalidPaymentAmount, DomainExceptionCodes.BillInvalidPaymentAmount);

            if (PaidAmount + paymentAmount > Amount)
                throw new DomainException(DomainMessages.BillOverpayment, DomainExceptionCodes.BillOverpayment);

            PaidAmount += paymentAmount;
            Status = PaidAmount == Amount ? BillStatus.Paid : BillStatus.PartiallyPaid;
        }

        public void Cancel()
        {
            if (Status == BillStatus.Cancelled)
                throw new DomainException(DomainMessages.BillAlreadyCancelled, DomainExceptionCodes.BillAlreadyCancelled);

            if (PaidAmount > 0)
                throw new DomainException(DomainMessages.BillHasPayments, DomainExceptionCodes.BillHasPayments);

            Status = BillStatus.Cancelled;
        }
        #endregion Public methods
    }
}
