using Adita.Varesma.Application.Abstractions.Operations.Patrols;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Extensions;
using Adita.Varesma.Application.Operations.Patrols.Responses;
using Adita.Varesma.Domain.Operations.Patrols;
using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed class CreatePatrolScheduleCommandHandler(
    IPatrolManager patrolManager)
    : IRequestHandler<CreatePatrolScheduleCommand, Outcome<CreatePatrolScheduleResponse, PatrolError>>
{
    #region Private Fields

    private readonly IPatrolManager _patrolManager = patrolManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<CreatePatrolScheduleResponse, PatrolError>> Handle(
        CreatePatrolScheduleCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _patrolManager.CreateScheduleAsync(
            request.PatrolDate,
            request.GroupName,
            request.ResidentIds,
            request.Notes,
            cancellationToken);

        return result.Map(id => new CreatePatrolScheduleResponse(id));
    }

    #endregion Public Methods
}