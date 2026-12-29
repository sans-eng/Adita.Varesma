using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Finance.Bills;

namespace Adita.Varesma.Application.Finance.Bills;

internal sealed class BillOverdueEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<BillOverdueEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(BillOverdueEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetUserIdsByHouseholdAsync(domainEvent.HouseholdId, cancellationToken);

    protected override PushNotificationMessage CreateMessage(BillOverdueEvent domainEvent) =>
        new(
            NotificationMessages.BillOverdueTitle,
            string.Format(
                NotificationMessages.BillOverdueBody,
                domainEvent.Title,
                domainEvent.BillNumber,
                NotificationFormatter.CurrencyText(domainEvent.RemainingAmount),
                NotificationFormatter.DateText(domainEvent.DueDate)),
            Tag: $"bill-{domainEvent.BillId}");

    #endregion Protected Methods
}
