using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed record RemovePatrolMemberCommand(
    Guid ScheduleId,
    Guid ResidentId) : IRequest;