using Adita.Varesma.Domain.Primitives;

namespace Adita.Varesma.Domain.Households
{
    public class CommitteeMember : Entity<Guid>
    {
        public required Guid ResidentId { get; set; }
        public required string Position { get; set; }
        public required string Period { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
