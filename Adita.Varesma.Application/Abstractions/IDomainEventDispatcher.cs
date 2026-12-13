using Adita.Varesma.Domain.Abstractions;

namespace Adita.Varesma.Application.Abstractions;

public interface IDomainEventDispatcher
{
    #region Methods

    Task DispatchAsync(
        IEnumerable<IDomainEvent> domainEvents,
        CancellationToken cancellationToken = default);

    #endregion Methods
}