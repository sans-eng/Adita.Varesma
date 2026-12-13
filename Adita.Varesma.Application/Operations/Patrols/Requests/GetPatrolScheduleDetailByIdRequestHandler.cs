using Adita.Varesma.Application.Abstractions.Operations.Patrols;
using Adita.Varesma.Application.Operations.Patrols.Responses;
using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Requests;

public sealed class GetPatrolScheduleDetailByIdRequestHandler(
    IPatrolQueryService patrolQueryService)
    : IRequestHandler<GetPatrolScheduleDetailByIdRequest, GetPatrolScheduleDetailByIdResponse>
{
    #region Private Fields

    private readonly IPatrolQueryService _patrolQueryService = patrolQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<GetPatrolScheduleDetailByIdResponse> Handle(
        GetPatrolScheduleDetailByIdRequest request,
        CancellationToken cancellationToken)
    {
        var schedule = await _patrolQueryService.GetDetailByIdAsync(
            request.Id,
            cancellationToken);

        return new GetPatrolScheduleDetailByIdResponse(schedule);
    }

    #endregion Public Methods
}