using Adita.Varesma.Application.Residency.ComiteeMembers;
using Adita.Varesma.Application.Residency.ComiteeMembers.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Commands;

public sealed class CreateCommitteeMemberCommandHandler(
    CommitteeMemberManager committeeMemberManager)
    : IRequestHandler<CreateCommitteeMemberCommand, CreateCommitteeMemberResponse>
{
    #region Private Fields

    private readonly CommitteeMemberManager _committeeMemberManager = committeeMemberManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<CreateCommitteeMemberResponse> Handle(
        CreateCommitteeMemberCommand request,
        CancellationToken cancellationToken)
    {
        var id = await _committeeMemberManager.CreateAsync(
            request.ResidentId,
            request.Position,
            request.Period,
            cancellationToken);

        return new CreateCommitteeMemberResponse(id);
    }

    #endregion Public Methods
}