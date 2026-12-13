using Adita.Varesma.Application.Inventory.Assets;
using Adita.Varesma.Application.Inventory.Assets.Responses;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Assets.Requests;

public sealed record GetAssetsRequest(
    AssetQueryFilter Filter) : IRequest<GetAssetsResponse>;