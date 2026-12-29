using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Operations.Patrols
{
    public sealed record PatrolMemberAssignedEvent(
        Guid PatrolScheduleId,
        Guid ResidentId,
        DateOnly PatrolDate,
        string GroupName) : DomainEvent;
}
