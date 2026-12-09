using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;
using System;
using System.Collections.Generic;
using System.Text;

namespace Adita.Varesma.Domain.Finance.CashAccounts
{
    public class CashAccount : Entity<Guid>
    {

        #region Constructors
        private CashAccount() { }

        public CashAccount(string name, decimal initialBalance = 0, string? accountNumber = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException(DomainMessages.CashEmptyName);

            Name = name;
            CurrentBalance = initialBalance;
            AccountNumber = accountNumber;
            IsActive = true;
        }
        #endregion Constructors

        #region Public properties
        public string Name { get; private set; } = string.Empty;
        public string? AccountNumber { get; private set; }
        public decimal CurrentBalance { get; private set; }
        public bool IsActive { get; private set; }
        #endregion Public properties

        #region Public methods
        public void UpdateInfo(string name, string? accountNumber)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException(DomainMessages.CashEmptyName, DomainExceptionCodes.CashEmptyName);

            Name = name.Trim();
            AccountNumber = string.IsNullOrWhiteSpace(accountNumber) ? null : accountNumber.Trim();
        }

        public void Deposit(decimal amount)
        {
            if (!IsActive)
                throw new DomainException(DomainMessages.CashInactiveAccount, DomainExceptionCodes.CashInactiveAccount);

            if (amount <= 0)
                throw new DomainException(DomainMessages.CashInvalidIncomeAmount, DomainExceptionCodes.CashInvalidAmount);

            CurrentBalance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (!IsActive)
                throw new DomainException(DomainMessages.CashInactiveAccount, DomainExceptionCodes.CashInactiveAccount);

            if (amount <= 0)
                throw new DomainException(DomainMessages.CashInvalidExpenseAmount, DomainExceptionCodes.CashInvalidAmount);

            if (CurrentBalance < amount)
                throw new DomainException(DomainMessages.CashInsufficientBalance, DomainExceptionCodes.CashInsufficientBalance);

            CurrentBalance -= amount;
        }

        public void Deactivate() => IsActive = false;

        public void Activate() => IsActive = true;
        #endregion Public methods
    }
}
