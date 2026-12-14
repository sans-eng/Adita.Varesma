using FluentValidation;

namespace Adita.Varesma.Application.Residency.Residents.Commands;

public sealed class RemoveResidentFromHouseholdCommandValidator : AbstractValidator<RemoveResidentFromHouseholdCommand>
{
    #region Constructors

    public RemoveResidentFromHouseholdCommandValidator()
    {
        RuleFor(x => x.ResidentId)
            .NotEmpty().WithMessage("ID warga wajib diisi.");
    }

    #endregion Constructors
}