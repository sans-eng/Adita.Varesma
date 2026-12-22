using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Inventory.Maintenances;

namespace Adita.Varesma.Application.Abstractions.Inventory.Maintenances
{
    public interface IAssetMaintenanceManager
    {
        #region Methods
        Task<Outcome<Guid, AssetMaintenanceError>> RecordAsync(
               Guid assetId,
               MaintenanceType type,
               int quantity,
               decimal cost,
               string description,
               DateOnly maintenanceDate,
               Guid? cashAccountIdForCost = null,
               CancellationToken cancellationToken = default);
        #endregion Methods
    }
}
