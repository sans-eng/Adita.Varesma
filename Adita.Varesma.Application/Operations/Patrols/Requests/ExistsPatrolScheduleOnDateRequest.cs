using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Operations.Patrols.Responses;
using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Requests;

public sealed record ExistsPatrolScheduleOnDateRequest(
    DateOnly PatrolDate) : IRequest<Outcome<ExistsPatrolScheduleOnDateResponse>>;