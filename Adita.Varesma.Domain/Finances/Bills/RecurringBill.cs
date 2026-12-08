using Adita.Varesma.Domain.Primitives;

namespace Adita.Varesma.Domain.Finances.Bills
{
    public class RecurringBill : Entity<Guid>
    {
        #region Constructors
        private RecurringBill() { }

        public RecurringBill(string title, decimal defaultAmount, int dueDayOfMonth)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("Judul tagihan berulang wajib diisi.", "RECURRING_BILL.EMPTY_TITLE");

            if (defaultAmount <= 0)
                throw new DomainException("Nominal tagihan harus lebih dari 0.", "RECURRING_BILL.INVALID_AMOUNT");

            if (dueDayOfMonth is < 1 or > 28)
                throw new DomainException("Tanggal jatuh tempo harus antara tanggal 1 sampai 28.", "RECURRING_BILL.INVALID_DUE_DAY");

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
                throw new DomainException("Judul tagihan berulang wajib diisi.", "RECURRING_BILL.EMPTY_TITLE");

            if (defaultAmount <= 0)
                throw new DomainException("Nominal tagihan harus lebih dari 0.", "RECURRING_BILL.INVALID_AMOUNT");

            if (dueDayOfMonth is < 1 or > 28)
                throw new DomainException("Tanggal jatuh tempo harus antara tanggal 1 sampai 28.", "RECURRING_BILL.INVALID_DUE_DAY");

            Title = title.Trim();
            DefaultAmount = defaultAmount;
            DueDayOfMonth = dueDayOfMonth;
        }

        public void Deactivate() => IsActive = false;

        public void Activate() => IsActive = true;
        #endregion Public methods
    }
}
