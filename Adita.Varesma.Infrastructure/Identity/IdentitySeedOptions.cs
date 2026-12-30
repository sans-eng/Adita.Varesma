namespace Adita.Varesma.Infrastructure.Identity;

public sealed class IdentitySeedOptions
{
    #region Public Fields

    public const string SectionName = "IdentitySeed";

    #endregion Public Fields

    #region Public Properties

    public string AdminUserName { get; set; } = "admin";
    public string AdminEmail { get; set; } = "admin@varesma.local";

    /// <summary>
    /// Kosong = di Development dibuat password acak dan dicatat di log; di luar Development admin tidak dibuat.
    /// </summary>
    public string? AdminPassword { get; set; }

    #endregion Public Properties
}
