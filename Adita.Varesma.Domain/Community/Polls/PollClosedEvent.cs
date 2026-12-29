using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Community.Polls
{
    public sealed record PollClosedEvent(
        Guid PollId,
        string Question,
        Guid CreatedByUserId) : DomainEvent;
}
