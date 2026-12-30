using Microsoft.AspNetCore.Identity;

namespace Adita.Varesma.Infrastructure.Identity;

public class ApplicationRole : IdentityRole<Guid>
{
    #region Public Constructors

    public ApplicationRole()
    {
        Id = Guid.CreateVersion7();
    }

    public ApplicationRole(string roleName) : this()
    {
        Name = roleName;
    }

    #endregion Public Constructors
}
