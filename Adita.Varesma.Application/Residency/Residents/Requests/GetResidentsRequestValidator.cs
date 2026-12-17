using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.Residents.Requests;

public sealed class GetResidentsRequestValidator : AbstractValidator<GetResidentsRequest>
{
    #region Constructors

    public GetResidentsRequestValidator()
    {
        RuleFor(x => x.Filter)
            .NotNull().WithMessage(ValidationMessages.FilterIsRequired)
            .SetValidator(new ResidentQueryFilterValidator());
    }

    #endregion Constructors
}
