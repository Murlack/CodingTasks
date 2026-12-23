using System;
using System.Collections.Generic;
using System.Text;

namespace Task_36
{
    internal class SimpleListException : Exception
    {
        public SimpleListException()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("МЕСТО ЗАКОНЧИЛОСЬ");
            Console.ResetColor();
        }
    }
}
