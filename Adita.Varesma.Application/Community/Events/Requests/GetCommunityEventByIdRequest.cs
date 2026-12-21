using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Community.Events.Responses;
using Adita.Varesma.Domain.Community.Events;
using MediatR;

namespace Adita.Varesma.Application.Community.Events.Requests;

public sealed record GetCommunityEventByIdRequest(
    Guid Id) : IRequest<Outcome<GetCommunityEventByIdResponse, CommunityEventEventError>>;