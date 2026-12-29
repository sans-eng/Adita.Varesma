using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Inventory.Loans;

namespace Adita.Varesma.Application.Inventory.Loans;

internal sealed class AssetLoanBorrowedEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<AssetLoanBorrowedEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(AssetLoanBorrowedEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetUserIdsByResidentAsync(domainEvent.BorrowerResidentId, cancellationToken);

    protected override PushNotificationMessage CreateMessage(AssetLoanBorrowedEvent domainEvent) =>
        new(
            NotificationMessages.AssetLoanBorrowedTitle,
            string.Format(NotificationMessages.AssetLoanBorrowedBody, domainEvent.LoanNumber, NotificationFormatter.DateText(domainEvent.ExpectedReturnDate)),
            Tag: $"asset-loan-{domainEvent.LoanId}");

    #endregion Protected Methods
}
