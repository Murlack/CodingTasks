using System;
using System.Collections.Generic;
using System.Text;

namespace Task_31
{
    internal class GameArena
    {
        public void Fight(Player p1, Player p2)
        {
            Items item1 = p1.MakeMove();
            Items item2 = p2.MakeMove();

            if (item1 == Items.ножницы && item2 == Items.бумага)
                Console.WriteLine($"{p1.Name} победил");

            else if (item1 == Items.бумага && item2 == Items.камень)
                Console.WriteLine($"{p1.Name} победил");

            else if (item1 == Items.ножницы && item2 == Items.бумага)
                Console.WriteLine($"{p1.Name} победил");
            else
                Console.WriteLine($"{p2.Name} победил");
        }
    }
}
