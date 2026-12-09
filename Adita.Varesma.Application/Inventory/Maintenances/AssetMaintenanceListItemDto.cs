using Adita.Varesma.Domain.Inventory.Maintenances;

namespace Adita.Varesma.Application.Inventory.Maintenances;

public sealed record AssetMaintenanceListItemDto(
    Guid Id,
    Guid AssetId,
    string AssetCode,
    string AssetName,
    MaintenanceType Type,
    int Quantity,
    decimal Cost,
    string Description,
    DateOnly MaintenanceDate);