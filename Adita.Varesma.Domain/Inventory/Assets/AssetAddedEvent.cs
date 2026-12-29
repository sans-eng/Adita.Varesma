using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Inventory.Assets
{
    public sealed record AssetAddedEvent(
        Guid AssetId,
        string Code,
        string Name,
        int TotalQuantity) : DomainEvent;
}
