using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.Bills;
using MediatR;

namespace Adita.Varesma.Application.Abstractions.Finance.Bills
{
    public interface IRecurringBillManager
    {
        #region Methods
        Task<Outcome<Guid, RecurringBillError>> CreateAsync(
             string title,
             decimal defaultAmount,
             int dueDayOfMonth,
             CancellationToken cancellationToken = default);

        Task<Outcome<Unit, RecurringBillError>> UpdateAsync(
              Guid id,
              string title,
              decimal defaultAmount,
              int dueDayOfMonth,
              CancellationToken cancellationToken = default);

        Task<Outcome<Unit, RecurringBillError>> SetActiveStatusAsync(Guid id, bool isActive, CancellationToken cancellationToken = default);
        #endregion Methods
    }
}
