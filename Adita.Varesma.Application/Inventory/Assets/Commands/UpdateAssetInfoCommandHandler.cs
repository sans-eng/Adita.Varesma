using Adita.Varesma.Application.Inventory.Assets;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Assets.Commands;

public sealed class UpdateAssetInfoCommandHandler(
    AssetManager assetManager)
    : IRequestHandler<UpdateAssetInfoCommand>
{
    #region Private Fields

    private readonly AssetManager _assetManager = assetManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        UpdateAssetInfoCommand request,
        CancellationToken cancellationToken)
    {
        await _assetManager.UpdateInfoAsync(
            request.Id,
            request.Name,
            request.Category,
            request.StorageLocation,
            request.IsBorrowable,
            request.PhotoPath,
            cancellationToken);
    }

    #endregion Public Methods
}