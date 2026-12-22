using System;
using System.Collections.Generic;
using System.Text;

namespace Task_35
{
    internal class Pair<TFirst, TSecond>
    {
        public TFirst First { get; set; }
        public TSecond Second { get; set; }
        public Pair(TFirst first, TSecond second)
        {
            First = first;
            Second = second;
        }
        public void PrintPair()
        { 
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"First:{First}; Second:{Second}");
            Console.ResetColor();
        }
    }
}
