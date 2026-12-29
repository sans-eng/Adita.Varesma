using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Inventory.Assets
{
    public sealed record AssetMaintenanceRequiredEvent(
        Guid AssetId,
        string Code,
        string Name,
        int DamagedQuantity) : DomainEvent;
}
