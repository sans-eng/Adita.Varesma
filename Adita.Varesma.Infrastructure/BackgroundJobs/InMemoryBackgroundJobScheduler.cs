using Adita.Varesma.Application.Abstractions.BackgroundJobs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Cronos;
using System.Collections.Concurrent;
using System.Linq.Expressions;

namespace Adita.Varesma.Infrastructure.BackgroundJobs;

// Scheduler in-process: job hilang saat aplikasi restart. Ganti dengan Hangfire/Quartz untuk produksi.
public sealed class InMemoryBackgroundJobScheduler(
    IServiceScopeFactory scopeFactory,
    ILogger<InMemoryBackgroundJobScheduler> logger,
    TimeProvider timeProvider) : IBackgroundJobScheduler
{
    #region Private Fields

    private readonly ConcurrentDictionary<string, OneTimeJob> _oneTimeJobs = new();
    private readonly ConcurrentDictionary<string, RecurringJob> _recurringJobs = new();

    #endregion Private Fields

    #region Public Methods

    public string Enqueue<TJob>(Expression<Func<TJob, Task>> methodCall) =>
        Schedule(methodCall, TimeSpan.Zero);

    public string Schedule<TJob>(Expression<Func<TJob, Task>> methodCall, TimeSpan delay)
    {
        ArgumentNullException.ThrowIfNull(methodCall);

        var id = Guid.NewGuid().ToString("N");
        _oneTimeJobs[id] = new OneTimeJob(
            timeProvider.GetUtcNow().UtcDateTime + (delay < TimeSpan.Zero ? TimeSpan.Zero : delay),
            CreateInvoker(methodCall));

        return id;
    }

    public void AddOrUpdateRecurring<TJob>(
        string recurringJobId,
        Expression<Func<TJob, Task>> methodCall,
        string cronExpression)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(recurringJobId);
        ArgumentNullException.ThrowIfNull(methodCall);

        var cron = CronExpression.Parse(cronExpression);
        var next = cron.GetNextOccurrence(timeProvider.GetUtcNow(), TimeZoneInfo.Utc)?.UtcDateTime;

        _recurringJobs[recurringJobId] = new RecurringJob(cron, CreateInvoker(methodCall), next);
    }

    public void RemoveRecurring(string recurringJobId) => _recurringJobs.TryRemove(recurringJobId, out _);

    // Dipanggil oleh BackgroundJobRunner; public agar bisa dipicu langsung dari tes.
    public async Task RunDueJobsAsync(CancellationToken cancellationToken = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        foreach (var (id, job) in _oneTimeJobs.ToArray())
        {
            if (job.RunAtUtc > now || !_oneTimeJobs.TryRemove(id, out _))
                continue;

            await ExecuteAsync(id, job.Invoke, cancellationToken);
        }

        foreach (var (id, job) in _recurringJobs.ToArray())
        {
            if (job.NextRunUtc is not { } next || next > now)
                continue;

            var following = job.Cron.GetNextOccurrence(now, TimeZoneInfo.Utc, inclusive: false);
            _recurringJobs[id] = job with { NextRunUtc = following };

            await ExecuteAsync(id, job.Invoke, cancellationToken);
        }
    }

    #endregion Public Methods

    #region Private Methods

    private async Task ExecuteAsync(string id, Func<IServiceProvider, CancellationToken, Task> invoke, CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            await invoke(scope.ServiceProvider, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Background job {JobId} gagal dijalankan.", id);
        }
    }

    private static Func<IServiceProvider, CancellationToken, Task> CreateInvoker<TJob>(Expression<Func<TJob, Task>> methodCall)
    {
        var compiled = methodCall.Compile();

        return (provider, _) => compiled(ActivatorUtilities.GetServiceOrCreateInstance<TJob>(provider));
    }

    #endregion Private Methods

    #region Nested Types

    private sealed record OneTimeJob(DateTime RunAtUtc, Func<IServiceProvider, CancellationToken, Task> Invoke);

    private sealed record RecurringJob(CronExpression Cron, Func<IServiceProvider, CancellationToken, Task> Invoke, DateTime? NextRunUtc);

    #endregion Nested Types
}
