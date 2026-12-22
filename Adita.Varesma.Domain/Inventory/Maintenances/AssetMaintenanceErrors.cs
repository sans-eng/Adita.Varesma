namespace Adita.Varesma.Domain.Inventory.Maintenances;

using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

public abstract record AssetMaintenanceError(string Code, string Message) : DomainError(Code, Message);

public sealed record AssetMaintenanceEmptyDescriptionError()
    : AssetMaintenanceError(DomainErrorCodes.MaintenanceEmptyDescription, DomainErrorMessages.MaintenanceEmptyDescription);

public sealed record AssetMaintenanceInvalidQtyError()
    : AssetMaintenanceError(DomainErrorCodes.MaintenanceInvalidQty, DomainErrorMessages.MaintenanceInvalidQty);

public sealed record AssetMaintenanceNegativeCostError()
    : AssetMaintenanceError(DomainErrorCodes.MaintenanceNegativeCost, DomainErrorMessages.MaintenanceNegativeCost);

public sealed record AssetMaintenanceAssetNotFoundError()
    : AssetMaintenanceError(DomainErrorCodes.AssetNotFound, DomainErrorMessages.AssetNotFound);