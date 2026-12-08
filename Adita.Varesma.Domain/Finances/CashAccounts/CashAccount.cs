using Adita.Varesma.Domain.Primitives;
using System;
using System.Collections.Generic;
using System.Text;

namespace Adita.Varesma.Domain.Finances.CashAccounts
{
    public class CashAccount : Entity<Guid>
    {

        #region Constructors
        private CashAccount() { }

        public CashAccount(string name, decimal initialBalance = 0, string? accountNumber = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Nama akun kas wajib diisi.");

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
                throw new DomainException("Nama akun kas wajib diisi.", "CASH.EMPTY_NAME");

            Name = name.Trim();
            AccountNumber = string.IsNullOrWhiteSpace(accountNumber) ? null : accountNumber.Trim();
        }

        public void Deposit(decimal amount)
        {
            if (!IsActive)
                throw new DomainException("Akun kas sudah tidak aktif.", "CASH.INACTIVE_ACCOUNT");

            if (amount <= 0)
                throw new DomainException("Nominal pemasukan harus lebih dari 0.", "CASH.INVALID_AMOUNT");

            CurrentBalance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (!IsActive)
                throw new DomainException("Akun kas sudah tidak aktif.", "CASH.INACTIVE_ACCOUNT");

            if (amount <= 0)
                throw new DomainException("Nominal pengeluaran harus lebih dari 0.", "CASH.INVALID_AMOUNT");

            if (CurrentBalance < amount)
                throw new DomainException("Saldo kas tidak mencukupi.", "CASH.INSUFFICIENT_BALANCE");

            CurrentBalance -= amount;
        }

        public void Deactivate() => IsActive = false;

        public void Activate() => IsActive = true;
        #endregion Public methods
    }
}
