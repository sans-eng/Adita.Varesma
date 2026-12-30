using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Common;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Adita.Varesma.Infrastructure.Persistence.Repositories;

public class EfRepository<TEntity>(AppDbContext context) : IRepository<TEntity> where TEntity : Entity<Guid>
{
    #region Protected Properties

    protected AppDbContext Context { get; } = context;
    protected DbSet<TEntity> Set => Context.Set<TEntity>();

    #endregion Protected Properties

    #region Public Methods

    public async Task<PagedResult<TResult>> GetPagedAsync<TResult>(
        int page,
        int pageSize,
        Expression<Func<TEntity, TResult>> selector,
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Max(pageSize, 1);

        IQueryable<TEntity> query = Set;
        if (predicate is not null)
            query = query.Where(predicate);

        var totalCount = await query.CountAsync(cancellationToken);

        // Guid v7 berurutan waktu, jadi Id descending = terbaru dulu dan paging tetap stabil.
        var ordered = orderBy is null ? query.OrderByDescending(x => x.Id) : orderBy(query);

        var items = await ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(selector)
            .ToListAsync(cancellationToken);

        return new PagedResult<TResult>(items, totalCount, page, pageSize);
    }

    public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Set.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public void Add(TEntity entity) => Set.Add(entity);

    public void Update(TEntity entity) => Set.Update(entity);

    public void Remove(TEntity entity) => Set.Remove(entity);

    public Task<int> CountAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        CancellationToken cancellationToken = default) =>
        predicate is null
            ? Set.CountAsync(cancellationToken)
            : Set.CountAsync(predicate, cancellationToken);

    public Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default) =>
        Set.AnyAsync(predicate, cancellationToken);

    #endregion Public Methods
}
