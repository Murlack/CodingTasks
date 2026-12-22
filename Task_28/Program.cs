namespace Task_28
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Класс Rectangle. 
            // Создайте класс с приватными полями width и height.
            // Добавьте методы для вычисления площади и периметра.
            Rectangle rectangle = new Rectangle(width:15.1f,height:50.5f);
            Console.WriteLine(rectangle.GetPerimeter());
            Console.WriteLine(rectangle.GetSquare());
        }
    }
}
