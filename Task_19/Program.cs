namespace Task_19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Создай пятимерный массив и выведи его на консоль.
            byte[,,,,] arr = new byte[2,2,2,2,2];

            foreach (var item in arr)
            {
                Console.WriteLine(item);
            }
        }
    }
}
