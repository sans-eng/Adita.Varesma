using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Domain.Households
{
    public sealed record NationalId
    {
        public string Value { get; }

        public NationalId(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length != 16 || !value.All(char.IsDigit))
                throw new DomainException(DomainMessages.ResidentInvalidNik, DomainExceptionCodes.ResidentInvalidNik);

            Value = value;
        }

        public override string ToString() => Value;
    }
}
