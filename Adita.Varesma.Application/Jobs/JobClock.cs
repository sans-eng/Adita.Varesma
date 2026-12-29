namespace Adita.Varesma.Application.Jobs;

internal static class JobClock
{
    #region Public Properties

    // Operasional RT/RW berjalan di WIB (UTC+7)
    public static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7));

    #endregion Public Properties
}
