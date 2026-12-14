using FluentValidation;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed class UpdateCashAccountInfoCommandValidator : AbstractValidator<UpdateCashAccountInfoCommand>
{
    #region Constructors

    public UpdateCashAccountInfoCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID akun kas wajib diisi.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nama akun kas wajib diisi.")
            .MaximumLength(100).WithMessage("Nama akun kas maksimal 100 karakter.");

        RuleFor(x => x.AccountNumber)
            .MaximumLength(50).WithMessage("Nomor rekening maksimal 50 karakter.")
            .When(x => !string.IsNullOrWhiteSpace(x.AccountNumber));
    }

    #endregion Constructors
}