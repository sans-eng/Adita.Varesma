using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Patrols.Requests;

public sealed class GetPatrolSchedulesRequestValidator : AbstractValidator<GetPatrolSchedulesRequest>
{
    #region Constructors

    public GetPatrolSchedulesRequestValidator()
    {
        RuleFor(x => x.Filter)
            .NotNull().WithMessage(ValidationMessages.FilterIsRequired)
            .SetValidator(new PatrolScheduleQueryFilterValidator());
    }

    #endregion Constructors
}
