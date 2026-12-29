using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Operations.Complaints;

namespace Adita.Varesma.Application.Operations.Complaints;

internal sealed class ComplaintInProgressEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<ComplaintInProgressEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(ComplaintInProgressEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetUserIdsByResidentAsync(domainEvent.ResidentId, cancellationToken);

    protected override PushNotificationMessage CreateMessage(ComplaintInProgressEvent domainEvent) =>
        new(
            NotificationMessages.ComplaintInProgressTitle,
            string.IsNullOrWhiteSpace(domainEvent.Response)
                ? string.Format(NotificationMessages.ComplaintInProgressBody, domainEvent.Title)
                : string.Format(NotificationMessages.ComplaintInProgressResponseBody, domainEvent.Title, domainEvent.Response),
            Tag: $"complaint-{domainEvent.ComplaintId}");

    #endregion Protected Methods
}
