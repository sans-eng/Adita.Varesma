namespace Adita.Varesma.Infrastructure.Identity;

public static class AppRoles
{
    #region Public Fields

    public const string Admin = "Admin";
    public const string Committee = "Committee";
    public const string Resident = "Resident";

    public static readonly IReadOnlyList<string> All = [Admin, Committee, Resident];

    #endregion Public Fields
}
