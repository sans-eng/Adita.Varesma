namespace Adita.Varesma.Application.Jobs;

internal static class JobClock
{
    #region Public Properties
    public static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7));

    #endregion Public Properties
}
