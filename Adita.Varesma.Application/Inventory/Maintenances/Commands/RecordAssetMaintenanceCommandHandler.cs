using Adita.Varesma.Application.Inventory.Maintenances.Responses;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Maintenances.Commands;

public sealed class RecordAssetMaintenanceCommandHandler(
    AssetMaintenanceManager assetMaintenanceManager)
    : IRequestHandler<RecordAssetMaintenanceCommand, RecordAssetMaintenanceResponse>
{
    #region Private Fields

    private readonly AssetMaintenanceManager _assetMaintenanceManager = assetMaintenanceManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<RecordAssetMaintenanceResponse> Handle(
        RecordAssetMaintenanceCommand request,
        CancellationToken cancellationToken)
    {
        var id = await _assetMaintenanceManager.RecordAsync(
            request.AssetId,
            request.Type,
            request.Quantity,
            request.Cost,
            request.Description,
            request.MaintenanceDate,
            request.CashAccountIdForCost,
            cancellationToken);

        return new RecordAssetMaintenanceResponse(id);
    }

    #endregion Public Methods
}