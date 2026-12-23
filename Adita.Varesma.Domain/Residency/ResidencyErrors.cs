namespace Adita.Varesma.Domain.Residency;

using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

// Household
public abstract record HouseholdError(string Code, string Message) : DomainError(Code, Message);

public sealed record HouseholdDuplicateHouseNumberError(string HouseNumber)
    : HouseholdError(DomainErrorCodes.HouseholdDuplicateHouseNumber, string.Format(DomainErrorMessages.HouseholdDuplicateHouseNumber, HouseNumber));

public sealed record HouseholdDuplicateFamilyCardNumberError(string FamilyCardNumber)
    : HouseholdError(DomainErrorCodes.HouseholdDuplicateFamilyCardNumber, string.Format(DomainErrorMessages.HouseholdDuplicateFamilyCardNumber, FamilyCardNumber));

public sealed record HouseholdEmptyHouseNumberError()
    : HouseholdError(DomainErrorCodes.HouseholdEmptyHouseNumber, DomainErrorMessages.HouseholdEmptyHouseNumber);

public sealed record HouseholdEmptyFamilyCardNumberError()
    : HouseholdError(DomainErrorCodes.HouseholdEmptyFamilyCardNumber, DomainErrorMessages.HouseholdEmptyFamilyCardNumber);

public sealed record HouseholdNotFoundError(Guid HouseholdId)
    : HouseholdError(DomainErrorCodes.HouseholdNotFound, string.Format(DomainErrorMessages.HouseholdNotFound, HouseholdId));

// Resident
public abstract record ResidentError(string Code, string Message) : DomainError(Code, Message);

public sealed record ResidentDuplicateNationalIdError(string NationalId)
    : ResidentError(DomainErrorCodes.ResidentDuplicateNationalId, string.Format(DomainErrorMessages.ResidentDuplicateNationalId, NationalId));

public sealed record ResidentEmptyNameError()
    : ResidentError(DomainErrorCodes.ResidentEmptyName, DomainErrorMessages.ResidentEmptyName);

public sealed record ResidentEmptyNationalIdError()
    : ResidentError(DomainErrorCodes.ResidentEmptyNationalId, DomainErrorMessages.ResidentEmptyNationalId);

public sealed record ResidentHeadAlreadyExistsError(Guid HouseholdId)
    : ResidentError(DomainErrorCodes.ResidentHeadAlreadyExists, string.Format(DomainErrorMessages.ResidentHeadAlreadyExists, HouseholdId));

public sealed record ResidentInvalidHouseholdError(Guid HouseholdId)
    : ResidentError(DomainErrorCodes.ResidentInvalidHousehold, string.Format(DomainErrorMessages.ResidentInvalidHousehold, HouseholdId));

public sealed record ResidentInvalidNationalIdError()
    : ResidentError(DomainErrorCodes.ResidentInvalidNationalId, DomainErrorMessages.ResidentInvalidNationalId);

public sealed record ResidentNameTooLongError(int MaxLength)
    : ResidentError(DomainErrorCodes.ResidentNameTooLong, string.Format(DomainErrorMessages.ResidentNameTooLong, MaxLength));

public sealed record ResidentNoHouseholdError(Guid ResidentId)
    : ResidentError(DomainErrorCodes.ResidentNoHousehold, string.Format(DomainErrorMessages.ResidentNoHousehold, ResidentId));

public sealed record ResidentNotFoundError(Guid ResidentId)
    : ResidentError(DomainErrorCodes.ResidentNotFound, string.Format(DomainErrorMessages.ResidentNotFound, ResidentId));

public sealed record ResidentInactiveError(Guid ResidentId)
    : ResidentError(DomainErrorCodes.ResidentInactive, string.Format(DomainErrorMessages.ResidentInactive, ResidentId));

public sealed record ResidentNationalIdTooLongError(int MaxLength)
    : ResidentError(DomainErrorCodes.ResidentNationalIdTooLong, string.Format(DomainErrorMessages.ResidentNationalIdTooLong, MaxLength));

public sealed record ResidentNationalIdTooShortError(int MinLength)
    : ResidentError(DomainErrorCodes.ResidentNationalIdTooShort, string.Format(DomainErrorMessages.ResidentNationalIdTooShort, MinLength));

public sealed record ResidentHouseholdNotFound(Guid HouseholdId)
    : ResidentError(DomainErrorCodes.ResidentHouseholdNotFound, string.Format(DomainErrorMessages.ResidentHouseholdNotFound, HouseholdId));

// Committee
public abstract record CommitteeError(string Code, string Message) : DomainError(Code, Message);

public sealed record CommitteePositionRequiredError()
    : CommitteeError(DomainErrorCodes.CommitteePositionRequired, DomainErrorMessages.CommitteePositionRequired);

public sealed record CommitteePeriodRequiredError()
    : CommitteeError(DomainErrorCodes.CommitteePeriodRequired, DomainErrorMessages.CommitteePeriodRequired);

public sealed record CommitteeMemberAlreadyAssignedError(Guid ResidentId)
    : CommitteeError(DomainErrorCodes.CommitteeMemberAlreadyAssigned, string.Format(DomainErrorMessages.CommitteeMemberAlreadyAssigned, ResidentId));

public sealed record CommitteeMemberNotFoundError(Guid MemberId)
    : CommitteeError(DomainErrorCodes.CommitteeMemberNotFound, string.Format(DomainErrorMessages.CommitteeMemberNotFound, MemberId));

public sealed record CommiteeInvalidResidentError(Guid ResidentId)
    : CommitteeError(DomainErrorCodes.CommitteeInvalidResident, string.Format(DomainErrorMessages.CommitteeInvalidResident, ResidentId));

public sealed record CommitteeResidentInactiveError(Guid MemberId)
    : CommitteeError(DomainErrorCodes.CommitteeResidentInactive, string.Format(DomainErrorMessages.CommitteeResidentInactive, MemberId));