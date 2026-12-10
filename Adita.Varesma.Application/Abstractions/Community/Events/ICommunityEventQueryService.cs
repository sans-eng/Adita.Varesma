using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Community.Events;

namespace Adita.Varesma.Application.Abstractions.Community.Events;

public interface ICommunityEventQueryService
{
    #region Methods

    Task<PagedResult<CommunityEventDto>> GetPagedAsync(
             CommunityEventQueryFilter filter,
             CancellationToken cancellationToken = default);

    Task<CommunityEventDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    #endregion Methods
}