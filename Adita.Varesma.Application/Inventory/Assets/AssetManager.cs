using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Inventory.Assets;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Inventory.Assets;
using Adita.Varesma.Domain.Resources;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Assets;

public sealed class AssetManager(
    IRepository<Asset> assetRepository,
    IAssetQueryService assetQueryService,
    IUnitOfWork unitOfWork) : IAssetManager
{
    #region Private Fields

    private readonly IRepository<Asset> _assetRepository = assetRepository;
    private readonly IAssetQueryService _assetQueryService = assetQueryService;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Guid, AssetError>> CreateAsync(
        string code,
        string name,
        AssetCategory category,
        int totalQuantity,
        string? storageLocation = null,
        bool isBorrowable = true,
        string? photoPath = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedCode = code.Trim().ToUpperInvariant();

        if (await _assetQueryService.ExistsByCodeAsync(normalizedCode, null, cancellationToken))
        {
            return new AssetDuplicateCodeError(normalizedCode);

        }

        var asset = new Asset(
            normalizedCode,
            name,
            category,
            totalQuantity,
            storageLocation,
            isBorrowable,
            photoPath);

        _assetRepository.Add(asset);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return asset.Id;
    }

    public async Task<Outcome<Unit, AssetError>> UpdateInfoAsync(
        Guid id,
        string name,
        AssetCategory category,
        string? storageLocation,
        bool isBorrowable,
        string? photoPath,
        CancellationToken cancellationToken = default)
    {
        var asset = await _assetRepository.GetByIdAsync(id, cancellationToken);

        if(asset is null)
        {
            return new AssetNotFoundError(id);
        }

        asset.UpdateInfo(name, category, storageLocation, isBorrowable, photoPath);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    #endregion Public Methods
}