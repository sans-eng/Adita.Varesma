using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed class RecordPatrolAttendanceCommandValidator : AbstractValidator<RecordPatrolAttendanceCommand>
{
    #region Constructors

    public RecordPatrolAttendanceCommandValidator()
    {
        RuleFor(x => x.ScheduleId)
            .NotEmpty().WithMessage(ValidationMessages.PatrolScheduleIdIsRequired);

        RuleFor(x => x.ResidentId)
            .NotEmpty().WithMessage(ValidationMessages.ResidentIdIsRequired);

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage(ValidationMessages.InvalidPatrolAttendanceStatus);

        RuleFor(x => x.Note)
            .MaximumLength(300).WithMessage(ValidationMessages.AttendanceNoteExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.Note));
    }

    #endregion Constructors
}