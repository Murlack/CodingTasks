namespace Task_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Создать одномерный массив типа int на 10 элементов.
            //Заполнить массив с помощью Console.ReadLine();
            //Создать переменную типа bool IsTrue;
            //заполнить её значением на ваше усмотрение.
            //Создать условие: если переменная IsTrue равна истине, тогда выполняй пункт ниже.
            //Вывести массив с использованием одного из 4 типов циклов на ваше усмотрение (for, foreach, while, do while).

            int[] numbers = new int[10];
            bool isTrue = true;

            for (int i = 0; i < numbers.Length; i++)
            {
                int.TryParse(Console.ReadLine(), out numbers[i]);
            }

            if (isTrue)
            {
                foreach (var item in numbers)
                {
                    Console.WriteLine(item);
                }
            }

        }
    }
}
