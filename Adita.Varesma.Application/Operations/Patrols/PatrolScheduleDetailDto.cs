namespace Adita.Varesma.Application.Operations.Patrols
{
    public sealed record PatrolScheduleDetailDto(
     Guid Id,
     DateOnly PatrolDate,
     string GroupName,
     string? Notes,
     bool IsCompleted,
     IReadOnlyList<PatrolMemberDetailDto> Members);
}
