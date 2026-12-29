using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Inventory.Loans;

namespace Adita.Varesma.Application.Inventory.Loans;

internal sealed class AssetLoanSubmittedEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<AssetLoanSubmittedEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(AssetLoanSubmittedEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetCommitteeUserIdsAsync(cancellationToken);

    protected override PushNotificationMessage CreateMessage(AssetLoanSubmittedEvent domainEvent) =>
        new(
            NotificationMessages.AssetLoanSubmittedTitle,
            string.Format(NotificationMessages.AssetLoanSubmittedBody, domainEvent.LoanNumber),
            Tag: $"asset-loan-{domainEvent.LoanId}");

    #endregion Protected Methods
}
