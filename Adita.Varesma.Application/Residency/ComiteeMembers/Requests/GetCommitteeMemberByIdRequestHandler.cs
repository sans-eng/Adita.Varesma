using Adita.Varesma.Application.Abstractions.Residency;
using Adita.Varesma.Application.Residency.ComiteeMembers.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Requests;

public sealed class GetCommitteeMemberByIdRequestHandler(
    ICommitteeMemberQueryService committeeMemberQueryService)
    : IRequestHandler<GetCommitteeMemberByIdRequest, GetCommitteeMemberByIdResponse>
{
    #region Private Fields

    private readonly ICommitteeMemberQueryService _committeeMemberQueryService = committeeMemberQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<GetCommitteeMemberByIdResponse> Handle(
        GetCommitteeMemberByIdRequest request,
        CancellationToken cancellationToken)
    {
        var committeeMember = await _committeeMemberQueryService.GetByIdAsync(
            request.Id,
            cancellationToken);

        return new GetCommitteeMemberByIdResponse(committeeMember);
    }

    #endregion Public Methods
}