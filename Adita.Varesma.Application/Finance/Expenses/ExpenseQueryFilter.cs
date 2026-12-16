using Adita.Varesma.Application.Abstractions.Pagination;

namespace Adita.Varesma.Application.Finance.Expenses;

public sealed record ExpenseQueryFilter(
    int Page = 1,
    int PageSize = 10,
    Guid? CashAccountId = null,
    Guid? RecordedByUserId = null,
    string? Category = null,
    string? Title = null,
    DateOnly? FromDate = null,
    DateOnly? ToDate = null,
    decimal? MinAmount = null,
    decimal? MaxAmount = null,
    bool? HasReceipt = null,
    string? Search = null) : IPaginatedFilter;