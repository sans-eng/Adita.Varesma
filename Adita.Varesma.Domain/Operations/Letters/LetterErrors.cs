namespace Adita.Varesma.Domain.Operations.Letters;

using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

public abstract record LetterError(string Code, string Message) : DomainError(Code, Message);

public sealed record LetterCannotCancelError(Guid LetterId)
    : LetterError(DomainErrorCodes.LetterCannotCancel, string.Format(DomainErrorMessages.LetterCannotCancel, LetterId));

public sealed record LetterDestinationTooLongError(int MaxLength)
    : LetterError(DomainErrorCodes.LetterDestinationTooLong, string.Format(DomainErrorMessages.LetterDestinationTooLong, MaxLength));

public sealed record LetterEmptyNumberError()
    : LetterError(DomainErrorCodes.LetterEmptyNumber, DomainErrorMessages.LetterEmptyNumber);

public sealed record LetterEmptyRejectionError()
    : LetterError(DomainErrorCodes.LetterEmptyRejection, DomainErrorMessages.LetterEmptyRejection);

public sealed record LetterEmptyRenderedContentError()
    : LetterError(DomainErrorCodes.LetterEmptyRenderedContent, DomainErrorMessages.LetterEmptyRenderedContent);

public sealed record LetterInvalidApproverError(Guid ApproverId)
    : LetterError(DomainErrorCodes.LetterInvalidApprover, string.Format(DomainErrorMessages.LetterInvalidApprover, ApproverId));

public sealed record LetterInvalidResidentError(Guid ResidentId)
    : LetterError(DomainErrorCodes.LetterInvalidResident, string.Format(DomainErrorMessages.LetterInvalidResident, ResidentId));

public sealed record LetterInvalidStatusError()
    : LetterError(DomainErrorCodes.LetterInvalidStatus, DomainErrorMessages.LetterInvalidStatus);

public sealed record LetterInvalidTypeError()
    : LetterError(DomainErrorCodes.LetterInvalidType, DomainErrorMessages.LetterInvalidType);

public sealed record LetterInvalidValidityDateError()
    : LetterError(DomainErrorCodes.LetterInvalidValidityDate, DomainErrorMessages.LetterInvalidValidityDate);

public sealed record LetterNotFoundError(Guid LetterId)
    : LetterError(DomainErrorCodes.LetterNotFound, string.Format(DomainErrorMessages.LetterNotFound, LetterId));

public sealed record LetterNumberTooLongError(int MaxLength)
    : LetterError(DomainErrorCodes.LetterNumberTooLong, string.Format(DomainErrorMessages.LetterNumberTooLong, MaxLength));

public sealed record LetterPurposeTooLongError(int MaxLength)
    : LetterError(DomainErrorCodes.LetterPurposeTooLong, string.Format(DomainErrorMessages.LetterPurposeTooLong, MaxLength));

public sealed record LetterResidentNotInHouseholdError(Guid ResidentId)
    : LetterError(DomainErrorCodes.ResidentNoHousehold, string.Format(DomainErrorMessages.ResidentNoHousehold, ResidentId));

public sealed record LetterNeighborhoodProfileNotFoundError()
    : LetterError(DomainErrorCodes.NeighborhoodProfileNotFound, DomainErrorMessages.NeighborhoodProfileNotFound);