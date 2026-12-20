using Adita.Varesma.Domain.Abstractions;

namespace Adita.Varesma.Application.Common;

public readonly union Outcome<T>(
    T,
    DomainError,
    IReadOnlyList<ValidationError>
);