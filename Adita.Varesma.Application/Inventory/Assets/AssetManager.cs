using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Inventory.Assets;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Inventory.Assets;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Application.Inventory.Assets;

public sealed class AssetManager
{
    #region Private Fields

    private readonly IRepository<Asset> _assetRepository;
    private readonly IAssetQueryService _assetQueryService;
    private readonly IUnitOfWork _unitOfWork;

    #endregion Private Fields

    #region Constructors

    public AssetManager(
        IRepository<Asset> assetRepository,
        IAssetQueryService assetQueryService,
        IUnitOfWork unitOfWork)
    {
        _assetRepository = assetRepository;
        _assetQueryService = assetQueryService;
        _unitOfWork = unitOfWork;
    }

    #endregion Constructors

    #region Public Methods

    public async Task<Guid> CreateAsync(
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
            throw new DomainException(string.Format(DomainErrorMessages.AssetDuplicateCode, normalizedCode), DomainExceptionCodes.AssetDuplicateCode);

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

    public async Task UpdateInfoAsync(
        Guid id,
        string name,
        AssetCategory category,
        string? storageLocation,
        bool isBorrowable,
        string? photoPath,
        CancellationToken cancellationToken = default)
    {
        var asset = await _assetRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.AssetNotFound, DomainExceptionCodes.AssetNotFound);

        asset.UpdateInfo(name, category, storageLocation, isBorrowable, photoPath);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion Public Methods
}