using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Inventory.Assets.Responses;
using Adita.Varesma.Domain.Inventory.Assets;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Assets.Commands;

public sealed record CreateAssetCommand(
    string Code,
    string Name,
    AssetCategory Category,
    int TotalQuantity,
    string? StorageLocation = null,
    bool IsBorrowable = true,
    string? PhotoPath = null) : IRequest<Outcome<CreateAssetResponse, AssetError>>;