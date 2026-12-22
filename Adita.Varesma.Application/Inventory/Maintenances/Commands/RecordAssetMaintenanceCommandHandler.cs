using Adita.Varesma.Application.Abstractions.Inventory.Maintenances;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Extensions;
using Adita.Varesma.Application.Inventory.Maintenances.Responses;
using Adita.Varesma.Domain.Inventory.Maintenances;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Maintenances.Commands;

public sealed class RecordAssetMaintenanceCommandHandler(
    IAssetMaintenanceManager assetMaintenanceManager)
    : IRequestHandler<RecordAssetMaintenanceCommand, Outcome<RecordAssetMaintenanceResponse, AssetMaintenanceError>>
{
    #region Private Fields

    private readonly IAssetMaintenanceManager _assetMaintenanceManager = assetMaintenanceManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<RecordAssetMaintenanceResponse, AssetMaintenanceError>> Handle(
        RecordAssetMaintenanceCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _assetMaintenanceManager.RecordAsync(
            request.AssetId,
            request.Type,
            request.Quantity,
            request.Cost,
            request.Description,
            request.MaintenanceDate,
            request.CashAccountIdForCost,
            cancellationToken);

        return result.Map(id => new RecordAssetMaintenanceResponse(id));
    }

    #endregion Public Methods
}