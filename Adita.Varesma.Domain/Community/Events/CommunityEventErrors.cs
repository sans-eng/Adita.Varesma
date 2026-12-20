namespace Adita.Varesma.Domain.Community.Events;

using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

public abstract record CommunityEventEventError(string Code, string Message) : DomainError(Code, Message);

public sealed record CommunityEventEventAlreadyCancelledError(Guid EventId)
    : CommunityEventEventError(DomainErrorCodes.EventAlreadyCancelled, string.Format(DomainErrorMessages.EventAlreadyCancelled, EventId));

public sealed record CommunityEventEventEmptyLocationError()
    : CommunityEventEventError(DomainErrorCodes.EventEmptyLocation, DomainErrorMessages.EventEmptyLocation);

public sealed record CommunityEventEventEmptyTitleError()
    : CommunityEventEventError(DomainErrorCodes.EventEmptyTitle, DomainErrorMessages.EventEmptyTitle);

public sealed record CommunityEventEventInvalidDateRangeError()
    : CommunityEventEventError(DomainErrorCodes.EventInvalidDateRange, DomainErrorMessages.EventInvalidDateRange);

public sealed record CommunityEventEventNotFoundError(Guid EventId)
    : CommunityEventEventError(DomainErrorCodes.EventNotFound, string.Format(DomainErrorMessages.EventNotFound, EventId));