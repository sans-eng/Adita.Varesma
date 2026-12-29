using Adita.Varesma.Application.Abstractions.Residency.CommitteMembers;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Residency.ComiteeMembers.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Requests;

public sealed class GetCommitteeMembersRequestHandler(
    ICommitteeMemberQueryService committeeMemberQueryService)
    : IRequestHandler<GetCommitteeMembersRequest, Outcome<GetCommitteeMembersResponse>>
{
    #region Private Fields

    private readonly ICommitteeMemberQueryService _committeeMemberQueryService = committeeMemberQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetCommitteeMembersResponse>> Handle(
        GetCommitteeMembersRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _committeeMemberQueryService.GetPagedAsync(
            request.Filter,
            cancellationToken);

        return new GetCommitteeMembersResponse(result);
    }

    #endregion Public Methods
}