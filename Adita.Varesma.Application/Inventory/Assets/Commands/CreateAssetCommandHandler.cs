using Adita.Varesma.Application.Inventory.Assets;
using Adita.Varesma.Application.Inventory.Assets.Responses;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Assets.Commands;

public sealed class CreateAssetCommandHandler(
    AssetManager assetManager)
    : IRequestHandler<CreateAssetCommand, CreateAssetResponse>
{
    #region Private Fields

    private readonly AssetManager _assetManager = assetManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<CreateAssetResponse> Handle(
        CreateAssetCommand request,
        CancellationToken cancellationToken)
    {
        var id = await _assetManager.CreateAsync(
            request.Code,
            request.Name,
            request.Category,
            request.TotalQuantity,
            request.StorageLocation,
            request.IsBorrowable,
            request.PhotoPath,
            cancellationToken);

        return new CreateAssetResponse(id);
    }

    #endregion Public Methods
}