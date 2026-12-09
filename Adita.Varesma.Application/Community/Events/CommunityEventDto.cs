namespace Adita.Varesma.Application.Community.Events;

public sealed record CommunityEventDto(
    Guid Id,
    string Title,
    string Description,
    string Location,
    DateTime StartAtUtc,
    DateTime? EndAtUtc,
    bool IsCancelled);