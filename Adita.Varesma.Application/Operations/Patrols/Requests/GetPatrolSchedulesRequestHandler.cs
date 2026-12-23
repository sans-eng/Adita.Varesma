using Adita.Varesma.Application.Abstractions.Operations.Patrols;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Operations.Patrols.Responses;
using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Requests;

public sealed class GetPatrolSchedulesRequestHandler(
    IPatrolQueryService patrolQueryService)
    : IRequestHandler<GetPatrolSchedulesRequest, Outcome<GetPatrolSchedulesResponse>>
{
    #region Private Fields

    private readonly IPatrolQueryService _patrolQueryService = patrolQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetPatrolSchedulesResponse>> Handle(
        GetPatrolSchedulesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _patrolQueryService.GetPagedAsync(
            request.Filter,
            cancellationToken);

        return new GetPatrolSchedulesResponse(result);
    }

    #endregion Public Methods
}