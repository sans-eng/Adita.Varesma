using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Operations.Letters;

namespace Adita.Varesma.Application.Operations.Letters;

internal sealed class LetterSubmittedEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<LetterSubmittedEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(LetterSubmittedEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetCommitteeUserIdsAsync(cancellationToken);

    protected override PushNotificationMessage CreateMessage(LetterSubmittedEvent domainEvent) =>
        new(
            NotificationMessages.LetterSubmittedTitle,
            string.Format(NotificationMessages.LetterSubmittedBody, LetterCatalog.GetInfo(domainEvent.Type).Title),
            Tag: $"letter-{domainEvent.LetterId}");

    #endregion Protected Methods
}
