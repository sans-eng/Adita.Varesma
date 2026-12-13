using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Inventory.Assets;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Inventory.Assets;

namespace Adita.Varesma.Application.Inventory.Assets;

public class AssetQueryService(
    IRepository<Asset> assetRepository) : IAssetQueryService
{
    #region Private fields

    private readonly IRepository<Asset> _assetRepository = assetRepository;

    #endregion Private fields

    #region Public methods

    public async Task<PagedResult<AssetListItemDto>> GetPagedAsync(
        AssetQueryFilter filter,
        CancellationToken cancellationToken = default)
    {
        var predicate = PredicateBuilder.True<Asset>();

        if (filter.Category.HasValue)
        {
            predicate = predicate.And(x => x.Category == filter.Category.Value);
        }

        if (filter.IsBorrowable.HasValue)
        {
            predicate = predicate.And(x => x.IsBorrowable == filter.IsBorrowable.Value);
        }

        if (filter.HasAvailableStock.HasValue)
        {
            predicate = filter.HasAvailableStock.Value
                ? predicate.And(x => x.AvailableQuantity > 0)
                : predicate.And(x => x.AvailableQuantity == 0);
        }

        if (filter.HasDamagedStock.HasValue)
        {
            predicate = filter.HasDamagedStock.Value
                ? predicate.And(x => x.DamagedQuantity > 0)
                : predicate.And(x => x.DamagedQuantity == 0);
        }

        if (!string.IsNullOrWhiteSpace(filter.Code))
        {
            var codeTerm = filter.Code.Trim().ToUpperInvariant();
            predicate = predicate.And(x => x.Code.Contains(codeTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            var nameTerm = filter.Name.Trim();
            predicate = predicate.And(x => x.Name.Contains(nameTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.StorageLocation))
        {
            var locationTerm = filter.StorageLocation.Trim();
            predicate = predicate.And(x =>
                x.StorageLocation != null && x.StorageLocation.Contains(locationTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            var upperSearchTerm = searchTerm.ToUpperInvariant();
            predicate = predicate.And(x =>
                x.Code.Contains(upperSearchTerm) ||
                x.Name.Contains(searchTerm) ||
                (x.StorageLocation != null && x.StorageLocation.Contains(searchTerm)));
        }

        return await _assetRepository.GetPagedAsync(
            page: filter.Page,
            pageSize: filter.PageSize,
            selector: x => new AssetListItemDto(
                x.Id,
                x.Code,
                x.Name,
                x.Category,
                x.TotalQuantity,
                x.AvailableQuantity,
                x.DamagedQuantity,
                x.StorageLocation,
                x.IsBorrowable),
            predicate: predicate,
            orderBy: q => q
                .OrderBy(x => x.Category)
                .ThenBy(x => x.Name),
            cancellationToken: cancellationToken);
    }

    public async Task<AssetListItemDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await _assetRepository.GetPagedAsync(
            page: 1,
            pageSize: 1,
            selector: x => new AssetListItemDto(
                x.Id,
                x.Code,
                x.Name,
                x.Category,
                x.TotalQuantity,
                x.AvailableQuantity,
                x.DamagedQuantity,
                x.StorageLocation,
                x.IsBorrowable),
            predicate: x => x.Id == id,
            cancellationToken: cancellationToken);

        return result.Items.FirstOrDefault();
    }

    public async Task<bool> ExistsByCodeAsync(
        string code,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedCode = code.Trim().ToUpperInvariant();
        var predicate = PredicateBuilder.True<Asset>()
            .And(x => x.Code == normalizedCode);

        if (excludeId.HasValue)
        {
            predicate = predicate.And(x => x.Id != excludeId.Value);
        }

        return await _assetRepository.AnyAsync(predicate, cancellationToken);
    }

    #endregion Public methods
}