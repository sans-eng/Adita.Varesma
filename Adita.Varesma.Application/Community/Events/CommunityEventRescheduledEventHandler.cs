using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Community.Events;

namespace Adita.Varesma.Application.Community.Events;

internal sealed class CommunityEventRescheduledEventHandler(IPushNotificationSender sender)
    : BroadcastNotificationHandler<CommunityEventRescheduledEvent>(sender)
{
    #region Protected Methods

    protected override PushNotificationMessage CreateMessage(CommunityEventRescheduledEvent domainEvent) =>
        new(
            string.Format(NotificationMessages.CommunityEventRescheduledTitle, domainEvent.Title),
            string.Format(NotificationMessages.CommunityEventRescheduledBody, NotificationFormatter.DateTimeText(domainEvent.StartAtUtc), domainEvent.Location),
            Tag: $"community-event-{domainEvent.CommunityEventId}");

    #endregion Protected Methods
}
