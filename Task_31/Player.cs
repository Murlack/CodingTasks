using System;
using System.Collections.Generic;
using System.Text;

namespace Task_31
{
    internal abstract class Player
    {
        public string Name { get; set; }

        public abstract Items MakeMove();
    }
}
