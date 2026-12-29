using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Operations.Complaints;

namespace Adita.Varesma.Application.Operations.Complaints;

internal sealed class ComplaintRejectedEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<ComplaintRejectedEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(ComplaintRejectedEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetUserIdsByResidentAsync(domainEvent.ResidentId, cancellationToken);

    protected override PushNotificationMessage CreateMessage(ComplaintRejectedEvent domainEvent) =>
        new(
            NotificationMessages.ComplaintRejectedTitle,
            string.Format(NotificationMessages.ComplaintRejectedBody, domainEvent.Title, domainEvent.Reason),
            Tag: $"complaint-{domainEvent.ComplaintId}");

    #endregion Protected Methods
}
