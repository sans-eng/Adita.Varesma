using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Residency;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Residency;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Application.Residency.Residents;

public sealed class ResidentManager
{
    #region Private Fields

    private readonly IRepository<Resident> _residentRepository;
    private readonly IRepository<Household> _householdRepository;
    private readonly IResidentQueryService _residentQueryService;
    private readonly IUnitOfWork _unitOfWork;

    #endregion Private Fields

    #region Constructors

    public ResidentManager(
        IRepository<Resident> residentRepository,
        IRepository<Household> householdRepository,
        IResidentQueryService residentQueryService,
        IUnitOfWork unitOfWork)
    {
        _residentRepository = residentRepository;
        _householdRepository = householdRepository;
        _residentQueryService = residentQueryService;
        _unitOfWork = unitOfWork;
    }

    #endregion Constructors

    #region Public Methods

    public async Task<Guid> CreateAsync(
        string fullName,
        string nationalIdValue,
        FamilyRole role,
        Guid? householdId = null,
        CancellationToken cancellationToken = default)
    {
        var nik = new NationalId(nationalIdValue);

        if (await _residentQueryService.ExistsByNikAsync(nik, null, cancellationToken))
            throw new DomainException(string.Format(DomainErrorMessages.ResidentDuplicateNationalId, nik.Value), DomainExceptionCodes.ResidentDuplicateNik);

        if (householdId.HasValue)
            await ValidateHouseholdAssignmentAsync(householdId.Value, role, null, cancellationToken);

        var resident = new Resident(fullName, nik, role, householdId);

        _residentRepository.Add(resident);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return resident.Id;
    }

    public async Task UpdateProfileAsync(
        Guid id,
        string fullName,
        string nationalIdValue,
        CancellationToken cancellationToken = default)
    {
        var resident = await _residentRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.ResidentNotFound, DomainExceptionCodes.ResidentNotFound);

        var nik = new NationalId(nationalIdValue);

        if (await _residentQueryService.ExistsByNikAsync(nik, id, cancellationToken))
            throw new DomainException(string.Format(DomainErrorMessages.ResidentNationalIdUsedByOther, nik.Value), DomainExceptionCodes.ResidentDuplicateNik);

        resident.UpdateProfile(fullName, nik);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task AssignToHouseholdAsync(
        Guid residentId,
        Guid householdId,
        FamilyRole role,
        CancellationToken cancellationToken = default)
    {
        var resident = await _residentRepository.GetByIdAsync(residentId, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.ResidentNotFound, DomainExceptionCodes.ResidentNotFound);

        await ValidateHouseholdAssignmentAsync(householdId, role, residentId, cancellationToken);

        resident.AssignToHousehold(householdId, role);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveFromHouseholdAsync(Guid residentId, CancellationToken cancellationToken = default)
    {
        var resident = await _residentRepository.GetByIdAsync(residentId, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.ResidentNotFound, DomainExceptionCodes.ResidentNotFound);

        resident.RemoveFromHousehold();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion Public Methods

    #region Private Methods

    private async Task ValidateHouseholdAssignmentAsync(
        Guid householdId,
        FamilyRole role,
        Guid? excludeResidentId,
        CancellationToken cancellationToken)
    {
        _ = await _householdRepository.GetByIdAsync(householdId, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.HouseholdNotFound, DomainExceptionCodes.HouseholdNotFound);

        if (role == FamilyRole.Head &&
            await _residentQueryService.HasHeadOfHouseholdAsync(householdId, excludeResidentId, cancellationToken))
        {
            throw new DomainException(DomainErrorMessages.ResidentHeadAlreadyExists, DomainExceptionCodes.ResidentHeadAlreadyExists);
        }
    }

    #endregion Private Methods
}