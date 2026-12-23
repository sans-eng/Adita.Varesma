using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Operations.Patrols;
using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed record CompletePatrolScheduleCommand(
    Guid ScheduleId,
    string? ReportNotes = null) : IRequest<Outcome<Unit, PatrolError>>;