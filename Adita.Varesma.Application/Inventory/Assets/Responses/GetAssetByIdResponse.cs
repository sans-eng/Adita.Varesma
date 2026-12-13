using Adita.Varesma.Application.Inventory.Assets;

namespace Adita.Varesma.Application.Inventory.Assets.Responses;

public sealed record GetAssetByIdResponse(
    AssetListItemDto? Asset);