using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Letters.Requests;

public sealed class GetLetterDetailByIdRequestValidator : AbstractValidator<GetLetterDetailByIdRequest>
{
    #region Constructors

    public GetLetterDetailByIdRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.IdIsRequired);
    }

    #endregion Constructors
}
