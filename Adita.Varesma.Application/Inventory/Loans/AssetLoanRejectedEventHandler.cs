using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Inventory.Loans;

namespace Adita.Varesma.Application.Inventory.Loans;

internal sealed class AssetLoanRejectedEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<AssetLoanRejectedEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(AssetLoanRejectedEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetUserIdsByResidentAsync(domainEvent.BorrowerResidentId, cancellationToken);

    protected override PushNotificationMessage CreateMessage(AssetLoanRejectedEvent domainEvent) =>
        new(
            NotificationMessages.AssetLoanRejectedTitle,
            string.Format(NotificationMessages.AssetLoanRejectedBody, domainEvent.LoanNumber, domainEvent.Reason),
            Tag: $"asset-loan-{domainEvent.LoanId}");

    #endregion Protected Methods
}
