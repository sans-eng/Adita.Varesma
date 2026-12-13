using Adita.Varesma.Application.Operations.Patrols;
using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed class CompletePatrolScheduleCommandHandler(
    PatrolManager patrolManager)
    : IRequestHandler<CompletePatrolScheduleCommand>
{
    #region Private Fields

    private readonly PatrolManager _patrolManager = patrolManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        CompletePatrolScheduleCommand request,
        CancellationToken cancellationToken)
    {
        await _patrolManager.CompleteScheduleAsync(
            request.ScheduleId,
            request.ReportNotes,
            cancellationToken);
    }

    #endregion Public Methods
}