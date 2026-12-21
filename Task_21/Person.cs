using System;
using System.Collections.Generic;
using System.Text;

namespace Task_21
{
    internal class Person
    {
        //Cоздай class Person создай поля Age, Name, создай метод который выводит сообщение $"Привет меня звать: {Name}"

        public readonly int Age;

        public readonly string Name;

        public Person(int age, string name)
        { 
            Age = age;
            Name = name;
        }

        public void ShowMessage()
        {
            Console.WriteLine($"Привет меня звать {Name}");
        }
    }
}
