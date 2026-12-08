namespace Adita.Varesma.Domain.Abstractions
{
    public interface IAggregateRoot<TKey> : IEntity<TKey>
        where TKey : IEquatable<TKey>
    {
    }
}
