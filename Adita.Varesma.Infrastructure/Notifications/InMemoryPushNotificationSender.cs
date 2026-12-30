using Adita.Varesma.Application.Abstractions.Notifications;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace Adita.Varesma.Infrastructure.Notifications;

public sealed record SentPushNotification(Guid? UserId, PushNotificationMessage Message, DateTime SentAtUtc);

// Pengganti sementara sampai ada provider push sungguhan (Web Push / FCM): hanya mencatat pesan.
public sealed class InMemoryPushNotificationSender(ILogger<InMemoryPushNotificationSender> logger) : IPushNotificationSender
{
    #region Private Fields

    private readonly ConcurrentQueue<SentPushNotification> _sent = new();

    #endregion Private Fields

    #region Public Properties

    public IReadOnlyCollection<SentPushNotification> Sent => _sent.ToArray();

    #endregion Public Properties

    #region Public Methods

    public Task SendToUserAsync(
        Guid userId,
        PushNotificationMessage message,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);

        Record(userId, message);
        return Task.CompletedTask;
    }

    public Task SendToUsersAsync(
        IEnumerable<Guid> userIds,
        PushNotificationMessage message,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(userIds);
        ArgumentNullException.ThrowIfNull(message);

        foreach (var userId in userIds.Distinct())
            Record(userId, message);

        return Task.CompletedTask;
    }

    public Task BroadcastAsync(
        PushNotificationMessage message,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);

        Record(null, message);
        return Task.CompletedTask;
    }

    public void Clear() => _sent.Clear();

    #endregion Public Methods

    #region Private Methods

    private void Record(Guid? userId, PushNotificationMessage message)
    {
        _sent.Enqueue(new SentPushNotification(userId, message, DateTime.UtcNow));
        logger.LogInformation("Push [{Target}] {Title}: {Body}", userId?.ToString() ?? "ALL", message.Title, message.Body);
    }

    #endregion Private Methods
}
