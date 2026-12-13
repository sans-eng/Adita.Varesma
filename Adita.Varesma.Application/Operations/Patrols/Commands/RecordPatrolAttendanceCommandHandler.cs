using Adita.Varesma.Application.Operations.Patrols;
using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed class RecordPatrolAttendanceCommandHandler(
    PatrolManager patrolManager)
    : IRequestHandler<RecordPatrolAttendanceCommand>
{
    #region Private Fields

    private readonly PatrolManager _patrolManager = patrolManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        RecordPatrolAttendanceCommand request,
        CancellationToken cancellationToken)
    {
        await _patrolManager.RecordAttendanceAsync(
            request.ScheduleId,
            request.ResidentId,
            request.Status,
            request.Note,
            cancellationToken);
    }

    #endregion Public Methods
}