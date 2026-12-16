using Adita.Varesma.Application.Abstractions.Pagination;
using Adita.Varesma.Domain.Inventory.Maintenances;

namespace Adita.Varesma.Application.Inventory.Maintenances;

public sealed record AssetMaintenanceQueryFilter(
    int Page = 1,
    int PageSize = 10,
    Guid? AssetId = null,
    MaintenanceType? Type = null,
    Guid? RecordedByUserId = null,
    DateOnly? MaintenanceDateFrom = null,
    DateOnly? MaintenanceDateTo = null,
    decimal? MinCost = null,
    decimal? MaxCost = null,
    string? Description = null,
    string? Search = null) : IPaginatedFilter;