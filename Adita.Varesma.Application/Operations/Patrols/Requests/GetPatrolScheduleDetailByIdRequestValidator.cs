using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Patrols.Requests;

public sealed class GetPatrolScheduleDetailByIdRequestValidator : AbstractValidator<GetPatrolScheduleDetailByIdRequest>
{
    #region Constructors

    public GetPatrolScheduleDetailByIdRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.IdIsRequired);
    }

    #endregion Constructors
}
