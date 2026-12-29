using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Operations.Patrols
{
    public sealed record PatrolScheduledEvent(
        Guid PatrolScheduleId,
        DateOnly PatrolDate,
        string GroupName) : DomainEvent;
}
