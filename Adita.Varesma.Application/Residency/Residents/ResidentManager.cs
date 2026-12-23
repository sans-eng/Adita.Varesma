using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Residency.Residents;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Residency;
using Adita.Varesma.Domain.Resources;
using MediatR;

namespace Adita.Varesma.Application.Residency.Residents;

public sealed class ResidentManager(
    IRepository<Resident> residentRepository,
    IRepository<Household> householdRepository,
    IResidentQueryService residentQueryService,
    IUnitOfWork unitOfWork) : IResidentManager
{
    #region Private Fields

    private readonly IRepository<Resident> _residentRepository = residentRepository;
    private readonly IRepository<Household> _householdRepository = householdRepository;
    private readonly IResidentQueryService _residentQueryService = residentQueryService;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Guid, ResidentError>> CreateAsync(
        string fullName,
        string nationalIdValue,
        FamilyRole role,
        Guid? householdId = null,
        CancellationToken cancellationToken = default)
    {
        var nationalId = new NationalId(nationalIdValue);

        if (await _residentQueryService.ExistsByNikAsync(nationalId, null, cancellationToken))
        {
            return new ResidentDuplicateNationalIdError(nationalId);
        }

        if (householdId.HasValue)
        {
            var result = await ValidateHouseholdAssignmentAsync(householdId.Value, role, null, cancellationToken);
            if(result is ResidentError residentError)
            {
                return residentError;
            }
        }

        var resident = new Resident(fullName, nationalId, role, householdId);

        _residentRepository.Add(resident);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return resident.Id;
    }

    public async Task<Outcome<Unit, ResidentError>> UpdateProfileAsync(
        Guid id,
        string fullName,
        string nationalIdValue,
        CancellationToken cancellationToken = default)
    {
        var resident = await _residentRepository.GetByIdAsync(id, cancellationToken);
        if (resident is null)
        {
            return new ResidentNotFoundError(id);
        }

        var nationalId = new NationalId(nationalIdValue);

        if (await _residentQueryService.ExistsByNikAsync(nationalId, id, cancellationToken))
        {
            return new ResidentDuplicateNationalIdError(nationalId);
        }

        resident.UpdateProfile(fullName, nationalId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    public async Task<Outcome<Unit, ResidentError>> AssignToHouseholdAsync(
        Guid residentId,
        Guid householdId,
        FamilyRole role,
        CancellationToken cancellationToken = default)
    {
        var resident = await _residentRepository.GetByIdAsync(residentId, cancellationToken);
        if (resident is null)
        {
            return new ResidentNotFoundError(residentId);
        }

        var result = await ValidateHouseholdAssignmentAsync(householdId, role, residentId, cancellationToken);
        if (result is ResidentError residentError)
        {
            return residentError;
        }

        resident.AssignToHousehold(householdId, role);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    public async Task<Outcome<Unit, ResidentError>> RemoveFromHouseholdAsync(Guid residentId, CancellationToken cancellationToken = default)
    {
        var resident = await _residentRepository.GetByIdAsync(residentId, cancellationToken);
        if (resident is null)
        {
            return new ResidentNotFoundError(residentId);
        }

        resident.RemoveFromHousehold();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    #endregion Public Methods

    #region Private Methods

    private async Task<Outcome<Unit, ResidentError>> ValidateHouseholdAssignmentAsync(
        Guid householdId,
        FamilyRole role,
        Guid? excludeResidentId,
        CancellationToken cancellationToken)
    {
        var household = await _householdRepository.GetByIdAsync(householdId, cancellationToken);
        if (household is null)
        {
            return new ResidentHouseholdNotFound(householdId);
        }

        if (role == FamilyRole.Head &&
        await _residentQueryService.HasHeadOfHouseholdAsync(householdId, excludeResidentId, cancellationToken))
        {
            return new ResidentHeadAlreadyExistsError(householdId);
        }

        return Unit.Value;
    }

    #endregion Private Methods
}