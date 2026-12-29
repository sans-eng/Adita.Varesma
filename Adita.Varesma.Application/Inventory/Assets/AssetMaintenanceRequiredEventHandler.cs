using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Common.Notifications;
using Adita.Varesma.Application.Resources;
using Adita.Varesma.Domain.Inventory.Assets;

namespace Adita.Varesma.Application.Inventory.Assets;

internal sealed class AssetMaintenanceRequiredEventHandler(
    IPushNotificationSender sender,
    INotificationRecipientResolver recipients)
    : TargetedNotificationHandler<AssetMaintenanceRequiredEvent>(sender)
{
    #region Protected Methods

    protected override Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(AssetMaintenanceRequiredEvent domainEvent, CancellationToken cancellationToken) =>
        recipients.GetCommitteeUserIdsAsync(cancellationToken);

    protected override PushNotificationMessage CreateMessage(AssetMaintenanceRequiredEvent domainEvent) =>
        new(
            NotificationMessages.AssetMaintenanceRequiredTitle,
            string.Format(NotificationMessages.AssetMaintenanceRequiredBody, domainEvent.Name, domainEvent.Code, domainEvent.DamagedQuantity),
            Tag: $"asset-maintenance-{domainEvent.AssetId}");

    #endregion Protected Methods
}
