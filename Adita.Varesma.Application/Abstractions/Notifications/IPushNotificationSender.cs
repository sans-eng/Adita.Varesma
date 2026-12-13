namespace Adita.Varesma.Application.Abstractions.Notifications;

public interface IPushNotificationSender
{
    #region Methods

    Task SendToUserAsync(
        Guid userId,
        PushNotificationMessage message,
        CancellationToken cancellationToken = default);

    Task SendToUsersAsync(
        IEnumerable<Guid> userIds,
        PushNotificationMessage message,
        CancellationToken cancellationToken = default);

    Task BroadcastAsync(
        PushNotificationMessage message,
        CancellationToken cancellationToken = default);

    #endregion Methods
}