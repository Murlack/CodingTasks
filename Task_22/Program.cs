using PersonLib;
namespace Task_22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Создай бибилиотеку PersonLib, создай class Person создай поля Age, Name, создай метод который выводит сообщение $"Привет меня звать: {Name}"
            Person person = new Person(10,"okokook");
            person.ShowMessage();
            
        }
    }
}
