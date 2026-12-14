using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed class CancelAssetLoanCommandValidator : AbstractValidator<CancelAssetLoanCommand>
{
    #region Constructors

    public CancelAssetLoanCommandValidator()
    {
        RuleFor(x => x.LoanId)
            .NotEmpty().WithMessage("ID peminjaman wajib diisi.");
    }

    #endregion Constructors
}