namespace Adita.Varesma.Domain.Abstractions
{
    public interface IDomainEvent
    {
        #region Properties
        Guid EventId { get; }
        DateTime OccurredOnUtc { get; }
        #endregion Properties
    }
}
