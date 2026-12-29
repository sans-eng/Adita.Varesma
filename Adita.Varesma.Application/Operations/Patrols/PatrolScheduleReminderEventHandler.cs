using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Operations.Patrols;

namespace Adita.Varesma.Application.Operations.Patrols;

internal sealed class PatrolScheduleReminderEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<PatrolScheduleReminderEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(PatrolScheduleReminderEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetUserIdsByResidentsAsync(domainEvent.MemberResidentIds, cancellationToken);

    protected override PushNotificationMessage CreateMessage(PatrolScheduleReminderEvent domainEvent) =>
        new(
            NotificationMessages.PatrolScheduleReminderTitle,
            string.Format(NotificationMessages.PatrolScheduleReminderBody, domainEvent.GroupName, NotificationFormatter.DateText(domainEvent.PatrolDate)),
            Tag: $"patrol-{domainEvent.PatrolScheduleId}");

    #endregion Protected Methods
}
