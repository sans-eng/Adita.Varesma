using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Inventory.Loans;

namespace Adita.Varesma.Application.Inventory.Loans;

internal sealed class AssetLoanReturnedEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<AssetLoanReturnedEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(AssetLoanReturnedEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetUserIdsByResidentAsync(domainEvent.BorrowerResidentId, cancellationToken);

    protected override PushNotificationMessage CreateMessage(AssetLoanReturnedEvent domainEvent)
    {
        var body = domainEvent.DamagedQuantity > 0
            ? string.Format(NotificationMessages.AssetLoanReturnedDamagedBody, domainEvent.LoanNumber, domainEvent.DamagedQuantity)
            : string.Format(NotificationMessages.AssetLoanReturnedBody, domainEvent.LoanNumber);

        return new(NotificationMessages.AssetLoanReturnedTitle, body, Tag: $"asset-loan-{domainEvent.LoanId}");
    }

    #endregion Protected Methods
}
