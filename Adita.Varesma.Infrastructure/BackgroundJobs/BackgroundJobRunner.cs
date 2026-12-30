using Adita.Varesma.Application.Jobs;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Adita.Varesma.Infrastructure.BackgroundJobs;

public sealed class BackgroundJobRunner(
    InMemoryBackgroundJobScheduler scheduler,
    ILogger<BackgroundJobRunner> logger) : BackgroundService
{
    #region Private Fields

    private static readonly TimeSpan TickInterval = TimeSpan.FromSeconds(30);

    #endregion Private Fields

    #region Protected Methods

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        RecurringJobRegistrar.Register(scheduler);

        using var timer = new PeriodicTimer(TickInterval);

        try
        {
            do
            {
                try
                {
                    await scheduler.RunDueJobsAsync(stoppingToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.LogError(ex, "Background job runner gagal memproses antrean.");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException)
        {
        }
    }

    #endregion Protected Methods
}
