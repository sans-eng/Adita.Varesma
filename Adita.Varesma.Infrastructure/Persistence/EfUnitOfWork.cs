using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Adita.Varesma.Infrastructure.Persistence;

public sealed class EfUnitOfWork(
    AppDbContext context,
    IDomainEventDispatcher domainEventDispatcher,
    ICurrentUser? currentUser = null) : IUnitOfWork
{
    #region Private Fields

    private const int MaxDispatchRounds = 10;

    #endregion Private Fields

    #region Public Methods

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Event di-dispatch sebelum commit supaya perubahan dari handler (mis. saldo kas
        // saat pembayaran diverifikasi) tersimpan atomik bersama aggregate pemicunya.
        await DispatchDomainEventsAsync(cancellationToken);

        StampAuditFields();

        return await context.SaveChangesAsync(cancellationToken);
    }

    public async Task ExecuteInTransactionAsync(
        Func<CancellationToken, Task> action,
        CancellationToken cancellationToken = default)
    {
        await ExecuteInTransactionAsync<object?>(async ct =>
        {
            await action(ct);
            return null;
        }, cancellationToken);
    }

    public async Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> action,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(action);

        if (context.Database.CurrentTransaction is not null)
            return await action(cancellationToken);

        var strategy = context.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async ct =>
        {
            await using var transaction = await context.Database.BeginTransactionAsync(ct);

            var result = await action(ct);

            await transaction.CommitAsync(ct);
            return result;
        }, cancellationToken);
    }

    #endregion Public Methods

    #region Private Methods

    private async Task DispatchDomainEventsAsync(CancellationToken cancellationToken)
    {
        for (var round = 0; round < MaxDispatchRounds; round++)
        {
            context.ChangeTracker.DetectChanges();

            var entities = context.ChangeTracker
                .Entries<IHasDomainEvents>()
                .Select(e => e.Entity)
                .Where(e => e.DomainEvents.Count > 0)
                .ToList();

            if (entities.Count == 0)
                return;

            var events = entities.SelectMany(e => e.DomainEvents).ToList();
            foreach (var entity in entities)
                entity.ClearDomainEvents();

            await domainEventDispatcher.DispatchAsync(events, cancellationToken);
        }

        throw new InvalidOperationException(
            $"Domain event dispatch tidak selesai setelah {MaxDispatchRounds} putaran. Kemungkinan ada handler yang saling memicu event.");
    }

    private void StampAuditFields()
    {
        context.ChangeTracker.DetectChanges();

        var now = DateTime.UtcNow;
        var actor = currentUser is { IsAuthenticated: true } ? currentUser.UserId.ToString() : null;

        foreach (var entry in context.ChangeTracker.Entries<IAuditable>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    Set(entry, nameof(IAuditable.CreatedOnUtc), now);
                    Set(entry, nameof(IAuditable.CreatedBy), actor);
                    break;

                case EntityState.Modified:
                    Set(entry, nameof(IAuditable.ModifiedOnUtc), now);
                    Set(entry, nameof(IAuditable.ModifiedBy), actor);
                    break;
            }
        }
    }

    private static void Set(EntityEntry entry, string propertyName, object? value) =>
        entry.Property(propertyName).CurrentValue = value;

    #endregion Private Methods
}
