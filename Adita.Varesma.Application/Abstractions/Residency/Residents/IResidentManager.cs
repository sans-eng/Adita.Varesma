using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Abstractions.Residency.Residents
{
    public interface IResidentManager
    {
        #region Methods
        Task<Outcome<Guid, ResidentError>> CreateAsync(
            string fullName,
            string nationalIdValue,
            FamilyRole role,
            Guid? householdId = null,
            CancellationToken cancellationToken = default);

        Task<Outcome<Unit, ResidentError>> UpdateProfileAsync(
            Guid id,
            string fullName,
            string nationalIdValue,
            CancellationToken cancellationToken = default);

        Task<Outcome<Unit, ResidentError>> AssignToHouseholdAsync(
           Guid residentId,
           Guid householdId,
           FamilyRole role,
           CancellationToken cancellationToken = default);

        Task<Outcome<Unit, ResidentError>> RemoveFromHouseholdAsync(Guid residentId, CancellationToken cancellationToken = default);

        #endregion Methods
    }
}
