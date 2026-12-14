using FluentValidation;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class UpdateRecurringBillCommandValidator : AbstractValidator<UpdateRecurringBillCommand>
{
    #region Constructors

    public UpdateRecurringBillCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID tagihan rutin wajib diisi.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Nama tagihan rutin wajib diisi.")
            .MaximumLength(150).WithMessage("Nama tagihan rutin maksimal 150 karakter.");

        RuleFor(x => x.DefaultAmount)
            .GreaterThan(0).WithMessage("Nominal tagihan rutin harus lebih dari 0.");

        RuleFor(x => x.DueDayOfMonth)
            .InclusiveBetween(1, 31).WithMessage("Tanggal jatuh tempo harus antara tanggal 1 sampai 31.");
    }

    #endregion Constructors
}