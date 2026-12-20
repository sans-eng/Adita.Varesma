using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Community.Announcements;
using MediatR;

namespace Adita.Varesma.Application.Abstractions.Community.Announcements;

public interface IAnnouncementManager
{
    #region Methods

    Task<Outcome<Guid, AnnouncementError>> PublishAsync(
        string title,
        string content,
        AnnouncementCategory category,
        bool isPinned = false,
        string? attachmentPath = null,
        CancellationToken cancellationToken = default);

    Task<Outcome<Unit, AnnouncementError>> UpdateAsync(
        Guid id,
        string title,
        string content,
        AnnouncementCategory category,
        bool isPinned,
        string? attachmentPath,
        CancellationToken cancellationToken = default);

    Task<Outcome<Unit, AnnouncementError>> TogglePinAsync(
        Guid id,
        bool isPinned,
        CancellationToken cancellationToken = default);

    Task<Outcome<Unit, AnnouncementError>> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    #endregion Methods
}