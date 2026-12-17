using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed class AssignPatrolMemberCommandValidator : AbstractValidator<AssignPatrolMemberCommand>
{
    #region Constructors

    public AssignPatrolMemberCommandValidator()
    {
        RuleFor(x => x.ScheduleId)
            .NotEmpty().WithMessage(ValidationMessages.PatrolScheduleIdIsRequired);

        RuleFor(x => x.ResidentId)
            .NotEmpty().WithMessage(ValidationMessages.ResidentIdIsRequired);
    }

    #endregion Constructors
}