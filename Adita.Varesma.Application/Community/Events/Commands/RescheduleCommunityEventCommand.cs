using MediatR;

namespace Adita.Varesma.Application.Community.Events.Commands;

public sealed record RescheduleCommunityEventCommand(
    Guid Id,
    string Location,
    DateTime StartAtUtc,
    DateTime? EndAtUtc = null) : IRequest;