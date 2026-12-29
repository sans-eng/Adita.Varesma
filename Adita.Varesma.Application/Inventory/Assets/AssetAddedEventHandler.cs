using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Inventory.Assets;

namespace Adita.Varesma.Application.Inventory.Assets;

internal sealed class AssetAddedEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<AssetAddedEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(AssetAddedEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetCommitteeUserIdsAsync(cancellationToken);

    protected override PushNotificationMessage CreateMessage(AssetAddedEvent domainEvent) =>
        new(
            NotificationMessages.AssetAddedTitle,
            string.Format(NotificationMessages.AssetAddedBody, domainEvent.Name, domainEvent.Code, domainEvent.TotalQuantity),
            Tag: $"asset-{domainEvent.AssetId}");

    #endregion Protected Methods
}
