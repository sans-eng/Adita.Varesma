using FluentValidation;

namespace Adita.Varesma.Application.Residency.Residents.Commands;

public sealed class AssignResidentToHouseholdCommandValidator : AbstractValidator<AssignResidentToHouseholdCommand>
{
    #region Constructors

    public AssignResidentToHouseholdCommandValidator()
    {
        RuleFor(x => x.ResidentId)
            .NotEmpty().WithMessage("ID warga wajib diisi.");

        RuleFor(x => x.HouseholdId)
            .NotEmpty().WithMessage("ID rumah/KK wajib diisi.");

        RuleFor(x => x.Role)
            .IsInEnum().WithMessage("Peran keluarga tidak valid.");
    }

    #endregion Constructors
}