using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Residency
{
    public class CommitteeMember : Entity<Guid>
    {
        public CommitteeMember() : base(Guid.CreateVersion7()) { }

        public required Guid ResidentId { get; set; }
        public required string Position { get; set; }
        public required string Period { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
