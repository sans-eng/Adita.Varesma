using Adita.Varesma.Application.Community.Polls.Responses;
using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Requests;

public sealed record HasResidentVotedRequest(
    Guid PollId,
    Guid ResidentId) : IRequest<HasResidentVotedResponse>;