using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Finance.Expenses;

namespace Adita.Varesma.Application.Abstractions.Finance.Expenses;

public interface IExpenseQueryService
{
    #region Methods

    Task<PagedResult<ExpenseListItemDto>> GetPagedAsync(
        int page,
        int pageSize,
        Guid? cashAccountId = null,
        string? category = null,
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        CancellationToken cancellationToken = default);

    #endregion Methods
}