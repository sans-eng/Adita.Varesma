using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Finance.Bills;

namespace Adita.Varesma.Application.Finance.Bills;

internal sealed class BillCreatedEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<BillCreatedEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(BillCreatedEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetUserIdsByHouseholdAsync(domainEvent.HouseholdId, cancellationToken);

    protected override PushNotificationMessage CreateMessage(BillCreatedEvent domainEvent) =>
        new(
            NotificationMessages.BillCreatedTitle,
            string.Format(
                NotificationMessages.BillCreatedBody,
                domainEvent.Title,
                NotificationFormatter.CurrencyText(domainEvent.Amount),
                NotificationFormatter.DateText(domainEvent.DueDate)),
            Tag: $"bill-{domainEvent.BillId}");

    #endregion Protected Methods
}
