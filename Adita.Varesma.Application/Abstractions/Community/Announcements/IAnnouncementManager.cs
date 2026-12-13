using Adita.Varesma.Domain.Community.Announcements;

namespace Adita.Varesma.Application.Abstractions.Community.Announcements;

public interface IAnnouncementManager
{
    #region Methods

    Task<Guid> PublishAsync(
        string title,
        string content,
        AnnouncementCategory category,
        bool isPinned = false,
        string? attachmentPath = null,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Guid id,
        string title,
        string content,
        AnnouncementCategory category,
        bool isPinned,
        string? attachmentPath,
        CancellationToken cancellationToken = default);

    Task TogglePinAsync(
        Guid id,
        bool isPinned,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    #endregion Methods
}