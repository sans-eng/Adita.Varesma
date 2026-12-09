using Adita.Varesma.Domain.Finance.Expenses;
using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Domain.Finance.Expenses
{
    public class Expense : AggregateRoot<Guid>
    {
        #region Constructors
        private Expense() { }

        public Expense(
            Guid cashAccountId,
            string category,
            string title,
            decimal amount,
            DateOnly expenseDate,
            Guid recordedByUserId,
            string? receiptImagePath = null)
        {
            if (cashAccountId == Guid.Empty)
                throw new DomainException(DomainMessages.ExpenseInvalidCashAccount, DomainExceptionCodes.ExpenseInvalidCashAccount);

            if (string.IsNullOrWhiteSpace(category))
                throw new DomainException(DomainMessages.ExpenseEmptyCategory, DomainExceptionCodes.ExpenseEmptyCategory);

            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException(DomainMessages.ExpenseEmptyTitle, DomainExceptionCodes.ExpenseEmptyTitle);

            if (amount <= 0)
                throw new DomainException(DomainMessages.CashInvalidExpenseAmount, DomainExceptionCodes.ExpenseInvalidAmount);

            if (recordedByUserId == Guid.Empty)
                throw new DomainException(DomainMessages.ExpenseInvalidRecorder, DomainExceptionCodes.ExpenseInvalidRecorder);

            CashAccountId = cashAccountId;
            Category = category.Trim();
            Title = title.Trim();
            Amount = amount;
            ExpenseDate = expenseDate;
            RecordedByUserId = recordedByUserId;
            ReceiptImagePath = string.IsNullOrWhiteSpace(receiptImagePath) ? null : receiptImagePath.Trim();

            AddDomainEvent(new ExpenseRecordedEvent(Id, CashAccountId, Amount, Title));
        }
        #endregion Constructors

        #region Public properties
        public Guid CashAccountId { get; private set; }
        public string Category { get; private set; } = null!;
        public string Title { get; private set; } = null!;
        public decimal Amount { get; private set; }
        public DateOnly ExpenseDate { get; private set; }
        public string? ReceiptImagePath { get; private set; }
        public Guid RecordedByUserId { get; private set; }
        #endregion Public properties
    }
}
