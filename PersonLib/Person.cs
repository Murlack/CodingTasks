namespace PersonLib
{
    public class Person
    {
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
