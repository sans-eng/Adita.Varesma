using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Operations.Complaints;

namespace Adita.Varesma.Application.Operations.Complaints;

internal sealed class ComplaintResolvedEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<ComplaintResolvedEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(ComplaintResolvedEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetUserIdsByResidentAsync(domainEvent.ResidentId, cancellationToken);

    protected override PushNotificationMessage CreateMessage(ComplaintResolvedEvent domainEvent) =>
        new(
            NotificationMessages.ComplaintResolvedTitle,
            string.Format(NotificationMessages.ComplaintResolvedBody, domainEvent.Title, domainEvent.ResolutionNote),
            Tag: $"complaint-{domainEvent.ComplaintId}");

    #endregion Protected Methods
}
