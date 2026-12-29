using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Operations.Patrols;

namespace Adita.Varesma.Application.Jobs;

public sealed class SendPatrolRemindersJob(IPatrolScheduleRepository scheduleRepository, IUnitOfWork unitOfWork)
{
    #region Constants

    private const int MaxSchedulesPerRun = 500;

    #endregion Constants

    #region Public Methods

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        var today = JobClock.Today;
        var tomorrow = today.AddDays(1);

        var page = await scheduleRepository.GetPagedAsync(
            1,
            MaxSchedulesPerRun,
            schedule => schedule.Id,
            schedule => !schedule.IsCompleted
                && schedule.ReminderSentAtUtc == null
                && schedule.PatrolDate >= today
                && schedule.PatrolDate <= tomorrow,
            cancellationToken: cancellationToken);

        var remindedCount = 0;
        foreach (var scheduleId in page.Items)
        {
            var schedule = await scheduleRepository.GetWithMembersByIdAsync(scheduleId, cancellationToken);
            if (schedule is not null && schedule.SendReminder(today))
                remindedCount++;
        }

        if (remindedCount > 0)
            await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion Public Methods
}
