using FluentValidation;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class GenerateMonthlyBillsFromRecurringCommandValidator : AbstractValidator<GenerateMonthlyBillsFromRecurringCommand>
{
    #region Constructors

    public GenerateMonthlyBillsFromRecurringCommandValidator()
    {
        RuleFor(x => x.RecurringBillId)
            .NotEmpty().WithMessage("ID tagihan rutin wajib diisi.");

        RuleFor(x => x.PeriodMonth)
            .InclusiveBetween(1, 12).WithMessage("Bulan periode tagihan harus antara 1 sampai 12.");

        RuleFor(x => x.PeriodYear)
            .InclusiveBetween(2000, 2100).WithMessage("Tahun periode tagihan tidak valid.");
    }

    #endregion Constructors
}