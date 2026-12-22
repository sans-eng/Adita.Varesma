using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Inventory.Assets.Responses;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Assets.Requests;

public sealed record GetAssetByIdRequest(
    Guid Id) : IRequest<Outcome<GetAssetByIdResponse>>;