using Adita.Varesma.Domain.Abstractions.Entities;

namespace Adita.Varesma.Domain.Entities
{
    public class Resident : IEntity<Guid>
    {
        #region Public properties
        public Guid Id { get; set; }
        public Guid HouseholdId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public FamilyRole Role { get; set; }
        public string BirthPlace { get; set; } = string.Empty;
        public DateOnly BirthDate { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Occupation { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public ResidentStatus Status { get; set; } = ResidentStatus.Active;

        public string? IdentityUserId { get; set; }

        #endregion Public properties
    }
}
