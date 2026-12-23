using Adita.Varesma.Application.Abstractions.Operations.Patrols;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Operations.Patrols;
using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed class RecordPatrolAttendanceCommandHandler(
    IPatrolManager patrolManager)
    : IRequestHandler<RecordPatrolAttendanceCommand, Outcome<Unit, PatrolError>>
{
    #region Private Fields

    private readonly IPatrolManager _patrolManager = patrolManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, PatrolError>> Handle(
        RecordPatrolAttendanceCommand request,
        CancellationToken cancellationToken)
    {

        return await _patrolManager.RecordAttendanceAsync(
            request.ScheduleId,
            request.ResidentId,
            request.Status,
            request.Note,
            cancellationToken);
    }

    #endregion Public Methods
}