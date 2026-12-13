namespace Adita.Varesma.Application.Community.Announcements.Responses;

public sealed record GetAnnouncementByIdResponse(
    AnnouncementDetailDto? Announcement);