using Adita.Varesma.Domain.Abstractions;

namespace Adita.Varesma.Domain.Primitives
{
    public abstract class AggregateRoot<TKey> : Entity<TKey> where TKey : notnull
    {
        #region Private Fields
        private readonly List<IDomainEvent> _domainEvents = [];
        #endregion Private Fields

        #region Public Properties
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents;
        #endregion Public Properties

        #region Public Methods
        public void ClearDomainEvents() => _domainEvents.Clear();
        #endregion Public Methods

        #region Protected Methods
        protected void Raise(IDomainEvent e) => _domainEvents.Add(e);
        #endregion Protected Methods
    }
}
