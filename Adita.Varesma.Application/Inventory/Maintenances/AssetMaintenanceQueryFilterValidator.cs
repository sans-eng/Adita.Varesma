using Adita.Varesma.Application.Common.Pagination;
using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Maintenances;

public sealed class AssetMaintenanceQueryFilterValidator : AbstractValidator<AssetMaintenanceQueryFilter>
{
    #region Constructors

    public AssetMaintenanceQueryFilterValidator()
    {
        Include(new PaginatedFilterValidator<AssetMaintenanceQueryFilter>());

        RuleFor(x => x.Type)
            .IsInEnum()
            .When(x => x.Type.HasValue)
            .WithMessage(ValidationMessages.InvalidMaintenanceType);

        RuleFor(x => x.MaintenanceDateTo)
            .GreaterThanOrEqualTo(x => x.MaintenanceDateFrom!.Value)
            .When(x => x.MaintenanceDateFrom.HasValue && x.MaintenanceDateTo.HasValue)
            .WithMessage(ValidationMessages.InvalidFilterDateRange);

        RuleFor(x => x.MinCost)
            .GreaterThanOrEqualTo(0m)
            .When(x => x.MinCost.HasValue)
            .WithMessage(ValidationMessages.CostFilterMustBeGreaterThanOrEqualToZero);

        RuleFor(x => x.MaxCost)
            .GreaterThanOrEqualTo(0m)
            .When(x => x.MaxCost.HasValue)
            .WithMessage(ValidationMessages.CostFilterMustBeGreaterThanOrEqualToZero);

        RuleFor(x => x.MinCost)
            .LessThanOrEqualTo(x => x.MaxCost!.Value)
            .When(x => x.MinCost.HasValue && x.MaxCost.HasValue)
            .WithMessage(ValidationMessages.InvalidCostRange);

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.Description))
            .WithMessage(ValidationMessages.DescriptionFilterExceedMaxLength);

        RuleFor(x => x.Search)
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Search))
            .WithMessage(ValidationMessages.SearchKeywordExceedMaxLength);
    }

    #endregion Constructors
}
