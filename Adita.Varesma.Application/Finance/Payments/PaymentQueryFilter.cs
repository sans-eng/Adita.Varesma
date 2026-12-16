using Adita.Varesma.Application.Abstractions.Pagination;
using Adita.Varesma.Domain.Finance.Payments;

namespace Adita.Varesma.Application.Finance.Payments;

public sealed record PaymentQueryFilter(
    int Page = 1,
    int PageSize = 10,
    Guid? BillId = null,
    Guid? HouseholdId = null,
    Guid? CashAccountId = null,
    PaymentMethod? Method = null,
    PaymentStatus? Status = null,
    DateTime? PaidFromUtc = null,
    DateTime? PaidToUtc = null,
    decimal? MinAmount = null,
    decimal? MaxAmount = null,
    bool? HasProof = null) : IPaginatedFilter;