using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Community.Events;

namespace Adita.Varesma.Application.Community.Events;

internal sealed class CommunityEventCreatedEventHandler(IPushNotificationSender sender)
    : BroadcastNotificationHandler<CommunityEventCreatedEvent>(sender)
{
    #region Protected Methods

    protected override PushNotificationMessage CreateMessage(CommunityEventCreatedEvent domainEvent) =>
        new(
            string.Format(NotificationMessages.CommunityEventCreatedTitle, domainEvent.Title),
            string.Format(NotificationMessages.CommunityEventCreatedBody, NotificationFormatter.DateTimeText(domainEvent.StartAtUtc), domainEvent.Location),
            Tag: $"community-event-{domainEvent.CommunityEventId}");

    #endregion Protected Methods
}
