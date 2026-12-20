using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Community.Announcements.Responses;
using MediatR;

namespace Adita.Varesma.Application.Community.Announcements.Requests;

public sealed record GetAnnouncementsRequest(
    AnnouncementQueryFilter Filter) : IRequest<Outcome<GetAnnouncementsResponse>>;