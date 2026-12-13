using Adita.Varesma.Application.Community.Polls.Responses;
using MediatR;

namespace Adita.Varesma.Application.Community.Polls.Requests;

public sealed record GetPollsRequest(
    PollQueryFilter Filter) : IRequest<GetPollsResponse>;