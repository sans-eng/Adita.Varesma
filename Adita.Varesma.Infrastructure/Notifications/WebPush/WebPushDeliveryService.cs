using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Adita.Varesma.Infrastructure.Notifications.WebPush;

public sealed class WebPushDeliveryService(
    WebPushQueue queue,
    WebPushDeliverer deliverer,
    ILogger<WebPushDeliveryService> logger) : BackgroundService
{
    #region Protected Methods

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (var work in queue.Reader.ReadAllAsync(stoppingToken))
            {
                try
                {
                    await deliverer.DeliverAsync(work, stoppingToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.LogError(ex, "Pengiriman web push gagal.");
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    #endregion Protected Methods
}
