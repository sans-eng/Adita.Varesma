using Adita.Varesma.Application.Abstractions;

namespace Adita.Varesma.Application.Community.Events.Responses;

public sealed record GetCommunityEventsResponse(
    PagedResult<CommunityEventDto> Result);