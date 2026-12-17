using Adita.Varesma.Application.Common.Pagination;
using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.Residents;

public sealed class ResidentQueryFilterValidator : AbstractValidator<ResidentQueryFilter>
{
    #region Constructors

    public ResidentQueryFilterValidator()
    {
        Include(new PaginatedFilterValidator<ResidentQueryFilter>());

        RuleFor(x => x.Role)
            .IsInEnum()
            .When(x => x.Role.HasValue)
            .WithMessage(ValidationMessages.InvalidFamilyRole);

        RuleFor(x => x.Gender)
            .IsInEnum()
            .When(x => x.Gender.HasValue)
            .WithMessage(ValidationMessages.InvalidGender);

        RuleFor(x => x.Status)
            .IsInEnum()
            .When(x => x.Status.HasValue)
            .WithMessage(ValidationMessages.InvalidResidentStatus);

        RuleFor(x => x.FullName)
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.FullName))
            .WithMessage(ValidationMessages.FullNameFilterExceedMaxLength);

        RuleFor(x => x.NationalId)
            .MaximumLength(16)
            .When(x => !string.IsNullOrWhiteSpace(x.NationalId))
            .WithMessage(ValidationMessages.NationalIdFilterExceedMaxLength);

        RuleFor(x => x.Search)
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Search))
            .WithMessage(ValidationMessages.SearchKeywordExceedMaxLength);
    }

    #endregion Constructors
}
