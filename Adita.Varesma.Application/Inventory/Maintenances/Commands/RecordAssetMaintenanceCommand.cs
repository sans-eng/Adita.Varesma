using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Inventory.Maintenances.Responses;
using Adita.Varesma.Domain.Inventory.Maintenances;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Maintenances.Commands;

public sealed record RecordAssetMaintenanceCommand(
    Guid AssetId,
    MaintenanceType Type,
    int Quantity,
    decimal Cost,
    string Description,
    DateOnly MaintenanceDate,
    Guid? CashAccountIdForCost = null) : IRequest<Outcome<RecordAssetMaintenanceResponse, AssetMaintenanceError>>;