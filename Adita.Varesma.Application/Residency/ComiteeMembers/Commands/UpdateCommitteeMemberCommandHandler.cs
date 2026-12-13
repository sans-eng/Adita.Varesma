using Adita.Varesma.Application.Residency.ComiteeMembers;
using MediatR;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Commands;

public sealed class UpdateCommitteeMemberCommandHandler(
    CommitteeMemberManager committeeMemberManager)
    : IRequestHandler<UpdateCommitteeMemberCommand>
{
    #region Private Fields

    private readonly CommitteeMemberManager _committeeMemberManager = committeeMemberManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        UpdateCommitteeMemberCommand request,
        CancellationToken cancellationToken)
    {
        await _committeeMemberManager.UpdateAsync(
            request.Id,
            request.Position,
            request.Period,
            cancellationToken);
    }

    #endregion Public Methods
}