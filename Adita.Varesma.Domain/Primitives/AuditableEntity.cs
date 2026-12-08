using Adita.Varesma.Domain.Abstractions;

namespace Adita.Varesma.Domain.Primitives
{
    public abstract class AuditableEntity<TId> : Entity<TId>, IAuditable
    where TId : notnull
    {
        #region Public Properties
        public DateTime CreatedOnUtc { get; private set; }
        public string? CreatedBy { get; private set; }
        public DateTime? ModifiedOnUtc { get; private set; }
        public string? ModifiedBy { get; private set; }
        #endregion Public Properties
    }
}
