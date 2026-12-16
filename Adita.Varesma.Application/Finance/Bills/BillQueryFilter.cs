using Adita.Varesma.Application.Abstractions.Pagination;
using Adita.Varesma.Domain.Finance.Bills;

namespace Adita.Varesma.Application.Finance.Bills;

public sealed record BillQueryFilter(
    int Page = 1,
    int PageSize = 10,
    Guid? HouseholdId = null,
    Guid? RecurringBillId = null,
    bool? IsRecurring = null,
    string? BillNumber = null,
    string? Title = null,
    int? PeriodMonth = null,
    int? PeriodYear = null,
    BillStatus? Status = null,
    DateOnly? DueDateFrom = null,
    DateOnly? DueDateTo = null,
    decimal? MinAmount = null,
    decimal? MaxAmount = null,
    string? Search = null) : IPaginatedFilter;