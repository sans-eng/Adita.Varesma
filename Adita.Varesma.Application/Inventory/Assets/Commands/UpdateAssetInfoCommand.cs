using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Inventory.Assets;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Assets.Commands;

public sealed record UpdateAssetInfoCommand(
    Guid Id,
    string Name,
    AssetCategory Category,
    string? StorageLocation,
    bool IsBorrowable,
    string? PhotoPath) : IRequest<Outcome<Unit, AssetError>>;