using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Inventory.Assets;

namespace Adita.Varesma.Application.Abstractions.Inventory.Assets;

public interface IAssetQueryService
{
    #region Methods

    Task<PagedResult<AssetListItemDto>> GetPagedAsync(
        AssetQueryFilter filter,
        CancellationToken cancellationToken = default);

    Task<AssetListItemDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByCodeAsync(
        string code,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default);

    #endregion Methods
}