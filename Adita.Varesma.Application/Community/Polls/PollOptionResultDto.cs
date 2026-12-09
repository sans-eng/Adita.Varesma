namespace Adita.Varesma.Application.Community.Polls
{
    public sealed record PollOptionResultDto(
     Guid Id,
     string Label,
     int SortOrder,
     int VoteCount,
     double Percentage);
}
