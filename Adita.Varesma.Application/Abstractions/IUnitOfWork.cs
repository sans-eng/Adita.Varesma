namespace Adita.Varesma.Application.Abstractions;

public interface IUnitOfWork
{
    #region Methods

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    #endregion Methods
}