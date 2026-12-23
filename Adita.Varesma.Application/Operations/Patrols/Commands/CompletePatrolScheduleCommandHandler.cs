using Adita.Varesma.Application.Abstractions.Operations.Patrols;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Operations.Patrols;
using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed class CompletePatrolScheduleCommandHandler(
    IPatrolManager patrolManager)
    : IRequestHandler<CompletePatrolScheduleCommand, Outcome<Unit, PatrolError>>
{
    #region Private Fields

    private readonly IPatrolManager _patrolManager = patrolManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, PatrolError>> Handle(
        CompletePatrolScheduleCommand request,
        CancellationToken cancellationToken)
    {
        return await _patrolManager.CompleteScheduleAsync(
            request.ScheduleId,
            request.ReportNotes,
            cancellationToken);
    }

    #endregion Public Methods
}