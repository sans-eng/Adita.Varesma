using Adita.Varesma.Domain.Households;
using Adita.Varesma.Domain.Primitives;

namespace Adita.Varesma.Domain.Finances.Bills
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
                throw new DomainException("Rumah tangga wajib dipilih.", "BILL.INVALID_HOUSEHOLD");

            if (string.IsNullOrWhiteSpace(billNumber))
                throw new DomainException("Nomor tagihan wajib diisi.", "BILL.EMPTY_NUMBER");

            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("Judul tagihan wajib diisi.", "BILL.EMPTY_TITLE");

            if (periodMonth is < 1 or > 12)
                throw new DomainException("Bulan periode tagihan tidak valid.", "BILL.INVALID_PERIOD_MONTH");

            if (amount <= 0)
                throw new DomainException("Nominal tagihan harus lebih dari 0.", "BILL.INVALID_AMOUNT");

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
                throw new DomainException("Tagihan sudah lunas atau dibatalkan.", "BILL.ALREADY_CLOSED");

            if (paymentAmount <= 0)
                throw new DomainException("Nominal pembayaran harus lebih dari 0.", "BILL.INVALID_PAYMENT_AMOUNT");

            if (PaidAmount + paymentAmount > Amount)
                throw new DomainException("Total pembayaran melebihi sisa tagihan.", "BILL.OVERPAYMENT");

            PaidAmount += paymentAmount;
            Status = PaidAmount == Amount ? BillStatus.Paid : BillStatus.PartiallyPaid;
        }

        public void Cancel()
        {
            if (Status == BillStatus.Cancelled)
                throw new DomainException("Tagihan sudah dibatalkan sebelumnya.", "BILL.ALREADY_CANCELLED");

            if (PaidAmount > 0)
                throw new DomainException("Tagihan yang sudah memiliki pembayaran tidak bisa dibatalkan.", "BILL.HAS_PAYMENTS");

            Status = BillStatus.Cancelled;
        }
        #endregion Public methods
    }
}
