using Adita.Varesma.Application.Abstractions;

namespace Adita.Varesma.Application.Community.Polls.Responses;

public sealed record GetPollsResponse(
    PagedResult<PollListItemDto> Result);