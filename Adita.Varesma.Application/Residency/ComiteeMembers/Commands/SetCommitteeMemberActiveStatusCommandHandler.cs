using Adita.Varesma.Application.Residency.ComiteeMembers;
using MediatR;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Commands;

public sealed class SetCommitteeMemberActiveStatusCommandHandler(
    CommitteeMemberManager committeeMemberManager)
    : IRequestHandler<SetCommitteeMemberActiveStatusCommand>
{
    #region Private Fields

    private readonly CommitteeMemberManager _committeeMemberManager = committeeMemberManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        SetCommitteeMemberActiveStatusCommand request,
        CancellationToken cancellationToken)
    {
        await _committeeMemberManager.SetActiveStatusAsync(
            request.Id,
            request.IsActive,
            cancellationToken);
    }

    #endregion Public Methods
}