using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Community.Events.Responses;
using MediatR;

namespace Adita.Varesma.Application.Community.Events.Requests;

public sealed record GetCommunityEventsRequest(
    CommunityEventQueryFilter Filter) : IRequest<Outcome<GetCommunityEventsResponse>>;