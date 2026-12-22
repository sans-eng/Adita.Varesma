using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Inventory.Maintenances.Responses;

namespace Adita.Varesma.Application.Abstractions;

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize)
{
    #region Public Properties

    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;

    #endregion Public Properties
}