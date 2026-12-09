using Adita.Varesma.Domain.Primitives;

namespace Adita.Varesma.Domain.Community.Polls
{
    public class PollVote : Entity<Guid>
    {
        #region Constructors
        private PollVote() { }

        public PollVote(Guid pollId, Guid pollOptionId, Guid residentId) : base(Guid.CreateVersion7())
        {
            PollId = pollId;
            PollOptionId = pollOptionId;
            ResidentId = residentId;
            VotedAtUtc = DateTime.UtcNow;
        }
        #endregion Constructors

        #region Public properties
        public Guid PollId { get; private set; }
        public Guid PollOptionId { get; private set; }
        public Guid ResidentId { get; private set; }
        public DateTime VotedAtUtc { get; private set; }
        #endregion Public properties
    }
}
