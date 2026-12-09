using Adita.Varesma.Application.Abstractions;

namespace Adita.Varesma.Application.Finance.Expenses;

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