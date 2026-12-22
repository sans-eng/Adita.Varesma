using Adita.Varesma.Application.Abstractions.Inventory.Assets;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Inventory.Assets;
using Adita.Varesma.Domain.Inventory.Assets;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Assets.Commands;

public sealed class UpdateAssetInfoCommandHandler(
    IAssetManager assetManager)
    : IRequestHandler<UpdateAssetInfoCommand, Outcome<Unit, AssetError>>
{
    #region Private Fields

    private readonly IAssetManager _assetManager = assetManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, AssetError>> Handle(
        UpdateAssetInfoCommand request,
        CancellationToken cancellationToken)
    {
        return await _assetManager.UpdateInfoAsync(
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