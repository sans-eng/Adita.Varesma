using Adita.Varesma.Domain.Abstractions;

namespace Adita.Varesma.Domain.Common;

public sealed record ValidationError(string Field, string Message)
: DomainError(DomainErrorCodes.ValidationError, Message);
