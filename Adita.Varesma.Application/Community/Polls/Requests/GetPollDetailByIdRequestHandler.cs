using Adita.Varesma.Application.Abstractions.Community.Polls;
using Adita.Varesma.Application.Community.Polls.Responses;
using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Requests;

public sealed class GetPollDetailByIdRequestHandler(
    IPollQueryService pollQueryService)
    : IRequestHandler<GetPollDetailByIdRequest, GetPollDetailByIdResponse>
{
    #region Private Fields

    private readonly IPollQueryService _pollQueryService = pollQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<GetPollDetailByIdResponse> Handle(
        GetPollDetailByIdRequest request,
        CancellationToken cancellationToken)
    {
        var poll = await _pollQueryService.GetDetailByIdAsync(
            request.Id,
            request.CurrentResidentId,
            cancellationToken);

        return new GetPollDetailByIdResponse(poll);
    }

    #endregion Public Methods
}