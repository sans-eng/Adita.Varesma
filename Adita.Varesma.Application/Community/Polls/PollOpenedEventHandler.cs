using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Community.Polls;

namespace Adita.Varesma.Application.Community.Polls;

internal sealed class PollOpenedEventHandler(IPushNotificationSender sender)
    : BroadcastNotificationHandler<PollOpenedEvent>(sender)
{
    #region Protected Methods

    protected override PushNotificationMessage CreateMessage(PollOpenedEvent domainEvent) =>
        new(
            NotificationMessages.PollOpenedTitle,
            string.Format(NotificationMessages.PollOpenedBody, domainEvent.Question, NotificationFormatter.DateTimeText(domainEvent.ClosesAtUtc)),
            Tag: $"poll-{domainEvent.PollId}");

    #endregion Protected Methods
}
