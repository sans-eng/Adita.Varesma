using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Operations.Letters;

namespace Adita.Varesma.Application.Operations.Letters;

internal sealed class LetterCanceledEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<LetterCanceledEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(LetterCanceledEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetCommitteeUserIdsAsync(cancellationToken);

    protected override PushNotificationMessage CreateMessage(LetterCanceledEvent domainEvent) =>
        new(
            NotificationMessages.LetterCanceledTitle,
            string.Format(NotificationMessages.LetterCanceledBody, LetterCatalog.GetInfo(domainEvent.Type).Title),
            Tag: $"letter-{domainEvent.LetterId}");

    #endregion Protected Methods
}
