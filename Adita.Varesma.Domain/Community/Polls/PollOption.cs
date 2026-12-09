using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Domain.Community.Polls
{
    public class PollOption : Entity<Guid>
    {
        #region Constructors
        private PollOption() { }

        internal PollOption(Guid pollId, string label, int sortOrder) : base(Guid.CreateVersion7())
        {
            if (string.IsNullOrWhiteSpace(label))
                throw new DomainException(DomainMessages.PollEmptyOption, DomainExceptionCodes.PollEmptyOption);

            PollId = pollId;
            Label = label.Trim();
            SortOrder = sortOrder;
        }
        #endregion Constructors
        #region Public properties
        public Guid PollId { get; private set; }
        public string Label { get; private set; } = null!;
        public int SortOrder { get; private set; }
        #endregion Public properties
    }
}
