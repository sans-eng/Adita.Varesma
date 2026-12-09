using Adita.Varesma.Application.Abstractions;

namespace Adita.Varesma.Application.Community.Events;

public interface ICommunityEventQueryService
{
    #region Methods

    Task<PagedResult<CommunityEventDto>> GetPagedAsync(
        int page,
        int pageSize,
        bool includePast = false,
        CancellationToken cancellationToken = default);

    Task<CommunityEventDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    #endregion Methods
}