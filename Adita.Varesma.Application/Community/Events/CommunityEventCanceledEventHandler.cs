using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Community.Events;

namespace Adita.Varesma.Application.Community.Events;

internal sealed class CommunityEventCanceledEventHandler(IPushNotificationSender sender)
    : BroadcastNotificationHandler<CommunityEventCanceledEvent>(sender)
{
    #region Protected Methods

    protected override PushNotificationMessage CreateMessage(CommunityEventCanceledEvent domainEvent) =>
        new(
            string.Format(NotificationMessages.CommunityEventCanceledTitle, domainEvent.Title),
            string.Format(NotificationMessages.CommunityEventCanceledBody, NotificationFormatter.DateTimeText(domainEvent.StartAtUtc)),
            Tag: $"community-event-{domainEvent.CommunityEventId}");

    #endregion Protected Methods
}
