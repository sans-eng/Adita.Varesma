using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Letters.Requests;

public sealed class CountApprovedLettersInYearRequestValidator : AbstractValidator<CountApprovedLettersInYearRequest>
{
    #region Constructors

    public CountApprovedLettersInYearRequestValidator()
    {
        RuleFor(x => x.TemplateCode)
            .NotEmpty().WithMessage(ValidationMessages.TemplateCodeIsRequired)
            .MaximumLength(50).WithMessage(ValidationMessages.TemplateCodeExceedMaxLength);

        RuleFor(x => x.Year)
            .InclusiveBetween(2000, 2100).WithMessage(ValidationMessages.InvalidYear);
    }

    #endregion Constructors
}
