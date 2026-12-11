using Adita.Varesma.Domain.Primitives;
using System.Linq.Expressions;

namespace Adita.Varesma.Application.Abstractions;

public interface IRepository<TEntity> where TEntity : Entity<Guid>
{
    #region Methods
    Task<PagedResult<TResult>> GetPagedAsync<TResult>(
            int page,
            int pageSize,
            Expression<Func<TEntity, TResult>> selector,
            Expression<Func<TEntity, bool>>? predicate = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
            CancellationToken cancellationToken = default);
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    void Add(TEntity entity);
    void Update(TEntity entity);
    void Remove(TEntity entity);
    Task<int> CountAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);
    #endregion Methods
}