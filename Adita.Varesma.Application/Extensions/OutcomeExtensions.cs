using System.Diagnostics;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Abstractions;

namespace Adita.Varesma.Application.Extensions;

public static class OutcomeExtensions
{
    public static Outcome<TResult, TError> Map<T, TResult, TError>(
        this Outcome<T, TError> outcome,
        Func<T, TResult> mapper)
        where TError : DomainError
        => outcome switch
        {
            TError error => error,
            IReadOnlyList<ValidationError> errors => errors,
            T value => mapper(value),
            _ => throw new UnreachableException()
        };
}