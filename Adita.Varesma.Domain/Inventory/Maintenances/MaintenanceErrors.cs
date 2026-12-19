namespace Adita.Varesma.Domain.Inventory.Maintenances;

using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

public abstract record MaintenanceError(string Code, string Message) : DomainError(Code, Message);

public sealed record MaintenanceEmptyDescriptionError()
    : MaintenanceError(DomainErrorCodes.MaintenanceEmptyDescription, DomainErrorMessages.MaintenanceEmptyDescription);

public sealed record MaintenanceInvalidQtyError()
    : MaintenanceError(DomainErrorCodes.MaintenanceInvalidQty, DomainErrorMessages.MaintenanceInvalidQty);

public sealed record MaintenanceNegativeCostError()
    : MaintenanceError(DomainErrorCodes.MaintenanceNegativeCost, DomainErrorMessages.MaintenanceNegativeCost);