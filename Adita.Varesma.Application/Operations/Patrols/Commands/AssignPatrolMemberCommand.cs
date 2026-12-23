using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Operations.Patrols;
using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed record AssignPatrolMemberCommand(
    Guid ScheduleId,
    Guid ResidentId) : IRequest<Outcome<Unit, PatrolError>>;