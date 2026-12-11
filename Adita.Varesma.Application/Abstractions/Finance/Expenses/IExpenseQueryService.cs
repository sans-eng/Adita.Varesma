using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Finance.Expenses;

namespace Adita.Varesma.Application.Abstractions.Finance.Expenses;

public interface IExpenseQueryService
{
    #region Methods

    Task<PagedResult<ExpenseListItemDto>> GetPagedAsync(
        ExpenseQueryFilter filter,
        CancellationToken cancellationToken = default);

    #endregion Methods
}