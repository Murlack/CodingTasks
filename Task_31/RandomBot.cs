using System;
using System.Collections.Generic;
using System.Text;

namespace Task_31
{
    internal class RandomBot : Player
    {
        public Random random;

        public RandomBot()
        {
            Name = "RandomBot";
            random = new Random();
        }
        public override Items MakeMove()
        {
            Items[] items = { Items.бумага, Items.камень, Items.ножницы }; 
            int index = random.Next(0, 3);

            return items[index];
        }
    }
}
