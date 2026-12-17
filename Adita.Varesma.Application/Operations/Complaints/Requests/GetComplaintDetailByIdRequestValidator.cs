using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Complaints.Requests;

public sealed class GetComplaintDetailByIdRequestValidator : AbstractValidator<GetComplaintDetailByIdRequest>
{
    #region Constructors

    public GetComplaintDetailByIdRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.IdIsRequired);
    }

    #endregion Constructors
}
