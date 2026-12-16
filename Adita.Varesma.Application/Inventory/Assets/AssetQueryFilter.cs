using Adita.Varesma.Application.Abstractions.Pagination;
using Adita.Varesma.Domain.Inventory.Assets;

namespace Adita.Varesma.Application.Inventory.Assets;

public sealed record AssetQueryFilter(
    int Page = 1,
    int PageSize = 10,
    AssetCategory? Category = null,
    bool? IsBorrowable = null,
    bool? HasAvailableStock = null,
    bool? HasDamagedStock = null,
    string? Code = null,
    string? Name = null,
    string? StorageLocation = null,
    string? Search = null) : IPaginatedFilter;