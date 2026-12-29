using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Domain.Community.Polls
{
    public class Poll : AggregateRoot<Guid>
    {
        private readonly List<PollOption> _options = [];

        public string Question { get; private set; } = null!;
        public string? Description { get; private set; }
        public bool AllowMultipleChoices { get; private set; }
        public bool IsAnonymous { get; private set; }
        public PollStatus Status { get; private set; }
        public DateTime ClosesAtUtc { get; private set; }
        public Guid CreatedByUserId { get; private set; }

        public IReadOnlyCollection<PollOption> Options => _options.AsReadOnly();

        private Poll() { }

        public Poll(
            string question,
            DateTime closesAtUtc,
            Guid createdByUserId,
            bool allowMultipleChoices = false,
            bool isAnonymous = false,
            string? description = null) : base(Guid.CreateVersion7())
        {
            if (string.IsNullOrWhiteSpace(question))
                throw new DomainException(DomainErrorMessages.PollEmptyQuestion, DomainErrorCodes.PollEmptyQuestion);

            Question = question.Trim();
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            ClosesAtUtc = closesAtUtc;
            CreatedByUserId = createdByUserId;
            AllowMultipleChoices = allowMultipleChoices;
            IsAnonymous = isAnonymous;
            Status = PollStatus.Draft;
        }

        public void AddOption(string label)
        {
            if (Status != PollStatus.Draft)
                throw new DomainException(DomainErrorMessages.PollLocked, DomainErrorCodes.PollLocked);

            if (_options.Any(o => o.Label.Equals(label.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new DomainException(DomainErrorMessages.PollDuplicateOption, DomainErrorCodes.PollDuplicateOption);

            _options.Add(new PollOption(Id, label, _options.Count + 1));
        }

        public void Open()
        {
            if (_options.Count < 2)
                throw new DomainException(DomainErrorMessages.PollInsufficientOptions, DomainErrorCodes.PollInsufficientOptions);

            if (Status == PollStatus.Open)
                return;

            Status = PollStatus.Open;

            AddDomainEvent(new PollOpenedEvent(Id, Question, ClosesAtUtc));
        }

        public void Close()
        {
            if (Status == PollStatus.Closed)
                return;

            Status = PollStatus.Closed;

            AddDomainEvent(new PollClosedEvent(Id, Question, CreatedByUserId));
        }
    }
}
