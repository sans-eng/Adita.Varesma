using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed record CompletePatrolScheduleCommand(
    Guid ScheduleId,
    string? ReportNotes = null) : IRequest;