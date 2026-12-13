using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Inventory.Maintenances;

namespace Adita.Varesma.Application.Inventory.Maintenances.Responses;

public sealed record GetAssetMaintenancesResponse(
	PagedResult<AssetMaintenanceListItemDto> Result);