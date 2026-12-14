using FluentValidation;

namespace Adita.Varesma.Application.Residency.Households.Commands;

public sealed class UpdateHouseholdCommandValidator : AbstractValidator<UpdateHouseholdCommand>
{
    #region Constructors

    public UpdateHouseholdCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID rumah/KK wajib diisi.");

        RuleFor(x => x.HouseNumber)
            .NotEmpty().WithMessage("Nomor rumah wajib diisi.")
            .MaximumLength(20).WithMessage("Nomor rumah maksimal 20 karakter.");

        RuleFor(x => x.FamilyCardNumber)
            .NotEmpty().WithMessage("Nomor Kartu Keluarga wajib diisi.")
            .Length(16).WithMessage("Nomor Kartu Keluarga harus terdiri dari 16 digit.")
            .Matches("^[0-9]{16}$").WithMessage("Nomor Kartu Keluarga hanya boleh berisi angka.");

        RuleFor(x => x.OccupancyStatus)
            .IsInEnum().WithMessage("Status hunian tidak valid.");
    }

    #endregion Constructors
}