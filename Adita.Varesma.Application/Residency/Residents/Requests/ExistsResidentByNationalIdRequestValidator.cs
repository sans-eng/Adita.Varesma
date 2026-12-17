using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.Residents.Requests;

public sealed class ExistsResidentByNationalIdRequestValidator : AbstractValidator<ExistsResidentByNationalIdRequest>
{
    #region Constructors

    public ExistsResidentByNationalIdRequestValidator()
    {
        RuleFor(x => x.NationalIdValue)
            .NotEmpty().WithMessage(ValidationMessages.NationalIdIsRequired)
            .Matches("^[0-9]{16}$").WithMessage(ValidationMessages.InvalidNationalId);

        RuleFor(x => x.ExcludeId)
            .NotEqual(Guid.Empty)
            .When(x => x.ExcludeId.HasValue)
            .WithMessage(ValidationMessages.InvalidId);
    }

    #endregion Constructors
}
