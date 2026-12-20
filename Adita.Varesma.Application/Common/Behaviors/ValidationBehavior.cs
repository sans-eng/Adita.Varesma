using System.Reflection;
using Adita.Varesma.Domain.Abstractions;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace Adita.Varesma.Application.Common.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private static readonly Func<IReadOnlyList<ValidationError>, TResponse>? FailureFactory =
        CreateFailureFactory();

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (validators is ICollection<IValidator<TRequest>> { Count: 0 })
            return await next(cancellationToken);

        var context = new ValidationContext<TRequest>(request);
        List<ValidationFailure> failures = [];

        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(context, cancellationToken);
            foreach (var error in result.Errors)
            {
                if (error is not null)
                    failures.Add(error);
            }
        }

        if (failures.Count == 0)
            return await next(cancellationToken);

        if (FailureFactory is not null)
        {
            IReadOnlyList<ValidationError> validationErrors = failures.ConvertAll(
                f => new ValidationError(f.PropertyName, f.ErrorMessage));

            return FailureFactory(validationErrors);
        }

        throw new ValidationException(failures);
    }

    private static Func<IReadOnlyList<ValidationError>, TResponse>? CreateFailureFactory()
    {
        var responseType = typeof(TResponse);
        if (!responseType.IsGenericType)
            return null;

        var genericDef = responseType.GetGenericTypeDefinition();
        var genericArgs = responseType.GetGenericArguments();

        if (genericDef == typeof(Outcome<,>))
        {
            var method = typeof(ValidationBehavior<TRequest, TResponse>)
                .GetMethod(nameof(CreateScopedOutcomeFailure), BindingFlags.NonPublic | BindingFlags.Static)!
                .MakeGenericMethod(genericArgs[0], genericArgs[1]);

            return method.CreateDelegate<Func<IReadOnlyList<ValidationError>, TResponse>>();
        }

        if (genericDef == typeof(Outcome<>))
        {
            var method = typeof(ValidationBehavior<TRequest, TResponse>)
                .GetMethod(nameof(CreateOutcomeFailure), BindingFlags.NonPublic | BindingFlags.Static)!
                .MakeGenericMethod(genericArgs[0]);

            return method.CreateDelegate<Func<IReadOnlyList<ValidationError>, TResponse>>();
        }

        return null;
    }

    private static TResponse CreateScopedOutcomeFailure<T, TError>(
        IReadOnlyList<ValidationError> errors)
        where TError : DomainError
    {
        Outcome<T, TError> outcome = errors;
        return (TResponse)(object)outcome;
    }

    private static TResponse CreateOutcomeFailure<T>(
        IReadOnlyList<ValidationError> errors)
    {
        Outcome<T> outcome = errors;
        return (TResponse)(object)outcome;
    }
}