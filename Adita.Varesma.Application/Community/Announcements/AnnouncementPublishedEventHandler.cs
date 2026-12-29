using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Community.Announcements;

namespace Adita.Varesma.Application.Community.Announcements;

internal sealed class AnnouncementPublishedEventHandler(IPushNotificationSender sender)
    : BroadcastNotificationHandler<AnnouncementPublishedEvent>(sender)
{
    #region Protected Methods

    protected override PushNotificationMessage CreateMessage(AnnouncementPublishedEvent domainEvent) =>
        new(NotificationMessages.AnnouncementPublishedTitle, domainEvent.Title, Tag: $"announcement-{domainEvent.AnnouncementId}");

    #endregion Protected Methods
}
