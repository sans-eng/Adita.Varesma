using Adita.Varesma.Application.Operations.Patrols;
using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed class AssignPatrolMemberCommandHandler(
    PatrolManager patrolManager)
    : IRequestHandler<AssignPatrolMemberCommand>
{
    #region Private Fields

    private readonly PatrolManager _patrolManager = patrolManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        AssignPatrolMemberCommand request,
        CancellationToken cancellationToken)
    {
        await _patrolManager.AssignMemberAsync(
            request.ScheduleId,
            request.ResidentId,
            cancellationToken);
    }

    #endregion Public Methods
}