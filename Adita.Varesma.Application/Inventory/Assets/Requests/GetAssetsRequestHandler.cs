using Adita.Varesma.Application.Abstractions.Inventory.Assets;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Inventory.Assets.Responses;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Assets.Requests;

public sealed class GetAssetsRequestHandler(
    IAssetQueryService assetQueryService)
    : IRequestHandler<GetAssetsRequest, Outcome<GetAssetsResponse>>
{
    #region Private Fields

    private readonly IAssetQueryService _assetQueryService = assetQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetAssetsResponse>> Handle(
        GetAssetsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _assetQueryService.GetPagedAsync(
            request.Filter,
            cancellationToken);

        return new GetAssetsResponse(result);
    }

    #endregion Public Methods
}