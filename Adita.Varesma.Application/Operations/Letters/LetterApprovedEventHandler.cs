using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Operations.Letters;

namespace Adita.Varesma.Application.Operations.Letters;

internal sealed class LetterApprovedEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<LetterApprovedEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(LetterApprovedEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetUserIdsByResidentAsync(domainEvent.ResidentId, cancellationToken);

    protected override PushNotificationMessage CreateMessage(LetterApprovedEvent domainEvent) =>
        new(
            NotificationMessages.LetterApprovedTitle,
            string.Format(
                NotificationMessages.LetterApprovedBody,
                LetterCatalog.GetInfo(domainEvent.Type).Title,
                domainEvent.LetterNumber,
                NotificationFormatter.DateText(domainEvent.ValidUntil)),
            Tag: $"letter-{domainEvent.LetterId}");

    #endregion Protected Methods
}
