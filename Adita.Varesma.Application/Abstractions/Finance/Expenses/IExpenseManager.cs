using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.Expenses;

namespace Adita.Varesma.Application.Abstractions.Finance.Expenses
{
    public interface IExpenseManager
    {
        #region Methods
        Task<Outcome<Guid, ExpenseError>> RecordAsync(
                Guid cashAccountId,
                string category,
                string title,
                decimal amount,
                DateOnly expenseDate,
                string? receiptImagePath = null,
                CancellationToken cancellationToken = default);
        #endregion Methods`
    }
}
