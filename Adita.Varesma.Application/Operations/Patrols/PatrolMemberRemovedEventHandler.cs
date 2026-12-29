using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Operations.Patrols;

namespace Adita.Varesma.Application.Operations.Patrols;

internal sealed class PatrolMemberRemovedEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<PatrolMemberRemovedEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(PatrolMemberRemovedEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetUserIdsByResidentAsync(domainEvent.ResidentId, cancellationToken);

    protected override PushNotificationMessage CreateMessage(PatrolMemberRemovedEvent domainEvent) =>
        new(
            NotificationMessages.PatrolMemberRemovedTitle,
            string.Format(NotificationMessages.PatrolMemberRemovedBody, domainEvent.GroupName, NotificationFormatter.DateText(domainEvent.PatrolDate)),
            Tag: $"patrol-{domainEvent.PatrolScheduleId}");

    #endregion Protected Methods
}
