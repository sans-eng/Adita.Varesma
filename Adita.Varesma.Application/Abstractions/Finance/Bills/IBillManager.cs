using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.Bills;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Finance.Bills;
using Adita.Varesma.Domain.Resources;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Adita.Varesma.Application.Abstractions.Finance.Bills
{
    public interface IBillManager
    {
        #region Methods
        Task<Outcome<Guid, BillError>> CreateSingleAsync(
        Guid householdId,
        string title,
        int periodMonth,
        int periodYear,
        decimal amount,
        DateOnly dueDate,
        CancellationToken cancellationToken = default);

        Task<Outcome<int, BillError>> GenerateMonthlyFromRecurringAsync(
            Guid recurringBillId,
            int periodMonth,
            int periodYear,
            CancellationToken cancellationToken = default);

        Task<Outcome<Unit, BillError>> CancelAsync(Guid billId, CancellationToken cancellationToken = default);
        #endregion Methods
    }
}
