using Adita.Varesma.Domain.Abstractions;

namespace Adita.Varesma.Application.Common;

public readonly union Outcome<T, TError>(
  T,
  TError,
  IReadOnlyList<ValidationError>
) where TError : DomainError;
