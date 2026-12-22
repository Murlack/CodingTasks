using System;
using System.Collections.Generic;
using System.Text;

namespace Task_31
{
    internal class RockBot : Player
    {
        public RockBot()
        {
            Name = "RockBot";
        }
        public override Items MakeMove()
        {
            return Items.камень;
        }
    }
}
