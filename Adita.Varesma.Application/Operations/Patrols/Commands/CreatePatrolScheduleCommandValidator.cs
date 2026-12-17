using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed class CreatePatrolScheduleCommandValidator : AbstractValidator<CreatePatrolScheduleCommand>
{
    #region Constructors

    public CreatePatrolScheduleCommandValidator()
    {
        RuleFor(x => x.GroupName)
            .NotEmpty().WithMessage(ValidationMessages.GroupNameIsRequired)
            .MaximumLength(100).WithMessage(ValidationMessages.GroupNameExceedMaxLength);

        RuleFor(x => x.ResidentIds)
            .NotEmpty().WithMessage(ValidationMessages.PatrolMembersAreRequired);

        RuleForEach(x => x.ResidentIds)
            .NotEmpty().WithMessage(ValidationMessages.InvalidPatrolResidentId);

        RuleFor(x => x.Notes)
            .MaximumLength(500).WithMessage(ValidationMessages.NotesExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }

    #endregion Constructors
}