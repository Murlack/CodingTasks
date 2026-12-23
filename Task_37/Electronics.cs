using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Task_37
{
    internal class Electronics : Product
    {
        public Electronics(decimal price, string name) : base(price,name){}
        public Electronics(): base(){ }
    }
}
