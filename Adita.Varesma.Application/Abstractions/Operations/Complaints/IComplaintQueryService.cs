using Adita.Varesma.Application.Operations.Complaints;

namespace Adita.Varesma.Application.Abstractions.Operations.Complaints;

public interface IComplaintQueryService
{
    #region Methods

    Task<PagedResult<ComplaintListItemDto>> GetPagedAsync(
        ComplaintQueryFilter filter,
        CancellationToken cancellationToken = default);

    Task<ComplaintDetailDto?> GetDetailByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    #endregion Methods
}