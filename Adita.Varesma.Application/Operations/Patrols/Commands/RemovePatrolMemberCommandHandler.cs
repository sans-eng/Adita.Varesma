using Adita.Varesma.Application.Operations.Patrols;
using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed class RemovePatrolMemberCommandHandler(
    PatrolManager patrolManager)
    : IRequestHandler<RemovePatrolMemberCommand>
{
    #region Private Fields

    private readonly PatrolManager _patrolManager = patrolManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        RemovePatrolMemberCommand request,
        CancellationToken cancellationToken)
    {
        await _patrolManager.RemoveMemberAsync(
            request.ScheduleId,
            request.ResidentId,
            cancellationToken);
    }

    #endregion Public Methods
}