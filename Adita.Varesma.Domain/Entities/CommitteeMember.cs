using Adita.Varesma.Domain.Abstractions.Entities;

namespace Adita.Varesma.Domain.Entities
{
    public class CommitteeMember : IEntity<Guid>
    {
        public Guid Id { get; set; }
        public Guid ResidentId { get; set; }
        public string Position { get; set; } = string.Empty;
        public string Period { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
