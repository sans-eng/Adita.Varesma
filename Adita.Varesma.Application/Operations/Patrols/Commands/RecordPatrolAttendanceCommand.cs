using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Operations.Patrols;
using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed record RecordPatrolAttendanceCommand(
    Guid ScheduleId,
    Guid ResidentId,
    PatrolAttendanceStatus Status,
    string? Note = null) : IRequest<Outcome<Unit, PatrolError>>;