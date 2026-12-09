using Adita.Varesma.Domain.Primitives;

namespace Adita.Varesma.Application.Abstractions;

public interface IRepository<TEntity> where TEntity : Entity<Guid>
{
    #region Methods

    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    void Add(TEntity entity);
    void Update(TEntity entity);
    void Remove(TEntity entity);

    #endregion Methods
}