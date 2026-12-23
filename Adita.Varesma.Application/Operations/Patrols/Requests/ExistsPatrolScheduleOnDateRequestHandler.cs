using Adita.Varesma.Application.Abstractions.Operations.Patrols;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Operations.Patrols.Responses;
using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Requests;

public sealed class ExistsPatrolScheduleOnDateRequestHandler(
    IPatrolQueryService patrolQueryService)
    : IRequestHandler<ExistsPatrolScheduleOnDateRequest, Outcome<ExistsPatrolScheduleOnDateResponse>>
{
    #region Private Fields

    private readonly IPatrolQueryService _patrolQueryService = patrolQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<ExistsPatrolScheduleOnDateResponse>> Handle(
        ExistsPatrolScheduleOnDateRequest request,
        CancellationToken cancellationToken)
    {
        var exists = await _patrolQueryService.ExistsOnDateAsync(
            request.PatrolDate,
            cancellationToken);

        return new ExistsPatrolScheduleOnDateResponse(exists);
    }

    #endregion Public Methods
}