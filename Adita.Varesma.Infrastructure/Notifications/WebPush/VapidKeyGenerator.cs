using System.Security.Cryptography;

namespace Adita.Varesma.Infrastructure.Notifications.WebPush;

public static class VapidKeyGenerator
{
    #region Public Methods

    // Pasangan key ECDSA P-256 dalam base64url, format yang dipakai VAPID dan pushManager.subscribe().
    public static (string PublicKey, string PrivateKey) Generate()
    {
        using var ecdsa = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var parameters = ecdsa.ExportParameters(true);

        byte[] publicKey = [0x04, .. parameters.Q.X!, .. parameters.Q.Y!];

        return (ToBase64Url(publicKey), ToBase64Url(parameters.D!));
    }

    #endregion Public Methods

    #region Private Methods

    private static string ToBase64Url(byte[] data) =>
        Convert.ToBase64String(data).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    #endregion Private Methods
}
