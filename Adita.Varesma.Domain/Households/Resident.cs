using Adita.Varesma.Domain.Primitives;
using System.ComponentModel.DataAnnotations;

namespace Adita.Varesma.Domain.Households
{
    public class Resident : Entity<Guid>
    {
        #region Public properties
        public Guid HouseholdId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public NationalId? NationalId { get; set; }
        public FamilyRole Role { get; set; }
        public string BirthPlace { get; set; } = string.Empty;
        public DateOnly BirthDate { get; set; }
        public Gender Gender { get; set; }
        public string Occupation { get; set; } = string.Empty;
        [Phone]
        public string? PhoneNumber { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public ResidentStatus Status { get; set; } = ResidentStatus.Active;
        public string? IdentityUserId { get; set; }

        #endregion Public properties
    }
}
