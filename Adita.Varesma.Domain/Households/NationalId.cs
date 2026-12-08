using Adita.Varesma.Domain.Primitives;

namespace Adita.Varesma.Domain.Households
{
    public sealed record NationalId
    {
        public string Value { get; }

        public NationalId(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length != 16 || !value.All(char.IsDigit))
                throw new DomainException("NIK harus terdiri dari 16 digit angka.", "RESIDENT.INVALID_NIK");

            Value = value;
        }

        public override string ToString() => Value;
    }
}
