using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.Households.Requests;

public sealed class ExistsHouseholdByFamilyCardNumberRequestValidator : AbstractValidator<ExistsHouseholdByFamilyCardNumberRequest>
{
    #region Constructors

    public ExistsHouseholdByFamilyCardNumberRequestValidator()
    {
        RuleFor(x => x.FamilyCardNumber)
            .NotEmpty().WithMessage(ValidationMessages.FamilyCardNumberIsRequired)
            .Matches("^[0-9]{16}$").WithMessage(ValidationMessages.InvalidFamilyCardNumber);

        RuleFor(x => x.ExcludeId)
            .NotEqual(Guid.Empty)
            .When(x => x.ExcludeId.HasValue)
            .WithMessage(ValidationMessages.InvalidId);
    }

    #endregion Constructors
}
