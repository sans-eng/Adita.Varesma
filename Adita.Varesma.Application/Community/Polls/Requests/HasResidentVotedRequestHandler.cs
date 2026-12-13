using Adita.Varesma.Application.Abstractions.Community.Polls;
using Adita.Varesma.Application.Community.Polls.Responses;
using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Requests;

public sealed class HasResidentVotedRequestHandler(
    IPollQueryService pollQueryService)
    : IRequestHandler<HasResidentVotedRequest, HasResidentVotedResponse>
{
    #region Private Fields

    private readonly IPollQueryService _pollQueryService = pollQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<HasResidentVotedResponse> Handle(
        HasResidentVotedRequest request,
        CancellationToken cancellationToken)
    {
        var hasVoted = await _pollQueryService.HasResidentVotedAsync(
            request.PollId,
            request.ResidentId,
            cancellationToken);

        return new HasResidentVotedResponse(hasVoted);
    }

    #endregion Public Methods
}