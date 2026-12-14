using FluentValidation;

namespace Adita.Varesma.Application.Residency.Residents.Commands;

public sealed class UpdateResidentProfileCommandValidator : AbstractValidator<UpdateResidentProfileCommand>
{
    #region Constructors

    public UpdateResidentProfileCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID warga wajib diisi.");

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Nama lengkap wajib diisi.")
            .MaximumLength(150).WithMessage("Nama lengkap maksimal 150 karakter.");

        RuleFor(x => x.NationalIdValue)
            .NotEmpty().WithMessage("NIK wajib diisi.")
            .Length(16).WithMessage("NIK harus terdiri dari 16 digit.")
            .Matches("^[0-9]{16}$").WithMessage("NIK hanya boleh berisi angka.");
    }

    #endregion Constructors
}