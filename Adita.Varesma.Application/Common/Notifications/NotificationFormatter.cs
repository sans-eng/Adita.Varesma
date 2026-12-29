using System.Globalization;
using Adita.Varesma.Application.Resources;

namespace Adita.Varesma.Application.Common.Notifications;

internal static class NotificationFormatter
{
    #region Private Fields

    private static readonly TimeSpan LocalOffset = TimeSpan.FromHours(7);

    #endregion Private Fields

    #region Public Methods

    public static string DateTimeText(DateTime utc) =>
        string.Format(NotificationMessages.DateTimeWithZone, utc.Add(LocalOffset).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture));

    public static string DateText(DateOnly date) =>
        date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    public static string CurrencyText(decimal amount) =>
        string.Format(NotificationMessages.CurrencyWithSymbol, amount.ToString("N0", CultureInfo.InvariantCulture).Replace(',', '.'));

    #endregion Public Methods
}
