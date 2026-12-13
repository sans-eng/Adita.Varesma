using System.Linq.Expressions;

namespace Adita.Varesma.Application.Abstractions.BackgroundJobs;

public interface IBackgroundJobScheduler
{
    #region Methods

    string Enqueue<TJob>(Expression<Func<TJob, Task>> methodCall);

    string Schedule<TJob>(
        Expression<Func<TJob, Task>> methodCall,
        TimeSpan delay);

    void AddOrUpdateRecurring<TJob>(
        string recurringJobId,
        Expression<Func<TJob, Task>> methodCall,
        string cronExpression);

    void RemoveRecurring(string recurringJobId);

    #endregion Methods
}