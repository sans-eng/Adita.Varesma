using FluentValidation;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class CreateSingleBillCommandValidator : AbstractValidator<CreateSingleBillCommand>
{
    #region Constructors

    public CreateSingleBillCommandValidator()
    {
        RuleFor(x => x.HouseholdId)
            .NotEmpty().WithMessage("ID rumah/KK wajib diisi.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Judul tagihan wajib diisi.")
            .MaximumLength(150).WithMessage("Judul tagihan maksimal 150 karakter.");

        RuleFor(x => x.PeriodMonth)
            .InclusiveBetween(1, 12).WithMessage("Bulan periode tagihan harus antara 1 sampai 12.");

        RuleFor(x => x.PeriodYear)
            .InclusiveBetween(2000, 2100).WithMessage("Tahun periode tagihan tidak valid.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Nominal tagihan harus lebih dari 0.");

        RuleFor(x => x.DueDate)
            .NotEmpty().WithMessage("Tanggal jatuh tempo wajib diisi.");
    }

    #endregion Constructors
}