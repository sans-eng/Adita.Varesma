using Adita.Varesma.Domain.Abstractions;
using System.Security.Cryptography;

namespace Adita.Varesma.Domain.Common
{
    public abstract class AggregateRoot<TKey> : Entity<TKey>, IHasDomainEvents where TKey : notnull
    {
        #region Private Fields
        private readonly List<IDomainEvent> _domainEvents = [];
        #endregion Private Fields

        #region Constructors
        protected AggregateRoot() { }
        protected AggregateRoot(TKey id) : base(id) { }
        #endregion

        #region Public Properties
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents;
        #endregion Public Properties

        #region Public Methods
        public void ClearDomainEvents() => _domainEvents.Clear();
        #endregion Public Methods

        #region Protected Methods
        protected void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
        protected void Raise(IDomainEvent e) => _domainEvents.Add(e);
        #endregion Protected Methods
    }
}
