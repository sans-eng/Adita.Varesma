namespace Adita.Varesma.Domain.Operations.Complaints;

using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

public abstract record ComplaintError(string Code, string Message) : DomainError(Code, Message);

public sealed record ComplaintAlreadyClosedError(Guid ComplaintId)
    : ComplaintError(DomainErrorCodes.ComplaintAlreadyClosed, string.Format(DomainErrorMessages.ComplaintAlreadyClosed, ComplaintId));

public sealed record ComplaintEmptyDescriptionError()
    : ComplaintError(DomainErrorCodes.ComplaintEmptyDescription, DomainErrorMessages.ComplaintEmptyDescription);

public sealed record ComplaintEmptyRejectionError()
    : ComplaintError(DomainErrorCodes.ComplaintEmptyRejection, DomainErrorMessages.ComplaintEmptyRejection);

public sealed record ComplaintEmptyResolutionError()
    : ComplaintError(DomainErrorCodes.ComplaintEmptyResolution, DomainErrorMessages.ComplaintEmptyResolution);

public sealed record ComplaintEmptyTitleError()
    : ComplaintError(DomainErrorCodes.ComplaintEmptyTitle, DomainErrorMessages.ComplaintEmptyTitle);

public sealed record ComplaintNoResidentProfileError()
    : ComplaintError(DomainErrorCodes.ComplaintNoResidentProfile, DomainErrorMessages.ComplaintNoResidentProfile);

public sealed record ComplaintNotFoundError(Guid ComplaintId)
    : ComplaintError(DomainErrorCodes.ComplaintNotFound, string.Format(DomainErrorMessages.ComplaintNotFound, ComplaintId));