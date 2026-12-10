using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Operations.Complaints;
using Adita.Varesma.Domain.Operations.Complaints;

namespace Adita.Varesma.Application.Abstractions.Operations.Complaints;

public interface IComplaintQueryService
{
    #region Methods

    Task<PagedResult<ComplaintListItemDto>> GetPagedAsync(
        int page,
        int pageSize,
        ComplaintStatus? status = null,
        ComplaintCategory? category = null,
        Guid? residentId = null,
        CancellationToken cancellationToken = default);

    Task<ComplaintDetailDto?> GetDetailByIdAsync(Guid id, CancellationToken cancellationToken = default);

    #endregion Methods
}