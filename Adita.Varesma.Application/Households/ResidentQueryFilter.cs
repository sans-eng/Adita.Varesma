using Adita.Varesma.Domain.Households;

namespace Adita.Varesma.Application.Households;

public sealed record ResidentQueryFilter(
    int Page = 1,
    int PageSize = 10,
    Guid? HouseholdId = null,
    FamilyRole? Role = null,
    Gender? Gender = null,
    ResidentStatus? Status = null,
    string? FullName = null,
    string? NationalId = null,
    string? Search = null);