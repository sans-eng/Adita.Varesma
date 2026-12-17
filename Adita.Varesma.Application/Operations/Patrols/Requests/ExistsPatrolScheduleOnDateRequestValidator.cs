using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Patrols.Requests;

public sealed class ExistsPatrolScheduleOnDateRequestValidator : AbstractValidator<ExistsPatrolScheduleOnDateRequest>
{
    #region Constructors

    public ExistsPatrolScheduleOnDateRequestValidator()
    {
        RuleFor(x => x.PatrolDate)
            .NotEqual(default(DateOnly)).WithMessage(ValidationMessages.PatrolDateIsRequired);
    }

    #endregion Constructors
}
