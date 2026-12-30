namespace Adita.Varesma.Application.Abstractions.Notifications;

public interface IPushPublicKeyProvider
{
    #region Properties

    // Kunci publik VAPID (base64url) yang dipakai browser pada pushManager.subscribe().
    string? PublicKey { get; }

    #endregion Properties
}
