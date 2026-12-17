using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Operations.Complaints.Requests;

public sealed class GetComplaintsRequestValidator : AbstractValidator<GetComplaintsRequest>
{
    #region Constructors

    public GetComplaintsRequestValidator()
    {
        RuleFor(x => x.Filter)
            .NotNull().WithMessage(ValidationMessages.FilterIsRequired)
            .SetValidator(new ComplaintQueryFilterValidator());
    }

    #endregion Constructors
}
