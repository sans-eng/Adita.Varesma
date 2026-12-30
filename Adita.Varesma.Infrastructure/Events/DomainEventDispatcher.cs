using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Concurrent;
using System.Reflection;

namespace Adita.Varesma.Infrastructure.Events;

public sealed class DomainEventDispatcher(IServiceProvider serviceProvider) : IDomainEventDispatcher
{
    #region Private Fields

    private static readonly ConcurrentDictionary<Type, Invoker> Invokers = new();

    private static readonly MethodInfo CreateInvokerMethod =
        typeof(DomainEventDispatcher).GetMethod(nameof(CreateInvoker), BindingFlags.NonPublic | BindingFlags.Static)!;

    #endregion Private Fields

    #region Public Methods

    public async Task DispatchAsync(
        IEnumerable<IDomainEvent> domainEvents,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(domainEvents);

        foreach (var domainEvent in domainEvents)
        {
            var invoker = Invokers.GetOrAdd(domainEvent.GetType(), BuildInvoker);
            await invoker(serviceProvider, domainEvent, cancellationToken);
        }
    }

    #endregion Public Methods

    #region Private Methods

    private static Invoker BuildInvoker(Type eventType) =>
        (Invoker)CreateInvokerMethod.MakeGenericMethod(eventType).Invoke(null, null)!;

    private static Invoker CreateInvoker<TEvent>() where TEvent : IDomainEvent =>
        async (provider, domainEvent, cancellationToken) =>
        {
            foreach (var handler in provider.GetServices<IDomainEventHandler<TEvent>>())
            {
                await handler.HandleAsync((TEvent)domainEvent, cancellationToken);
            }
        };

    #endregion Private Methods

    #region Nested Types

    private delegate Task Invoker(IServiceProvider provider, IDomainEvent domainEvent, CancellationToken cancellationToken);

    #endregion Nested Types
}
