namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Создай переменные со всеми типами данных, которые ты помнишь, и заполни их.

            int number0 = 10;
            bool isTrue = true;
            float number1 = number0 + 0.1f;
            decimal number2 = number0 + 0.0002m;
            char char0 = '*';
            string chars = new string(char0,number0);
            object locker = new object();
            byte byte0 = 255;

            Console.WriteLine($"{number0} {isTrue} {number1} {number2} {char0} {chars} {locker} {byte0}");
        }
    }
}
