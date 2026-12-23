using Adita.Varesma.Application.Abstractions.Residency.CommitteMembers;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Commands;

public sealed class SetCommitteeMemberActiveStatusCommandHandler(
    ICommitteeMemberManager committeeMemberManager)
    : IRequestHandler<SetCommitteeMemberActiveStatusCommand, Outcome<Unit, CommitteeError>>
{
    #region Private Fields

    private readonly ICommitteeMemberManager _committeeMemberManager = committeeMemberManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, CommitteeError>> Handle(
        SetCommitteeMemberActiveStatusCommand request,
        CancellationToken cancellationToken)
    {
        return await _committeeMemberManager.SetActiveStatusAsync(
            request.Id,
            request.IsActive,
            cancellationToken);
    }

    #endregion Public Methods
}