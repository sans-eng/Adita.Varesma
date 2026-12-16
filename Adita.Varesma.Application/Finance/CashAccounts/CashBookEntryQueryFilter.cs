using Adita.Varesma.Application.Abstractions.Pagination;
using Adita.Varesma.Domain.Finance.CashAccounts;

namespace Adita.Varesma.Application.Finance.CashAccounts;

public sealed record CashBookEntryQueryFilter(
    int Page = 1,
    int PageSize = 10,
    Guid? CashAccountId = null,
    TransactionType? Type = null,
    DateTime? FromUtc = null,
    DateTime? ToUtc = null,
    decimal? MinAmount = null,
    decimal? MaxAmount = null,
    string? ReferenceCode = null,
    string? Description = null,
    string? Search = null) : IPaginatedFilter;