using Microsoft.AspNetCore.Identity;

namespace Adita.Varesma.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    #region Public Constructors

    public ApplicationUser()
    {
        Id = Guid.CreateVersion7();
    }

    public ApplicationUser(string userName) : this()
    {
        UserName = userName;
    }

    #endregion Public Constructors

    #region Public Properties

    /// <summary>
    /// Warga yang terhubung dengan akun ini (opsional, mis. akun admin teknis tidak punya).
    /// </summary>
    public Guid? ResidentId { get; set; }

    #endregion Public Properties
}
