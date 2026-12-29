using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Operations.Letters;

namespace Adita.Varesma.Application.Operations.Letters;

internal sealed class LetterRejectedEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<LetterRejectedEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(LetterRejectedEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetUserIdsByResidentAsync(domainEvent.ResidentId, cancellationToken);

    protected override PushNotificationMessage CreateMessage(LetterRejectedEvent domainEvent) =>
        new(
            NotificationMessages.LetterRejectedTitle,
            string.Format(NotificationMessages.LetterRejectedBody, LetterCatalog.GetInfo(domainEvent.Type).Title, domainEvent.Reason),
            Tag: $"letter-{domainEvent.LetterId}");

    #endregion Protected Methods
}
