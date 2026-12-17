using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.Households.Requests;

public sealed class ExistsHouseholdByHouseNumberRequestValidator : AbstractValidator<ExistsHouseholdByHouseNumberRequest>
{
    #region Constructors

    public ExistsHouseholdByHouseNumberRequestValidator()
    {
        RuleFor(x => x.HouseNumber)
            .NotEmpty().WithMessage(ValidationMessages.HouseNumberIsRequired)
            .MaximumLength(20).WithMessage(ValidationMessages.HouseNumberExceedMaxLength);

        RuleFor(x => x.ExcludeId)
            .NotEqual(Guid.Empty)
            .When(x => x.ExcludeId.HasValue)
            .WithMessage(ValidationMessages.InvalidId);
    }

    #endregion Constructors
}
