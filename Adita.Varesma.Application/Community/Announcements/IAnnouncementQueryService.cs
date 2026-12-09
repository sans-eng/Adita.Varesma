using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Community.Announcements;

namespace Adita.Varesma.Application.Community.Announcements;

public interface IAnnouncementQueryService
{
    #region Methods

    Task<PagedResult<AnnouncementListItemDto>> GetPagedAsync(
        int page,
        int pageSize,
        AnnouncementCategory? category = null,
        string? search = null,
        CancellationToken cancellationToken = default);

    Task<AnnouncementDetailDto?> GetDetailByIdAsync(Guid id, CancellationToken cancellationToken = default);

    #endregion Methods
}