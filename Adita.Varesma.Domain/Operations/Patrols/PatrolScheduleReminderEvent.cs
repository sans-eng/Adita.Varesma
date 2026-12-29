using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Operations.Patrols
{
    public sealed record PatrolScheduleReminderEvent(
        Guid PatrolScheduleId,
        DateOnly PatrolDate,
        string GroupName,
        IReadOnlyList<Guid> MemberResidentIds) : DomainEvent;
}
