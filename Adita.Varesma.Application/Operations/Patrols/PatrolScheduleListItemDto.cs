namespace Adita.Varesma.Application.Operations.Patrols
{
    public sealed record PatrolScheduleListItemDto(
      Guid Id,
      DateOnly PatrolDate,
      string GroupName,
      int MemberCount,
      int PresentCount,
      bool IsCompleted);
}
