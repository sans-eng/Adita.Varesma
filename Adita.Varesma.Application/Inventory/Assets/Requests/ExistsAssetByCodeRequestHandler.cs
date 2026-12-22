using Adita.Varesma.Application.Abstractions.Inventory.Assets;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Inventory.Assets.Responses;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Assets.Requests;

public sealed class ExistsAssetByCodeRequestHandler(
    IAssetQueryService assetQueryService)
    : IRequestHandler<ExistsAssetByCodeRequest, Outcome<ExistsAssetByCodeResponse>>
{
    #region Private Fields

    private readonly IAssetQueryService _assetQueryService = assetQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<ExistsAssetByCodeResponse>> Handle(
        ExistsAssetByCodeRequest request,
        CancellationToken cancellationToken)
    {
        var exists = await _assetQueryService.ExistsByCodeAsync(
            request.Code,
            request.ExcludeId,
            cancellationToken);

        return new ExistsAssetByCodeResponse(exists);
    }

    #endregion Public Methods
}