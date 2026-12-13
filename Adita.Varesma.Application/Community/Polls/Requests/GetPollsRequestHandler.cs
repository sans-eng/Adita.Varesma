using Adita.Varesma.Application.Abstractions.Community.Polls;
using Adita.Varesma.Application.Community.Polls.Responses;
using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Requests;

public sealed class GetPollsRequestHandler(
    IPollQueryService pollQueryService)
    : IRequestHandler<GetPollsRequest, GetPollsResponse>
{
    #region Private Fields

    private readonly IPollQueryService _pollQueryService = pollQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<GetPollsResponse> Handle(
        GetPollsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _pollQueryService.GetPagedAsync(
            request.Filter,
            cancellationToken);

        return new GetPollsResponse(result);
    }

    #endregion Public Methods
}