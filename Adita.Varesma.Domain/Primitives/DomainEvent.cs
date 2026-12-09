using Adita.Varesma.Domain.Abstractions;

namespace Adita.Varesma.Domain.Primitives
{
    public abstract record DomainEvent : IDomainEvent
    {
        #region Public properties
        public Guid EventId { get; } = Guid.CreateVersion7();
        public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
        #endregion Public properties
    }
}
