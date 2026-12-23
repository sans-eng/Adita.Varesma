using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Abstractions.Residency.Households
{
    public interface IHouseholdManager
    {
        #region Methods
        Task<Outcome<Guid, HouseholdError>> CreateAsync(
           string houseNumber,
           string familyCardNumber,
           OccupancyStatus occupancyStatus = OccupancyStatus.Permanent,
           CancellationToken cancellationToken = default);

        Task<Outcome<Unit, HouseholdError>> UpdateAsync(
            Guid id,
            string houseNumber,
            string familyCardNumber,
            OccupancyStatus occupancyStatus,
            CancellationToken cancellationToken = default);

        Task<Outcome<Unit, HouseholdError>> SetActiveStatusAsync(Guid id, bool isActive, CancellationToken cancellationToken = default);
        #endregion Methods
    }
}
