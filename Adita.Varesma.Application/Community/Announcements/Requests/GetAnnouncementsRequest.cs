using Adita.Varesma.Application.Community.Announcements.Responses;
using Adita.Varesma.Domain.Community.Announcements;
using MediatR;

namespace Adita.Varesma.Application.Community.Announcements.Requests;

public sealed record GetAnnouncementsRequest(
    AnnouncementQueryFilter Filter) : IRequest<GetAnnouncementsResponse>;