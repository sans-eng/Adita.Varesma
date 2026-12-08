namespace Adita.Varesma.Domain.Primitives
{
    public class DomainException : Exception
    {
        #region Constructors
        public DomainException(string message, string code = DomainExceptionCodes.DomainRuleViolation)
          : base(message)
        {
            Code = code;
        }

        public DomainException(string message, Exception innerException, string code = DomainExceptionCodes.DomainRuleViolation)
            : base(message, innerException)
        {
            Code = code;
        }

        public DomainException()
        {
            Code = DomainExceptionCodes.DomainRuleViolation;
        }

        public DomainException(string? message) : base(message)
        {
            Code = DomainExceptionCodes.DomainRuleViolation;
        }

        public DomainException(string? message, Exception? innerException) : base(message, innerException)
        {
            Code = DomainExceptionCodes.DomainRuleViolation;
        }
        #endregion Constructors

        #region Public properties
        public string Code { get; }
        #endregion Public properties
    }
}
