using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Operations.Complaints;

namespace Adita.Varesma.Application.Operations.Complaints;

internal sealed class ComplaintSubmittedEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<ComplaintSubmittedEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(ComplaintSubmittedEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetCommitteeUserIdsAsync(cancellationToken);

    protected override PushNotificationMessage CreateMessage(ComplaintSubmittedEvent domainEvent) =>
        new(NotificationMessages.ComplaintSubmittedTitle, domainEvent.Title, Tag: $"complaint-{domainEvent.ComplaintId}");

    #endregion Protected Methods
}
