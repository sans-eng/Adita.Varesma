using Adita.Varesma.Application.Community.Polls.Responses;
using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed record CreatePollCommand(
    string Question,
    DateTime ClosesAtUtc,
    IReadOnlyList<string> OptionLabels,
    bool AllowMultipleChoices = false,
    bool IsAnonymous = false,
    string? Description = null) : IRequest<CreatePollResponse>;