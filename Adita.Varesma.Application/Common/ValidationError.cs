using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Application.Common;

public sealed record ValidationError(string Field, string Message)
: DomainError(DomainErrorCodes.ValidationError, Message);
