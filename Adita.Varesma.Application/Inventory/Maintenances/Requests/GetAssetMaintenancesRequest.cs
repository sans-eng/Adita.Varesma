using Adita.Varesma.Application.Inventory.Maintenances;
using Adita.Varesma.Application.Inventory.Maintenances.Responses;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Maintenances.Requests;

public sealed record GetAssetMaintenancesRequest(
    AssetMaintenanceQueryFilter Filter) : IRequest<GetAssetMaintenancesResponse>;