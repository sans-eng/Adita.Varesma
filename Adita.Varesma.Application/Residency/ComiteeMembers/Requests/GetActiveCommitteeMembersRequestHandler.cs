using Adita.Varesma.Application.Abstractions.Residency.CommitteMembers;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Residency.ComiteeMembers.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Requests;

public sealed class GetActiveCommitteeMembersRequestHandler(
    ICommitteeMemberQueryService committeeMemberQueryService)
    : IRequestHandler<GetActiveCommitteeMembersRequest, Outcome<GetActiveCommitteeMembersResponse>>
{
    #region Private Fields

    private readonly ICommitteeMemberQueryService _committeeMemberQueryService = committeeMemberQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetActiveCommitteeMembersResponse>> Handle(
        GetActiveCommitteeMembersRequest request,
        CancellationToken cancellationToken)
    {
        var committeeMembers = await _committeeMemberQueryService.GetActiveCommitteeAsync(
            request.Period,
            cancellationToken);

        return new GetActiveCommitteeMembersResponse(committeeMembers);
    }

    #endregion Public Methods
}