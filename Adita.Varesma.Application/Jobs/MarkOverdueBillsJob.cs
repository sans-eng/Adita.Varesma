using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Finance.Bills;

namespace Adita.Varesma.Application.Jobs;

public sealed class MarkOverdueBillsJob(IRepository<Bill> billRepository, IUnitOfWork unitOfWork)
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
            var page = await billRepository.GetPagedAsync(
                1,
                BatchSize,
                bill => bill,
                bill => bill.OverdueMarkedAtUtc == null
                    && bill.Status != BillStatus.Paid
                    && bill.Status != BillStatus.Cancelled
                    && bill.DueDate < today,
                cancellationToken: cancellationToken);

            var marked = page.Items.Count(bill => bill.MarkOverdue(today));
            if (marked == 0)
                break;

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }

    #endregion Public Methods
}
