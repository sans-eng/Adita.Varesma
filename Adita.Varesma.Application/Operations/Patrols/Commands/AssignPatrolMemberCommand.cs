using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed record AssignPatrolMemberCommand(
    Guid ScheduleId,
    Guid ResidentId) : IRequest;