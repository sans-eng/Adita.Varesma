using Adita.Varesma.Domain.Abstractions;

namespace Adita.Varesma.Domain.Primitives
{
    public abstract class Entity<TKey> : IEntity<TKey>
        where TKey : notnull
    {
        #region Constructors
        protected Entity() { }
        protected Entity(TKey id) => Id = id;
        #endregion Constructors

        #region Public properties
        public TKey Id { get; protected set; } = default!;

        public override bool Equals(object? obj) =>
            obj is Entity<TKey> other && GetType() == other.GetType() && Id.Equals(other.Id);

        public override int GetHashCode() => Id.GetHashCode();
        #endregion Public properties
    }
}
