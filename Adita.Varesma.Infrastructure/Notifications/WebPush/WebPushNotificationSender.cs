using Adita.Varesma.Application.Abstractions.Notifications;
using Microsoft.Extensions.Options;
using System.Threading.Channels;

namespace Adita.Varesma.Infrastructure.Notifications.WebPush;

// UserIds null = broadcast ke semua subscription.
public sealed record PushWork(IReadOnlyList<Guid>? UserIds, PushNotificationMessage Message);

public sealed class WebPushQueue
{
    #region Private Fields

    private readonly Channel<PushWork> _channel = Channel.CreateUnbounded<PushWork>(
        new UnboundedChannelOptions { SingleReader = true });

    #endregion Private Fields

    #region Public Properties

    public ChannelReader<PushWork> Reader => _channel.Reader;

    #endregion Public Properties

    #region Public Methods

    public void Enqueue(PushWork work) => _channel.Writer.TryWrite(work);

    #endregion Public Methods
}

// Hanya menaruh pekerjaan ke antrean; pengiriman sebenarnya dilakukan WebPushDeliveryService
// supaya broadcast ke banyak perangkat tidak menahan request/SaveChanges.
public sealed class WebPushNotificationSender(WebPushQueue queue) : IPushNotificationSender
{
    #region Public Methods

    public Task SendToUserAsync(
        Guid userId,
        PushNotificationMessage message,
        CancellationToken cancellationToken = default) =>
        SendToUsersAsync([userId], message, cancellationToken);

    public Task SendToUsersAsync(
        IEnumerable<Guid> userIds,
        PushNotificationMessage message,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(userIds);
        ArgumentNullException.ThrowIfNull(message);

        var ids = userIds.Distinct().ToList();
        if (ids.Count > 0)
            queue.Enqueue(new PushWork(ids, message));

        return Task.CompletedTask;
    }

    public Task BroadcastAsync(
        PushNotificationMessage message,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);

        queue.Enqueue(new PushWork(null, message));
        return Task.CompletedTask;
    }

    #endregion Public Methods
}

public sealed class PushPublicKeyProvider(IOptions<WebPushOptions> options) : IPushPublicKeyProvider
{
    #region Public Properties

    public string? PublicKey => options.Value.IsConfigured ? options.Value.PublicKey : null;

    #endregion Public Properties
}
