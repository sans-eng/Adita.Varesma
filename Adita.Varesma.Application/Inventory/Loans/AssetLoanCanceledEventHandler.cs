using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Inventory.Loans;

namespace Adita.Varesma.Application.Inventory.Loans;

internal sealed class AssetLoanCanceledEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<AssetLoanCanceledEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(AssetLoanCanceledEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetCommitteeUserIdsAsync(cancellationToken);

    protected override PushNotificationMessage CreateMessage(AssetLoanCanceledEvent domainEvent) =>
        new(
            NotificationMessages.AssetLoanCanceledTitle,
            string.Format(NotificationMessages.AssetLoanCanceledBody, domainEvent.LoanNumber),
            Tag: $"asset-loan-{domainEvent.LoanId}");

    #endregion Protected Methods
}
