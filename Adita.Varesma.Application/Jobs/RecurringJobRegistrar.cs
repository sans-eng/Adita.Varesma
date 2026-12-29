using Adita.Varesma.Application.Abstractions.BackgroundJobs;

namespace Adita.Varesma.Application.Jobs;

public static class RecurringJobRegistrar
{
    #region Constants

    // 01:00 UTC = 08:00 WIB
    private const string DailyMorningCron = "0 1 * * *";

    #endregion Constants

    #region Public Methods

    public static void Register(IBackgroundJobScheduler scheduler)
    {
        scheduler.AddOrUpdateRecurring<MarkOverdueBillsJob>(
            "bills-mark-overdue",
            job => job.RunAsync(CancellationToken.None),
            DailyMorningCron);

        scheduler.AddOrUpdateRecurring<MarkOverdueAssetLoansJob>(
            "asset-loans-mark-overdue",
            job => job.RunAsync(CancellationToken.None),
            DailyMorningCron);

        scheduler.AddOrUpdateRecurring<SendPatrolRemindersJob>(
            "patrols-send-reminders",
            job => job.RunAsync(CancellationToken.None),
            DailyMorningCron);
    }

    #endregion Public Methods
}
