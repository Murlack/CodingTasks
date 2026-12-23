using System;
using System.Collections.Generic;
using System.Text;

namespace Task_37
{
    internal class Clothing : Product
    {
        public Clothing(decimal price, string name) : base(price, name) { }
        public Clothing() : base() { }
    }
}
