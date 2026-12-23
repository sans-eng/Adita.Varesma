using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Operations.Patrols.Responses;
using Adita.Varesma.Domain.Operations.Patrols;
using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed record CreatePatrolScheduleCommand(
    DateOnly PatrolDate,
    string GroupName,
    IReadOnlyList<Guid> ResidentIds,
    string? Notes = null) : IRequest<Outcome<CreatePatrolScheduleResponse, PatrolError>>;