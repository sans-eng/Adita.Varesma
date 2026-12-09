using Adita.Varesma.Domain.Community.Polls;

namespace Adita.Varesma.Application.Community.Polls
{
    public sealed record PollDetailDto(
      Guid Id,
      string Question,
      string? Description,
      bool AllowMultipleChoices,
      bool IsAnonymous,
      PollStatus Status,
      DateTime ClosesAtUtc,
      int TotalVoters,
      IReadOnlyList<PollOptionResultDto> Options,
      IReadOnlyList<Guid> CurrentResidentVotedOptionIds);
}
