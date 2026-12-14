using FluentValidation;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed class CreatePatrolScheduleCommandValidator : AbstractValidator<CreatePatrolScheduleCommand>
{
    #region Constructors

    public CreatePatrolScheduleCommandValidator()
    {
        RuleFor(x => x.GroupName)
            .NotEmpty().WithMessage("Nama regu/kelompok ronda wajib diisi.")
            .MaximumLength(100).WithMessage("Nama regu maksimal 100 karakter.");

        RuleFor(x => x.ResidentIds)
            .NotEmpty().WithMessage("Minimal harus ada 1 petugas ronda.");

        RuleForEach(x => x.ResidentIds)
            .NotEmpty().WithMessage("ID warga petugas ronda tidak valid.");

        RuleFor(x => x.Notes)
            .MaximumLength(500).WithMessage("Catatan maksimal 500 karakter.")
            .When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }

    #endregion Constructors
}