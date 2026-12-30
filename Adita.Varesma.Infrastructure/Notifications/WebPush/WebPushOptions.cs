namespace Adita.Varesma.Infrastructure.Notifications.WebPush;

public sealed class WebPushOptions
{
    #region Constants

    public const string SectionName = "WebPush";

    #endregion Constants

    #region Public Properties

    // Kontak pemilik server (mailto:admin@domain atau https://domain); diwajibkan oleh spesifikasi VAPID.
    public string? Subject { get; set; }

    public string? PublicKey { get; set; }

    public string? PrivateKey { get; set; }

    // Berapa lama push service menyimpan pesan bila perangkat sedang offline.
    public int TimeToLiveSeconds { get; set; } = 24 * 60 * 60;

    public int MaxConcurrency { get; set; } = 10;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(Subject) &&
        !string.IsNullOrWhiteSpace(PublicKey) &&
        !string.IsNullOrWhiteSpace(PrivateKey);

    #endregion Public Properties
}
