using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Residency;
using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Residency;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Application.Residency.Households;

public sealed class HouseholdManager(
    IRepository<Household> householdRepository,
    IHouseholdQueryService householdQueryService,
    IUnitOfWork unitOfWork)
{
    #region Private Fields

    private readonly IRepository<Household> _householdRepository = householdRepository;
    private readonly IHouseholdQueryService _householdQueryService = householdQueryService;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    #endregion Private Fields

    #region Public Methods

    public async Task<Guid> CreateAsync(
        string houseNumber,
        string familyCardNumber,
        OccupancyStatus occupancyStatus = OccupancyStatus.Permanent,
        CancellationToken cancellationToken = default)
    {
        if (await _householdQueryService.ExistsByHouseNumberAsync(houseNumber.Trim(), null, cancellationToken))
            throw new DomainException(string.Format(DomainMessages.HouseholdDuplicateHouseNumber, houseNumber), DomainExceptionCodes.HouseholdDuplicateHouseNumber);

        if (await _householdQueryService.ExistsByFamilyCardNumberAsync(familyCardNumber.Trim(), null, cancellationToken))
            throw new DomainException(string.Format(DomainMessages.HouseholdDuplicateKk, familyCardNumber), DomainExceptionCodes.HouseholdDuplicateKk);

        var household = new Household(houseNumber, familyCardNumber, occupancyStatus);

        _householdRepository.Add(household);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return household.Id;
    }

    public async Task UpdateAsync(
        Guid id,
        string houseNumber,
        string familyCardNumber,
        OccupancyStatus occupancyStatus,
        CancellationToken cancellationToken = default)
    {
        var household = await _householdRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(DomainMessages.HouseholdDataNotFound, DomainExceptionCodes.HouseholdNotFound);

        if (await _householdQueryService.ExistsByHouseNumberAsync(houseNumber.Trim(), id, cancellationToken))
            throw new DomainException(string.Format(DomainMessages.HouseholdHouseNumberUsedByOther, houseNumber), DomainExceptionCodes.HouseholdDuplicateHouseNumber);

        if (await _householdQueryService.ExistsByFamilyCardNumberAsync(familyCardNumber.Trim(), id, cancellationToken))
            throw new DomainException(string.Format(DomainMessages.HouseholdFamilyCardNumberUsedByOther, familyCardNumber), DomainExceptionCodes.HouseholdDuplicateKk);

        household.UpdateInfo(houseNumber, familyCardNumber, occupancyStatus);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task SetActiveStatusAsync(Guid id, bool isActive, CancellationToken cancellationToken = default)
    {
        var household = await _householdRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(DomainMessages.HouseholdDataNotFound, DomainExceptionCodes.HouseholdNotFound);

        if (isActive)
            household.Activate();
        else
            household.Deactivate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion Public Methods
}