using System;
using System.Collections.Generic;
using System.Text;

namespace Task_24
{
    internal class BankAccount
    {
        private decimal _balance;

        public BankAccount(decimal value) => _balance = value;

        public BankAccount() => _balance = 0;

        public void Deposit(decimal value)
        {
            if (value < 0)
            {
                return;
            }

            _balance += value;
        }
        public void Withdraw(decimal value)
        {
            if (value > GetBalance())
            {
                return;
            }

            _balance -= value;
        }
        public decimal GetBalance() => _balance;
    }
}
