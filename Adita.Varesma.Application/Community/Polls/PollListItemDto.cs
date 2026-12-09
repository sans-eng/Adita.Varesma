using Adita.Varesma.Domain.Community.Polls;

namespace Adita.Varesma.Application.Community.Polls
{
    public sealed record PollListItemDto(
     Guid Id,
     string Question,
     PollStatus Status,
     DateTime ClosesAtUtc,
     int TotalVotes);
}
