using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Community.Polls;

namespace Adita.Varesma.Application.Community.Polls;

internal sealed class PollClosedEventHandler(IPushNotificationSender sender)
    : TargetedNotificationHandler<PollClosedEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(PollClosedEvent domainEvent, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Guid>>([domainEvent.CreatedByUserId]);

    protected override PushNotificationMessage CreateMessage(PollClosedEvent domainEvent) =>
        new(
            NotificationMessages.PollClosedTitle,
            string.Format(NotificationMessages.PollClosedBody, domainEvent.Question),
            Tag: $"poll-{domainEvent.PollId}");

    #endregion Protected Methods
}
