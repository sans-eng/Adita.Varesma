namespace Adita.Varesma.Application.Community.Events.Responses;

public sealed record GetCommunityEventByIdResponse(
    CommunityEventDto? Event);