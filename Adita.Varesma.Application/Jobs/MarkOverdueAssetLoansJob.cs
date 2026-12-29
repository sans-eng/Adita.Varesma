using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Inventory.Loans;
using Adita.Varesma.Domain.Inventory.Loans;

namespace Adita.Varesma.Application.Jobs;

public sealed class MarkOverdueAssetLoansJob(IAssetLoanRepository loanRepository, IUnitOfWork unitOfWork)
{
    #region Constants

    private const int BatchSize = 100;

    #endregion Constants

    #region Public Methods

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        var today = JobClock.Today;

        while (true)
        {
            var page = await loanRepository.GetPagedAsync(
                1,
                BatchSize,
                loan => loan,
                loan => loan.Status == LoanStatus.Borrowed
                    && loan.OverdueMarkedAtUtc == null
                    && loan.ExpectedReturnDate < today,
                cancellationToken: cancellationToken);

            var marked = page.Items.Count(loan => loan.MarkOverdue(today));
            if (marked == 0)
                break;

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }

    #endregion Public Methods
}
