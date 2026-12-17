using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.Residents.Requests;

public sealed class GetResidentDetailByIdRequestValidator : AbstractValidator<GetResidentDetailByIdRequest>
{
    #region Constructors

    public GetResidentDetailByIdRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.IdIsRequired);
    }

    #endregion Constructors
}
