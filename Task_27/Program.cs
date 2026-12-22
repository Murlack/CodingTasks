namespace Task_27
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Иерархия Animal и Cat/Dog. 
            //Базовый класс Animal с методом make_sound().
            //Создайте наследники Cat и Dog, переопределите метод так, чтобы животные издавали разные звуки.

            Dog dog = new Dog();
            Cat cat = new Cat();
            cat.MakeSound();
            dog.MakeSound();
        }
    }
}
