using Adita.Varesma.Application.Abstractions.Operations.Patrols;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Operations.Patrols;
using Adita.Varesma.Domain.Operations.Patrols;
using MediatR;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed class AssignPatrolMemberCommandHandler(
    IPatrolManager patrolManager)
    : IRequestHandler<AssignPatrolMemberCommand, Outcome<Unit, PatrolError>>
{
    #region Private Fields

    private readonly IPatrolManager _patrolManager = patrolManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, PatrolError>> Handle(
        AssignPatrolMemberCommand request,
        CancellationToken cancellationToken)
    {
        return await _patrolManager.AssignMemberAsync(
            request.ScheduleId,
            request.ResidentId,
            cancellationToken);
    }

    #endregion Public Methods
}