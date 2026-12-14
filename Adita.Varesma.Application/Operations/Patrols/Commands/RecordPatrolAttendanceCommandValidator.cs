using FluentValidation;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed class RecordPatrolAttendanceCommandValidator : AbstractValidator<RecordPatrolAttendanceCommand>
{
    #region Constructors

    public RecordPatrolAttendanceCommandValidator()
    {
        RuleFor(x => x.ScheduleId)
            .NotEmpty().WithMessage("ID jadwal ronda wajib diisi.");

        RuleFor(x => x.ResidentId)
            .NotEmpty().WithMessage("ID warga wajib diisi.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Status kehadiran ronda tidak valid.");

        RuleFor(x => x.Note)
            .MaximumLength(300).WithMessage("Catatan kehadiran maksimal 300 karakter.")
            .When(x => !string.IsNullOrWhiteSpace(x.Note));
    }

    #endregion Constructors
}