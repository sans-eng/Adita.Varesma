using Adita.Varesma.Application.Community.Polls.Responses;
using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed class CreatePollCommandHandler(
    PollManager pollManager)
    : IRequestHandler<CreatePollCommand, CreatePollResponse>
{
    #region Private Fields

    private readonly PollManager _pollManager = pollManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<CreatePollResponse> Handle(
        CreatePollCommand request,
        CancellationToken cancellationToken)
    {
        var id = await _pollManager.CreateAsync(
            request.Question,
            request.ClosesAtUtc,
            request.OptionLabels,
            request.AllowMultipleChoices,
            request.IsAnonymous,
            request.Description,
            cancellationToken);

        return new CreatePollResponse(id);
    }

    #endregion Public Methods
}