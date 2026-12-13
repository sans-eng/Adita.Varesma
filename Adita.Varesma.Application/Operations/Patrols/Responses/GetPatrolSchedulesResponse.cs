using Adita.Varesma.Application.Abstractions;

namespace Adita.Varesma.Application.Operations.Patrols.Responses;

public sealed record GetPatrolSchedulesResponse(
    PagedResult<PatrolScheduleListItemDto> Result);