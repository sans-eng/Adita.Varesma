using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Operations.Patrols;

namespace Adita.Varesma.Application.Operations.Patrols;

internal sealed class PatrolMemberAssignedEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<PatrolMemberAssignedEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(PatrolMemberAssignedEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetUserIdsByResidentAsync(domainEvent.ResidentId, cancellationToken);

    protected override PushNotificationMessage CreateMessage(PatrolMemberAssignedEvent domainEvent) =>
        new(
            NotificationMessages.PatrolMemberAssignedTitle,
            string.Format(NotificationMessages.PatrolMemberAssignedBody, domainEvent.GroupName, NotificationFormatter.DateText(domainEvent.PatrolDate)),
            Tag: $"patrol-{domainEvent.PatrolScheduleId}");

    #endregion Protected Methods
}
