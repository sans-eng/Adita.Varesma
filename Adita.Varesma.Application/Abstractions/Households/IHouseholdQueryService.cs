using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Households;
using Adita.Varesma.Domain.Households;

namespace Adita.Varesma.Application.Abstractions.Households;

public interface IHouseholdQueryService
{
    #region Methods

    Task<PagedResult<HouseholdListItemDto>> GetPagedAsync(
        HouseholdQueryFilter filter,
        CancellationToken cancellationToken = default);

    Task<HouseholdDetailDto?> GetDetailByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByHouseNumberAsync(
        string houseNumber,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByFamilyCardNumberAsync(
        string familyCardNumber,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Guid>> GetActiveHouseholdIdsAsync(
        CancellationToken cancellationToken = default);

    #endregion Methods
}