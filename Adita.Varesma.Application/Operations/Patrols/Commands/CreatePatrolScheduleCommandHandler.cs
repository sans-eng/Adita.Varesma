using Adita.Varesma.Application.Operations.Patrols;
using Adita.Varesma.Application.Operations.Patrols.Responses;
using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed class CreatePatrolScheduleCommandHandler(
    PatrolManager patrolManager)
    : IRequestHandler<CreatePatrolScheduleCommand, CreatePatrolScheduleResponse>
{
    #region Private Fields

    private readonly PatrolManager _patrolManager = patrolManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<CreatePatrolScheduleResponse> Handle(
        CreatePatrolScheduleCommand request,
        CancellationToken cancellationToken)
    {
        var id = await _patrolManager.CreateScheduleAsync(
            request.PatrolDate,
            request.GroupName,
            request.ResidentIds,
            request.Notes,
            cancellationToken);

        return new CreatePatrolScheduleResponse(id);
    }

    #endregion Public Methods
}