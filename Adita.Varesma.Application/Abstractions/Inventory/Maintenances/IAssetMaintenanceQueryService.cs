using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Inventory.Maintenances;

namespace Adita.Varesma.Application.Abstractions.Inventory.Maintenances;

public interface IAssetMaintenanceQueryService
{
    #region Methods

    Task<PagedResult<AssetMaintenanceListItemDto>> GetPagedAsync(
        AssetMaintenanceQueryFilter filter,
        CancellationToken cancellationToken = default);

    #endregion Methods
}