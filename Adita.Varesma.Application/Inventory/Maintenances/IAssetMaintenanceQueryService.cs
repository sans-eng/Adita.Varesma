using Adita.Varesma.Application.Abstractions;

namespace Adita.Varesma.Application.Inventory.Maintenances;

public interface IAssetMaintenanceQueryService
{
    #region Methods

    Task<PagedResult<AssetMaintenanceListItemDto>> GetPagedAsync(
        int page,
        int pageSize,
        Guid? assetId = null,
        CancellationToken cancellationToken = default);

    #endregion Methods
}