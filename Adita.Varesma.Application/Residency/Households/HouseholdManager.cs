using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Residency.Households;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Residency;
using MediatR;

namespace Adita.Varesma.Application.Residency.Households;

public sealed class HouseholdManager(
    IRepository<Household> householdRepository,
    IHouseholdQueryService householdQueryService,
    IUnitOfWork unitOfWork) : IHouseholdManager
{
    #region Private Fields

    private readonly IRepository<Household> _householdRepository = householdRepository;
    private readonly IHouseholdQueryService _householdQueryService = householdQueryService;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Guid, HouseholdError>> CreateAsync(
        string houseNumber,
        string familyCardNumber,
        OccupancyStatus occupancyStatus = OccupancyStatus.Permanent,
        CancellationToken cancellationToken = default)
    {
        if (await _householdQueryService.ExistsByHouseNumberAsync(houseNumber.Trim(), null, cancellationToken))
        {
            return new HouseholdDuplicateHouseNumberError(houseNumber);
        }

        if (await _householdQueryService.ExistsByFamilyCardNumberAsync(familyCardNumber.Trim(), null, cancellationToken))
            return new HouseholdDuplicateFamilyCardNumberError(familyCardNumber);

        var household = new Household(houseNumber, familyCardNumber, occupancyStatus);

        _householdRepository.Add(household);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return household.Id;
    }

    public async Task<Outcome<Unit, HouseholdError>> UpdateAsync(
        Guid id,
        string houseNumber,
        string familyCardNumber,
        OccupancyStatus occupancyStatus,
        CancellationToken cancellationToken = default)
    {
        var household = await _householdRepository.GetByIdAsync(id, cancellationToken);
        if (household is null)
            return new HouseholdNotFoundError(id);

        if (await _householdQueryService.ExistsByHouseNumberAsync(houseNumber.Trim(), id, cancellationToken))
        {
            return new HouseholdDuplicateHouseNumberError(houseNumber);
        }

        if (await _householdQueryService.ExistsByFamilyCardNumberAsync(familyCardNumber.Trim(), id, cancellationToken))
        {
            return new HouseholdDuplicateFamilyCardNumberError(familyCardNumber);
        }

        household.UpdateInfo(houseNumber, familyCardNumber, occupancyStatus);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    public async Task<Outcome<Unit, HouseholdError>> SetActiveStatusAsync(Guid id, bool isActive, CancellationToken cancellationToken = default)
    {
        var household = await _householdRepository.GetByIdAsync(id, cancellationToken);
        if (household is null)
            return new HouseholdNotFoundError(id);

        if (isActive)
            household.Activate();
        else
            household.Deactivate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    #endregion Public Methods
}