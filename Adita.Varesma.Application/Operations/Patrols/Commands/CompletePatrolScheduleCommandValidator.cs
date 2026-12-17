using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed class CompletePatrolScheduleCommandValidator : AbstractValidator<CompletePatrolScheduleCommand>
{
    #region Constructors

    public CompletePatrolScheduleCommandValidator()
    {
        RuleFor(x => x.ScheduleId)
            .NotEmpty().WithMessage(ValidationMessages.PatrolScheduleIdIsRequired);

        RuleFor(x => x.ReportNotes)
            .MaximumLength(1000).WithMessage(ValidationMessages.PatrolReportNotesExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.ReportNotes));
    }

    #endregion Constructors
}