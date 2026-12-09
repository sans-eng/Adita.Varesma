using Adita.Varesma.Domain.Abstractions;

namespace Adita.Varesma.Application.Abstractions
{
    public interface IDomainEventHandler<in TEvent> where TEvent : IDomainEvent
    {
        #region Methods

        Task HandleAsync(TEvent domainEvent, CancellationToken cancellationToken = default);

        #endregion Methods
    }
}
