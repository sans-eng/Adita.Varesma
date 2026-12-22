using Adita.Varesma.Application.Abstractions.Inventory.Assets;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Extensions;
using Adita.Varesma.Application.Inventory.Assets;
using Adita.Varesma.Application.Inventory.Assets.Responses;
using Adita.Varesma.Domain.Inventory.Assets;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Assets.Commands;

public sealed class CreateAssetCommandHandler(
    IAssetManager assetManager)
    : IRequestHandler<CreateAssetCommand, Outcome<CreateAssetResponse, AssetError>>
{
    #region Private Fields

    private readonly IAssetManager _assetManager = assetManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<CreateAssetResponse, AssetError>> Handle(
        CreateAssetCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _assetManager.CreateAsync(
            request.Code,
            request.Name,
            request.Category,
            request.TotalQuantity,
            request.StorageLocation,
            request.IsBorrowable,
            request.PhotoPath,
            cancellationToken);

        return result.Map(id => new CreateAssetResponse(id));
    }

    #endregion Public Methods
}