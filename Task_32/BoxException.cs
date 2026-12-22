using System;
using System.Collections.Generic;
using System.Text;

namespace Task_32
{
    internal class BoxException : Exception
    {
        public BoxException(bool isFull) : base() {
            if (isFull)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("коробка полная");
                Console.ResetColor();
            }
            else {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("коробка пустая");
                Console.ResetColor();
            }
        }
    }
}
