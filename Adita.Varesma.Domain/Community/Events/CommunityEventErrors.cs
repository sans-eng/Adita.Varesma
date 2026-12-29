namespace Adita.Varesma.Domain.Community.Events;

using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

public abstract record CommunityEventError(string Code, string Message) : DomainError(Code, Message);

public sealed record CommunityEventAlreadyCancelledError(Guid EventId)
    : CommunityEventError(DomainErrorCodes.EventAlreadyCancelled, string.Format(DomainErrorMessages.EventAlreadyCancelled, EventId));

public sealed record CommunityEventEmptyLocationError()
    : CommunityEventError(DomainErrorCodes.EventEmptyLocation, DomainErrorMessages.EventEmptyLocation);

public sealed record CommunityEventEmptyTitleError()
    : CommunityEventError(DomainErrorCodes.EventEmptyTitle, DomainErrorMessages.EventEmptyTitle);

public sealed record CommunityEventInvalidDateRangeError()
    : CommunityEventError(DomainErrorCodes.EventInvalidDateRange, DomainErrorMessages.EventInvalidDateRange);

public sealed record CommunityEventNotFoundError(Guid EventId)
    : CommunityEventError(DomainErrorCodes.EventNotFound, string.Format(DomainErrorMessages.EventNotFound, EventId));