using Adita.Varesma.Application.Common.Results;
using Adita.Varesma.Application.Community.Announcements.Responses;
using MediatR;

namespace Adita.Varesma.Application.Community.Announcements.Requests;

public sealed record GetAnnouncementByIdRequest(
    Guid Id) : IRequest<Result<GetAnnouncementByIdResponse>>;