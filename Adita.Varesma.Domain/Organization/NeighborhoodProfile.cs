using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Organization
{
    public sealed class NeighborhoodProfile : AuditableEntity<int>
    {
        #region Constants
        public const int SingletonId = 1;
        public const int MaxNeighborhoodCodeLength = 30;
        public const int MaxNameLength = 150;
        public const int MaxAddressLength = 500;
        public const int MaxPhoneLength = 30;
        public const int MaxEmailLength = 150;
        public const int MaxPathLength = 300;
        #endregion Constants

        #region Properties
        public string Code { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public string SecretariatAddress { get; private set; } = string.Empty;
        public string? PhoneNumber { get; private set; }
        public string? Email { get; private set; }
        public string? LogoPath { get; private set; }
        public string? StampPath { get; private set; }
        #endregion Properties

        #region Constructors
        private NeighborhoodProfile()
        {
        }

        private NeighborhoodProfile(
            string rtRwCode,
            string neighborhoodName,
            string secretariatAddress,
            string? phoneNumber,
            string? email)
        {
            Id = SingletonId;
            SetProfile(rtRwCode, neighborhoodName, secretariatAddress, phoneNumber, email);
        }
        #endregion Constructors

        #region Factory Methods
        public static NeighborhoodProfile Create(
            string rtRwCode,
            string neighborhoodName,
            string secretariatAddress,
            string? phoneNumber,
            string? email)
        {
            return new NeighborhoodProfile(
                rtRwCode,
                neighborhoodName,
                secretariatAddress,
                phoneNumber,
                email);
        }
        #endregion Factory Methods

        #region Public Methods
        public void UpdateProfile(
            string rtRwCode,
            string neighborhoodName,
            string secretariatAddress,
            string? phoneNumber,
            string? email)
        {
            SetProfile(rtRwCode, neighborhoodName, secretariatAddress, phoneNumber, email);
        }

        public void UpdateBranding(string? logoPath, string? stampPath)
        {
            LogoPath = NormalizeOptional(logoPath);
            StampPath = NormalizeOptional(stampPath);
        }
        #endregion Public Methods

        #region Private Methods
        private void SetProfile(
            string rtRwCode,
            string neighborhoodName,
            string secretariatAddress,
            string? phoneNumber,
            string? email)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(rtRwCode);
            ArgumentException.ThrowIfNullOrWhiteSpace(neighborhoodName);
            ArgumentException.ThrowIfNullOrWhiteSpace(secretariatAddress);

            Code = rtRwCode.Trim();
            Name = neighborhoodName.Trim();
            SecretariatAddress = secretariatAddress.Trim();
            PhoneNumber = NormalizeOptional(phoneNumber);
            Email = NormalizeOptional(email);
        }

        private static string? NormalizeOptional(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        #endregion Private Methods
    }
}