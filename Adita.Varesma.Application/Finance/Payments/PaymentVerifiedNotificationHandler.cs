using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Finance.Bills;
using Adita.Varesma.Domain.Finance.Payments;

namespace Adita.Varesma.Application.Finance.Payments;

internal sealed class PaymentVerifiedNotificationHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients,
    IRepository<Bill> billRepository)
    : TargetedNotificationHandler<PaymentVerifiedEvent>(sender)
{
    #region Protected Methods

    protected override async Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(PaymentVerifiedEvent domainEvent, CancellationToken cancellationToken)
    {
        var bill = await billRepository.GetByIdAsync(domainEvent.BillId, cancellationToken);
        return bill is null
            ? []
            : await recipients.GetUserIdsByHouseholdAsync(bill.HouseholdId, cancellationToken);
    }

    protected override PushNotificationMessage CreateMessage(PaymentVerifiedEvent domainEvent) =>
        new(
            NotificationMessages.PaymentVerifiedTitle,
            string.Format(NotificationMessages.PaymentVerifiedBody, NotificationFormatter.CurrencyText(domainEvent.Amount)),
            Tag: $"payment-{domainEvent.PaymentId}");

    #endregion Protected Methods
}
