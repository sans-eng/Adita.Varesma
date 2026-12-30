using Adita.Varesma.Domain.Notifications;
using Adita.Varesma.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;
using Lib.Net.Http.WebPush;
using Lib.Net.Http.WebPush.Authentication;

namespace Adita.Varesma.Infrastructure.Notifications.WebPush;

public sealed class WebPushDeliverer(
    IServiceScopeFactory scopeFactory,
    IOptions<WebPushOptions> options,
    ILogger<WebPushDeliverer> logger)
{
    #region Private Fields

    private static readonly JsonSerializerOptions PayloadJson = new(JsonSerializerDefaults.Web);

    private readonly Lazy<PushServiceClient> _client = new(() => new PushServiceClient());

    private readonly Lazy<VapidAuthentication> _vapid = new(() =>
    {
        var o = options.Value;
        return new VapidAuthentication(o.PublicKey!, o.PrivateKey!) { Subject = o.Subject };
    });

    #endregion Private Fields

    #region Public Methods

    public async Task DeliverAsync(PushWork work, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(work);

        var config = options.Value;
        if (!config.IsConfigured)
        {
            logger.LogWarning("WebPush belum dikonfigurasi (Subject/PublicKey/PrivateKey); notifikasi dilewati.");
            return;
        }

        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        IQueryable<WebPushSubscription> query = db.WebPushSubscriptions;
        if (work.UserIds is { } userIds)
            query = query.Where(s => userIds.Contains(s.UserId));

        var subscriptions = await query.ToListAsync(cancellationToken);
        if (subscriptions.Count == 0)
            return;

        var payload = JsonSerializer.Serialize(new
        {
            title = work.Message.Title,
            body = work.Message.Body,
            url = work.Message.Url,
            tag = work.Message.Tag
        }, PayloadJson);

        var expired = new ConcurrentBag<Guid>();

        await Parallel.ForEachAsync(
            subscriptions,
            new ParallelOptions
            {
                MaxDegreeOfParallelism = Math.Max(1, config.MaxConcurrency),
                CancellationToken = cancellationToken
            },
            async (subscription, token) =>
            {
                var target = new PushSubscription { Endpoint = subscription.Endpoint };
                target.SetKey(PushEncryptionKeyName.P256DH, subscription.P256dh);
                target.SetKey(PushEncryptionKeyName.Auth, subscription.Auth);

                var message = new PushMessage(payload) { TimeToLive = config.TimeToLiveSeconds };

                try
                {
                    await _client.Value.RequestPushMessageDeliveryAsync(target, message, _vapid.Value, token);
                }
                catch (PushServiceClientException ex) when (ex.StatusCode is HttpStatusCode.Gone or HttpStatusCode.NotFound)
                {
                    // Subscription sudah dicabut user/browser; hapus supaya tidak dicoba lagi.
                    expired.Add(subscription.Id);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.LogWarning(ex, "Gagal mengirim push ke subscription {SubscriptionId}.", subscription.Id);
                }
            });

        if (expired.IsEmpty)
            return;

        var expiredIds = expired.ToHashSet();
        db.WebPushSubscriptions.RemoveRange(subscriptions.Where(s => expiredIds.Contains(s.Id)));
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("{Count} subscription kedaluwarsa dihapus.", expiredIds.Count);
    }

    #endregion Public Methods
}
