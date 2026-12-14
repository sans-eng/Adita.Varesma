using FluentValidation;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed class CompletePatrolScheduleCommandValidator : AbstractValidator<CompletePatrolScheduleCommand>
{
    #region Constructors

    public CompletePatrolScheduleCommandValidator()
    {
        RuleFor(x => x.ScheduleId)
            .NotEmpty().WithMessage("ID jadwal ronda wajib diisi.");

        RuleFor(x => x.ReportNotes)
            .MaximumLength(1000).WithMessage("Catatan laporan ronda maksimal 1000 karakter.")
            .When(x => !string.IsNullOrWhiteSpace(x.ReportNotes));
    }

    #endregion Constructors
}