using Adita.Varesma.Domain.Abstractions;

namespace Adita.Varesma.Domain.Common
{
    public abstract class AuditableEntity<TId> : Entity<TId>, IAuditable
    where TId : notnull
    {
        #region Constructors
        protected AuditableEntity() { }
        protected AuditableEntity(TId id) : base(id) { }
        #endregion Constructors

        #region Public Properties
        public DateTime CreatedOnUtc { get; private set; }
        public string? CreatedBy { get; private set; }
        public DateTime? ModifiedOnUtc { get; private set; }
        public string? ModifiedBy { get; private set; }
        #endregion Public Properties
    }
}
