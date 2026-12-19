namespace Adita.Varesma.Domain.Community.Polls;

using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

public abstract record PollError(string Code, string Message) : DomainError(Code, Message);

public sealed record PollAlreadyVotedError(Guid PollId)
    : PollError(DomainErrorCodes.PollAlreadyVoted, string.Format(DomainErrorMessages.PollAlreadyVoted, PollId));

public sealed record PollClosedError(Guid PollId)
    : PollError(DomainErrorCodes.PollClosed, string.Format(DomainErrorMessages.PollClosed, PollId));

public sealed record PollDuplicateOptionError()
    : PollError(DomainErrorCodes.PollDuplicateOption, DomainErrorMessages.PollDuplicateOption);

public sealed record PollEmptyOptionError()
    : PollError(DomainErrorCodes.PollEmptyOption, DomainErrorMessages.PollEmptyOption);

public sealed record PollEmptyQuestionError()
    : PollError(DomainErrorCodes.PollEmptyQuestion, DomainErrorMessages.PollEmptyQuestion);

public sealed record PollEmptySelectionError()
    : PollError(DomainErrorCodes.PollEmptySelection, DomainErrorMessages.PollEmptySelection);

public sealed record PollInsufficientOptionsError(int MinimumOptions)
    : PollError(DomainErrorCodes.PollInsufficientOptions, string.Format(DomainErrorMessages.PollInsufficientOptions, MinimumOptions));

public sealed record PollInvalidOptionError(Guid OptionId)
    : PollError(DomainErrorCodes.PollInvalidOption, string.Format(DomainErrorMessages.PollInvalidOption, OptionId));

public sealed record PollLockedError(Guid PollId)
    : PollError(DomainErrorCodes.PollLocked, string.Format(DomainErrorMessages.PollLocked, PollId));

public sealed record PollNoResidentProfileError()
    : PollError(DomainErrorCodes.PollNoResidentProfile, DomainErrorMessages.PollNoResidentProfile);

public sealed record PollNotFoundError(Guid PollId)
    : PollError(DomainErrorCodes.PollNotFound, string.Format(DomainErrorMessages.PollNotFound, PollId));

public sealed record PollSingleChoiceOnlyError()
    : PollError(DomainErrorCodes.PollSingleChoiceOnly, DomainErrorMessages.PollSingleChoiceOnly);