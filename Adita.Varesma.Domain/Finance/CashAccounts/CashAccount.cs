using Adita.Varesma.Domain.Common;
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

        public CashAccount(string name, decimal initialBalance = 0, string? accountNumber = null) : base(Guid.CreateVersion7())
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException(DomainErrorMessages.CashEmptyName, DomainErrorCodes.CashEmptyName);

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
                throw new DomainException(DomainErrorMessages.CashEmptyName, DomainErrorCodes.CashEmptyName);

            Name = name.Trim();
            AccountNumber = string.IsNullOrWhiteSpace(accountNumber) ? null : accountNumber.Trim();
        }

        public void Deposit(decimal amount)
        {
            if (!IsActive)
                throw new DomainException(DomainErrorMessages.CashInactiveAccount, DomainErrorCodes.CashInactiveAccount);

            if (amount <= 0)
                throw new DomainException(DomainErrorMessages.CashInvalidAmount, DomainErrorCodes.CashInvalidAmount);

            CurrentBalance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (!IsActive)
                throw new DomainException(DomainErrorMessages.CashInactiveAccount, DomainErrorCodes.CashInactiveAccount);

            if (amount <= 0)
                throw new DomainException(DomainErrorMessages.CashInvalidAmount, DomainErrorCodes.CashInvalidAmount);

            if (CurrentBalance < amount)
                throw new DomainException(DomainErrorMessages.CashInsufficientBalance, DomainErrorCodes.CashInsufficientBalance);

            CurrentBalance -= amount;
        }

        public void Deactivate() => IsActive = false;

        public void Activate() => IsActive = true;
        #endregion Public methods
    }
}
