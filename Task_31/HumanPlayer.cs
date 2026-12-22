using System;
using System.Collections.Generic;
using System.Text;

namespace Task_31
{
    internal class HumanPlayer : Player
    {
        public HumanPlayer(string name)
        {
            Name = name;
        }

        public override Items MakeMove()
        {
            Console.WriteLine("Введи число (камень) = 1, ножницы = 2, мумага = 3");
            int.TryParse(Console.ReadLine(), out int result);

            switch (result)
            {
                case 1:
                    return Items.камень;
                case 2:
                    return Items.ножницы;
                case 3:
                    return Items.бумага;
            }

            return Items.бумага;
        }
    }
}
