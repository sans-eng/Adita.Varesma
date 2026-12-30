using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Notifications;

// Satu baris = satu browser/perangkat milik user. Endpoint unik per perangkat.
public sealed class WebPushSubscription : AuditableEntity<Guid>
{
    #region Constants

    public const int MaxEndpointLength = 2048;
    public const int MaxKeyLength = 256;
    public const int MaxUserAgentLength = 500;

    #endregion Constants

    #region Constructors

    private WebPushSubscription() { }

    public WebPushSubscription(
        Guid userId,
        string endpoint,
        string p256dh,
        string auth,
        string? userAgent = null) : base(Guid.CreateVersion7())
    {
        UserId = userId;
        Refresh(userId, endpoint, p256dh, auth, userAgent);
    }

    #endregion Constructors

    #region Public Properties

    public Guid UserId { get; private set; }
    public string Endpoint { get; private set; } = null!;
    public string P256dh { get; private set; } = null!;
    public string Auth { get; private set; } = null!;
    public string? UserAgent { get; private set; }

    #endregion Public Properties

    #region Public Methods

    // Dipakai saat browser yang sama subscribe ulang (key berubah atau login sebagai user lain).
    public void Refresh(Guid userId, string endpoint, string p256dh, string auth, string? userAgent)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User id is required.", nameof(userId));

        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);
        ArgumentException.ThrowIfNullOrWhiteSpace(p256dh);
        ArgumentException.ThrowIfNullOrWhiteSpace(auth);

        UserId = userId;
        Endpoint = endpoint.Trim();
        P256dh = p256dh.Trim();
        Auth = auth.Trim();
        UserAgent = string.IsNullOrWhiteSpace(userAgent) ? null : Truncate(userAgent.Trim(), MaxUserAgentLength);
    }

    #endregion Public Methods

    #region Private Methods

    private static string Truncate(string value, int max) => value.Length <= max ? value : value[..max];

    #endregion Private Methods
}
