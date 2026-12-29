using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Inventory.Loans;

namespace Adita.Varesma.Application.Inventory.Loans;

internal sealed class AssetLoanOverdueEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<AssetLoanOverdueEvent>(sender)
{
    #region Protected Methods

    protected override async Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(AssetLoanOverdueEvent domainEvent, CancellationToken cancellationToken)
    {
        var borrower = await recipients.GetUserIdsByResidentAsync(domainEvent.BorrowerResidentId, cancellationToken);
        var committee = await recipients.GetCommitteeUserIdsAsync(cancellationToken);

        return [.. borrower, .. committee];
    }

    protected override PushNotificationMessage CreateMessage(AssetLoanOverdueEvent domainEvent) =>
        new(
            NotificationMessages.AssetLoanOverdueTitle,
            string.Format(NotificationMessages.AssetLoanOverdueBody, domainEvent.LoanNumber, NotificationFormatter.DateText(domainEvent.ExpectedReturnDate)),
            Tag: $"asset-loan-{domainEvent.LoanId}");

    #endregion Protected Methods
}
