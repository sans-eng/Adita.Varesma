using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Finance.Payments;

namespace Adita.Varesma.Application.Finance.Payments;

internal sealed class PaymentSubmittedEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<PaymentSubmittedEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(PaymentSubmittedEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetCommitteeUserIdsAsync(cancellationToken);

    protected override PushNotificationMessage CreateMessage(PaymentSubmittedEvent domainEvent) =>
        new(
            NotificationMessages.PaymentSubmittedTitle,
            string.Format(NotificationMessages.PaymentSubmittedBody, NotificationFormatter.CurrencyText(domainEvent.Amount)),
            Tag: $"payment-{domainEvent.PaymentId}");

    #endregion Protected Methods
}
