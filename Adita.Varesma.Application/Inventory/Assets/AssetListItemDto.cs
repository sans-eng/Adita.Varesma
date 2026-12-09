using Adita.Varesma.Domain.Inventory.Assets;

namespace Adita.Varesma.Application.Inventory.Assets;

public sealed record AssetListItemDto(
    Guid Id,
    string Code,
    string Name,
    AssetCategory Category,
    int TotalQuantity,
    int AvailableQuantity,
    int DamagedQuantity,
    string? StorageLocation,
    bool IsBorrowable);