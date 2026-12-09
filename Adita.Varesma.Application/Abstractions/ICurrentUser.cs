namespace Adita.Varesma.Application.Abstractions;

public interface ICurrentUser
{
    #region Properties

    Guid UserId { get; }
    Guid? ResidentId { get; }
    bool IsAuthenticated { get; }

    #endregion Properties
}