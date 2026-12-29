using Adita.Varesma.Application.Abstractions.Residency.CommitteMembers;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Residency.ComiteeMembers.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Requests;

public sealed class ExistsCommitteeMemberInPeriodRequestHandler(
    ICommitteeMemberQueryService committeeMemberQueryService)
    : IRequestHandler<ExistsCommitteeMemberInPeriodRequest, Outcome<ExistsCommitteeMemberInPeriodResponse>>
{
    #region Private Fields

    private readonly ICommitteeMemberQueryService _committeeMemberQueryService = committeeMemberQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<ExistsCommitteeMemberInPeriodResponse>> Handle(
        ExistsCommitteeMemberInPeriodRequest request,
        CancellationToken cancellationToken)
    {
        var exists = await _committeeMemberQueryService.ExistsInPeriodAsync(
            request.ResidentId,
            request.Period,
            request.ExcludeId,
            cancellationToken);

        return new ExistsCommitteeMemberInPeriodResponse(exists);
    }

    #endregion Public Methods
}