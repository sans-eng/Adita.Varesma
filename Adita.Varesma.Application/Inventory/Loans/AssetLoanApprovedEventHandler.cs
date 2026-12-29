using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Inventory.Loans;

namespace Adita.Varesma.Application.Inventory.Loans;

internal sealed class AssetLoanApprovedEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<AssetLoanApprovedEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(AssetLoanApprovedEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetUserIdsByResidentAsync(domainEvent.BorrowerResidentId, cancellationToken);

    protected override PushNotificationMessage CreateMessage(AssetLoanApprovedEvent domainEvent) =>
        new(
            NotificationMessages.AssetLoanApprovedTitle,
            string.Format(NotificationMessages.AssetLoanApprovedBody, domainEvent.LoanNumber),
            Tag: $"asset-loan-{domainEvent.LoanId}");

    #endregion Protected Methods
}
