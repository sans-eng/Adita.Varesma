using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Community.Events.Responses;
using Adita.Varesma.Domain.Community.Events;
using MediatR;

namespace Adita.Varesma.Application.Community.Events.Commands;

public sealed record CreateCommunityEventCommand(
    string Title,
    string Description,
    string Location,
    DateTime StartAtUtc,
    DateTime? EndAtUtc = null) : IRequest<Outcome<CreateCommunityEventResponse, CommunityEventEventError>>;