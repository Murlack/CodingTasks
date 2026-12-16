namespace Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Напиши программу, которая сравнивает 2 числа: если X>Y, выводи в консоль сообщение, что X>Y, иначе X<Y.

            int x = -90, y = 90;

            if (x > y)
            {
                Console.WriteLine("x>y");
            }
            else
            {
                Console.WriteLine("x<y");
            }
        }
    }
}
