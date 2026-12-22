using System;
using System.Collections.Generic;
using System.Text;

namespace Task_30
{
    internal class BusinessWallet : Wallet
    {
        public BusinessWallet(decimal value) : base(value) { }
        public BusinessWallet() : base() { }
        public override decimal Withdraw(decimal amount)
        {
            base.Withdraw(amount * 2 / 100);

            return base.Withdraw(amount);
        }
    }
}
