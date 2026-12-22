using System;
using System.Collections.Generic;
using System.Text;

namespace Task_30
{
    internal class Wallet
    {
        private decimal _balance;

        public Wallet(decimal balance)
        {
            _balance = balance;
        }
        public Wallet()
        {
            _balance = 0;
        }

        public decimal Deposit(decimal amount)
        {
            if (amount < 0)
                return 0;

            return _balance += amount;
        }
        public virtual decimal Withdraw(decimal amount)
        {
            if (amount < -1 && amount > _balance)
                return 0;

            _balance -= amount;

            return amount;
        }

        public decimal GetBalance() => _balance;
    }
}
