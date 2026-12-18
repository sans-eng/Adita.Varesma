using Adita.Varesma.Application.Resources;

namespace Adita.Varesma.Application.Common.Results
{
    public class Result
    {
        #region Constructors

        protected Result(bool isSuccess, IReadOnlyList<Error> errors)
        {
            if (isSuccess && errors.Count > 0)
                throw new InvalidOperationException(ExceptionMessages.SuccessResultCannotContainErrors);

            if (!isSuccess && errors.Count == 0)
                throw new InvalidOperationException(ExceptionMessages.FailureResultMustContainAtLeastOneError);

            IsSuccess = isSuccess;
            Errors = errors;
        }

        #endregion Constructors

        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public IReadOnlyList<Error> Errors { get; }
        public Error FirstError => Errors.Count > 0 ? Errors[0] : Error.None;

        public static Result Success() => new(true, []);
        public static Result Failure(Error error) => new(false, [error]);
        public static Result Failure(IReadOnlyList<Error> errors) => new(false, errors);

        public static Result<TValue> Success<TValue>(TValue value) => new(value, true, []);
        public static Result<TValue> Failure<TValue>(Error error) => new(default, false, [error]);
        public static Result<TValue> Failure<TValue>(IReadOnlyList<Error> errors) => new(default, false, errors);

        public static implicit operator Result(Error error) => Failure(error);
    }
}
