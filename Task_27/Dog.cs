using System;
using System.Collections.Generic;
using System.Text;

namespace Task_27
{
    internal class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("ГАВ ГАВ");
            base.MakeSound();
        }
    }
}
