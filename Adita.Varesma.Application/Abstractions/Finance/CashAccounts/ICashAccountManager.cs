using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.CashAccounts;
using MediatR;

namespace Adita.Varesma.Application.Abstractions.Finance.CashAccounts
{
    public interface ICashAccountManager
    {
        #region Methods
       Task<Outcome<Guid, CashError>> CreateAsync(
           string name,
           decimal initialBalance = 0,
           string? accountNumber = null,
           CancellationToken cancellationToken = default);

       Task<Outcome<Unit, CashError>> UpdateInfoAsync(
            Guid id,
            string name,
            string? accountNumber,
            CancellationToken cancellationToken = default);

        Task<Outcome<Unit, CashError>> RecordManualAdjustmentAsync(
            Guid cashAccountId,
            TransactionType type,
            decimal amount,
            string description,
            string? referenceCode = null,
            CancellationToken cancellationToken = default);

        Task<Outcome<Unit, CashError>> SetActiveStatusAsync(Guid id, bool isActive, CancellationToken cancellationToken = default);
        #endregion Methods
    }
}
