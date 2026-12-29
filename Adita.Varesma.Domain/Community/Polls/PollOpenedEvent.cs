using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Community.Polls
{
    public sealed record PollOpenedEvent(
        Guid PollId,
        string Question,
        DateTime ClosesAtUtc) : DomainEvent;
}
