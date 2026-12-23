using Adita.Varesma.Application.Abstractions.Residency.CommitteMembers;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Extensions;
using Adita.Varesma.Application.Residency.ComiteeMembers.Responses;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Commands;

public sealed class CreateCommitteeMemberCommandHandler(
    ICommitteeMemberManager committeeMemberManager)
    : IRequestHandler<CreateCommitteeMemberCommand, Outcome<CreateCommitteeMemberResponse, CommitteeError>>
{
    #region Private Fields

    private readonly ICommitteeMemberManager _committeeMemberManager = committeeMemberManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<CreateCommitteeMemberResponse, CommitteeError>> Handle(
        CreateCommitteeMemberCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _committeeMemberManager.CreateAsync(
            request.ResidentId,
            request.Position,
            request.Period,
            cancellationToken);

        return result.Map(id => new CreateCommitteeMemberResponse(id));
    }

    #endregion Public Methods
}