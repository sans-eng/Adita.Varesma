namespace Adita.Varesma.Domain.Operations.Patrols;

using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

public abstract record PatrolError(string Code, string Message) : DomainError(Code, Message);

public sealed record PatrolAlreadyCompletedError(Guid PatrolId)
    : PatrolError(DomainErrorCodes.PatrolAlreadyCompleted, string.Format(DomainErrorMessages.PatrolAlreadyCompleted, PatrolId));

public sealed record PatrolDuplicateDateError(DateOnly Date)
    : PatrolError(DomainErrorCodes.PatrolDuplicateDate, string.Format(DomainErrorMessages.PatrolDuplicateDate, Date));

public sealed record PatrolDuplicateMemberError(Guid MemberId)
    : PatrolError(DomainErrorCodes.PatrolDuplicateMember, string.Format(DomainErrorMessages.PatrolDuplicateMember, MemberId));

public sealed record PatrolInvalidGroupError()
    : PatrolError(DomainErrorCodes.PatrolInvalidGroup, DomainErrorMessages.PatrolInvalidGroup);

public sealed record PatrolMemberNotFoundError(Guid MemberId)
    : PatrolError(DomainErrorCodes.PatrolMemberNotFound, string.Format(DomainErrorMessages.PatrolMemberNotFound, MemberId));

public sealed record PatrolNotFoundError(Guid PatrolId)
    : PatrolError(DomainErrorCodes.PatrolNotFound, string.Format(DomainErrorMessages.PatrolNotFound, PatrolId));