namespace Task_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Создай цикл, который выводит на консоль N раз переменную типа string name = “your name”;
            // значение переменной N задаётся с консоли.

            string name = "Murlack";

            Console.WriteLine("Введи число");
            int.TryParse(Console.ReadLine(),out int n);

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine(name);
            }
        }
    }
}
