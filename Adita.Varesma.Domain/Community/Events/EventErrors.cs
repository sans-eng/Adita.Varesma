namespace Adita.Varesma.Domain.Community.Events;

using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

public abstract record EventError(string Code, string Message) : DomainError(Code, Message);

public sealed record EventAlreadyCancelledError(Guid EventId)
    : EventError(DomainErrorCodes.EventAlreadyCancelled, string.Format(DomainErrorMessages.EventAlreadyCancelled, EventId));

public sealed record EventEmptyLocationError()
    : EventError(DomainErrorCodes.EventEmptyLocation, DomainErrorMessages.EventEmptyLocation);

public sealed record EventEmptyTitleError()
    : EventError(DomainErrorCodes.EventEmptyTitle, DomainErrorMessages.EventEmptyTitle);

public sealed record EventInvalidDateRangeError()
    : EventError(DomainErrorCodes.EventInvalidDateRange, DomainErrorMessages.EventInvalidDateRange);

public sealed record EventNotFoundError(Guid EventId)
    : EventError(DomainErrorCodes.EventNotFound, string.Format(DomainErrorMessages.EventNotFound, EventId));