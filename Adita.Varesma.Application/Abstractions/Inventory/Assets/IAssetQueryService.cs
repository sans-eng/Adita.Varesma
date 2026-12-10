using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Inventory.Assets;
using Adita.Varesma.Domain.Inventory.Assets;

namespace Adita.Varesma.Application.Abstractions.Inventory.Assets;

public interface IAssetQueryService
{
    #region Methods

    Task<PagedResult<AssetListItemDto>> GetPagedAsync(
        int page,
        int pageSize,
        AssetCategory? category = null,
        bool? onlyBorrowable = null,
        string? search = null,
        CancellationToken cancellationToken = default);

    Task<AssetListItemDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null, CancellationToken cancellationToken = default);

    #endregion Methods
}