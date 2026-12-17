using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Patrols.Commands;

public sealed class RemovePatrolMemberCommandValidator : AbstractValidator<RemovePatrolMemberCommand>
{
    #region Constructors

    public RemovePatrolMemberCommandValidator()
    {
        RuleFor(x => x.ScheduleId)
            .NotEmpty().WithMessage(ValidationMessages.PatrolScheduleIdIsRequired);

        RuleFor(x => x.ResidentId)
            .NotEmpty().WithMessage(ValidationMessages.ResidentIdIsRequired);
    }

    #endregion Constructors
}