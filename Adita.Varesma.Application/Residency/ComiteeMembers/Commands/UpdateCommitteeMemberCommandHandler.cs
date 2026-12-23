using Adita.Varesma.Application.Abstractions.Residency.CommitteMembers;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Commands;

public sealed class UpdateCommitteeMemberCommandHandler(
    ICommitteeMemberManager committeeMemberManager)
    : IRequestHandler<UpdateCommitteeMemberCommand, Outcome<Unit, CommitteeError>>
{
    #region Private Fields

    private readonly ICommitteeMemberManager _committeeMemberManager = committeeMemberManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, CommitteeError>> Handle(
        UpdateCommitteeMemberCommand request,
        CancellationToken cancellationToken)
    {
        return await _committeeMemberManager.UpdateAsync(
            request.Id,
            request.Position,
            request.Period,
            cancellationToken);
    }

    #endregion Public Methods
}