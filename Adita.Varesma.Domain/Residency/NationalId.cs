using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Domain.Residency
{
    public sealed record NationalId
    {
        #region Public properties
        public string Value { get; }
        #endregion Public properties

        #region Constructors
        public NationalId(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length != 16 || !value.All(char.IsDigit))
                throw new DomainException(DomainErrorMessages.ResidentInvalidNationalId, DomainErrorCodes.ResidentInvalidNationalId);

            Value = value;
        }
        #endregion Constructors

        #region Public methods
        public override string ToString() => Value;
        #endregion Public methods

        #region Operators
        public static implicit operator string(NationalId nik) => nik.Value;
        public static explicit operator NationalId(string value) => new(value);
        #endregion Operators
    }
}
