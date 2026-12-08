namespace Adita.Varesma.Domain.Abstractions
{
    public interface IHasDomainEvents
    {
        #region Properties
        IReadOnlyCollection<IDomainEvent> DomainEvents { get; }
        #endregion Properties

        #region Methods
        void ClearDomainEvents();
        #endregion Methods
    }
}
