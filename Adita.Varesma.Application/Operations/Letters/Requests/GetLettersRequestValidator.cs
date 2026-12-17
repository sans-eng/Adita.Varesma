using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Letters.Requests;

public sealed class GetLettersRequestValidator : AbstractValidator<GetLettersRequest>
{
    #region Constructors

    public GetLettersRequestValidator()
    {
        RuleFor(x => x.Filter)
            .NotNull().WithMessage(ValidationMessages.FilterIsRequired)
            .SetValidator(new LetterQueryFilterValidator());
    }

    #endregion Constructors
}
