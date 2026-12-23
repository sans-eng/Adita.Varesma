using Adita.Varesma.Application.Residency.Residents;
using Adita.Varesma.Domain.Residency;

namespace Adita.Varesma.Application.Abstractions.Residency.Residents;

public interface IResidentQueryService
{
    #region Methods

    Task<PagedResult<ResidentListItemDto>> GetPagedAsync(
        ResidentQueryFilter filter,
        CancellationToken cancellationToken = default);

    Task<ResidentDetailDto?> GetDetailByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNikAsync(
        NationalId nationalId,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default);

    Task<bool> HasHeadOfHouseholdAsync(
        Guid householdId,
        Guid? excludeResidentId = null,
        CancellationToken cancellationToken = default);

    #endregion Methods
}