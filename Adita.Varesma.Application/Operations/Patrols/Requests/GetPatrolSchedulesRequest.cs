using Adita.Varesma.Application.Operations.Patrols;
using Adita.Varesma.Application.Operations.Patrols.Responses;
using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Requests;

public sealed record GetPatrolSchedulesRequest(
    PatrolScheduleQueryFilter Filter) : IRequest<GetPatrolSchedulesResponse>;