using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Operations.Patrols;

namespace Adita.Varesma.Application.Operations.Patrols;

internal sealed class PatrolScheduledEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<PatrolScheduledEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(PatrolScheduledEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetCommitteeUserIdsAsync(cancellationToken);

    protected override PushNotificationMessage CreateMessage(PatrolScheduledEvent domainEvent) =>
        new(
            NotificationMessages.PatrolScheduledTitle,
            string.Format(NotificationMessages.PatrolScheduledBody, domainEvent.GroupName, NotificationFormatter.DateText(domainEvent.PatrolDate)),
            Tag: $"patrol-{domainEvent.PatrolScheduleId}");

    #endregion Protected Methods
}
