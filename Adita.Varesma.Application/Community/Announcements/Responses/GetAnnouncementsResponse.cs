using Adita.Varesma.Application.Abstractions;

namespace Adita.Varesma.Application.Community.Announcements.Responses;

public sealed record GetAnnouncementsResponse(
    PagedResult<AnnouncementListItemDto> Result);