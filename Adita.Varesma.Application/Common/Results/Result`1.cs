using Adita.Varesma.Application.Resources;

namespace Adita.Varesma.Application.Common.Results
{
    public sealed class Result<TValue> : Result
    {
        #region Private Fields
        private readonly TValue? _value;
        #endregion Private Fields

        #region Constructors

        internal Result(TValue? value, bool isSuccess, IReadOnlyList<Error> errors)
            : base(isSuccess, errors)
        {
            _value = value;
        }

        #endregion Constructors

        public TValue Value => IsSuccess
            ? _value!
            : throw new InvalidOperationException(ExceptionMessages.CannotAccessValueOrFailedResult);

        public static implicit operator Result<TValue>(TValue value) => Success(value);
        public static implicit operator Result<TValue>(Error error) => Failure<TValue>(error);
    }
}
