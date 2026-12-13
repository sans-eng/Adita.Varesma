using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Inventory.Maintenances;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Inventory.Assets;
using Adita.Varesma.Domain.Inventory.Maintenances;

namespace Adita.Varesma.Application.Inventory.Maintenances;

public class AssetMaintenanceQueryService(
    IRepository<AssetMaintenance> maintenanceRepository,
    IRepository<Asset> assetRepository) : IAssetMaintenanceQueryService
{
    #region Private fields

    private readonly IRepository<AssetMaintenance> _maintenanceRepository = maintenanceRepository;
    private readonly IRepository<Asset> _assetRepository = assetRepository;

    #endregion Private fields

    #region Public methods

    public async Task<PagedResult<AssetMaintenanceListItemDto>> GetPagedAsync(
        AssetMaintenanceQueryFilter filter,
        CancellationToken cancellationToken = default)
    {
        var predicate = PredicateBuilder.True<AssetMaintenance>();

        if (filter.AssetId.HasValue)
        {
            predicate = predicate.And(x => x.AssetId == filter.AssetId.Value);
        }

        if (filter.Type.HasValue)
        {
            predicate = predicate.And(x => x.Type == filter.Type.Value);
        }

        if (filter.RecordedByUserId.HasValue)
        {
            predicate = predicate.And(x => x.RecordedByUserId == filter.RecordedByUserId.Value);
        }

        if (filter.MaintenanceDateFrom.HasValue)
        {
            predicate = predicate.And(x => x.MaintenanceDate >= filter.MaintenanceDateFrom.Value);
        }

        if (filter.MaintenanceDateTo.HasValue)
        {
            predicate = predicate.And(x => x.MaintenanceDate <= filter.MaintenanceDateTo.Value);
        }

        if (filter.MinCost.HasValue)
        {
            predicate = predicate.And(x => x.Cost >= filter.MinCost.Value);
        }

        if (filter.MaxCost.HasValue)
        {
            predicate = predicate.And(x => x.Cost <= filter.MaxCost.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Description))
        {
            var descTerm = filter.Description.Trim();
            predicate = predicate.And(x => x.Description.Contains(descTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            predicate = predicate.And(x => x.Description.Contains(searchTerm));
        }

        var pagedMaintenances = await _maintenanceRepository.GetPagedAsync(
            page: filter.Page,
            pageSize: filter.PageSize,
            selector: x => new
            {
                x.Id,
                x.AssetId,
                x.Type,
                x.Quantity,
                x.Cost,
                x.Description,
                x.MaintenanceDate
            },
            predicate: predicate,
            orderBy: q => q.OrderByDescending(x => x.MaintenanceDate),
            cancellationToken: cancellationToken);

        var assetIds = pagedMaintenances.Items
            .Select(x => x.AssetId)
            .Distinct()
            .ToList();

        var assetMap = assetIds.Count == 0
            ? []
            : (await _assetRepository.GetPagedAsync(
                page: 1,
                pageSize: assetIds.Count,
                selector: a => new
                {
                    a.Id,
                    a.Code,
                    a.Name
                },
                predicate: a => assetIds.Contains(a.Id),
                cancellationToken: cancellationToken)).Items
                .ToDictionary(a => a.Id);

        var items = pagedMaintenances.Items
            .Select(x =>
            {
                assetMap.TryGetValue(x.AssetId, out var asset);

                return new AssetMaintenanceListItemDto(
                    x.Id,
                    x.AssetId,
                    asset?.Code ?? "-",
                    asset?.Name ?? "-",
                    x.Type,
                    x.Quantity,
                    x.Cost,
                    x.Description,
                    x.MaintenanceDate);
            })
            .ToList();

        return new PagedResult<AssetMaintenanceListItemDto>(
            items,
            pagedMaintenances.TotalCount,
            pagedMaintenances.Page,
            pagedMaintenances.PageSize);
    }

    #endregion Public methods
}