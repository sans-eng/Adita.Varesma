using Adita.Varesma.Application.Operations.Patrols.Responses;
using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed record CreatePatrolScheduleCommand(
    DateOnly PatrolDate,
    string GroupName,
    IReadOnlyList<Guid> ResidentIds,
    string? Notes = null) : IRequest<CreatePatrolScheduleResponse>;