using Adita.Varesma.Application.Abstractions.Inventory.Assets;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Inventory.Assets.Responses;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Assets.Requests;

public sealed class GetAssetByIdRequestHandler(
    IAssetQueryService assetQueryService)
    : IRequestHandler<GetAssetByIdRequest, Outcome<GetAssetByIdResponse>>
{
    #region Private Fields

    private readonly IAssetQueryService _assetQueryService = assetQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetAssetByIdResponse>> Handle(
        GetAssetByIdRequest request,
        CancellationToken cancellationToken)
    {
        var asset = await _assetQueryService.GetByIdAsync(
            request.Id,
            cancellationToken);

        return new GetAssetByIdResponse(asset);
    }

    #endregion Public Methods
}