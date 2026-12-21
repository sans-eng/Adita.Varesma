using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Community.Polls.Responses;
using Adita.Varesma.Application.Extensions;
using Adita.Varesma.Domain.Community.Polls;
using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed class CreatePollCommandHandler(
    PollManager pollManager)
    : IRequestHandler<CreatePollCommand, Outcome<CreatePollResponse, PollError>>
{
    #region Private Fields

    private readonly PollManager _pollManager = pollManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<CreatePollResponse, PollError>> Handle(
        CreatePollCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _pollManager.CreateAsync(
            request.Question,
            request.ClosesAtUtc,
            request.OptionLabels,
            request.AllowMultipleChoices,
            request.IsAnonymous,
            request.Description,
            cancellationToken);

        return result.Map(poll => new CreatePollResponse(poll));
    }

    #endregion Public Methods
}