using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Inventory.Assets;

namespace Adita.Varesma.Application.Inventory.Assets.Responses;

public sealed record GetAssetsResponse(
    PagedResult<AssetListItemDto> Result);