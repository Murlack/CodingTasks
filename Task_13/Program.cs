namespace Task_13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Создай одномерный массив размером 10 элементов типа char, отсортируй его и выведи.

            char[] chars = {'9','5','3','2','1','4','6','7','8','0'};

            for (int i = 0; i < chars.Length; i++)
            {
                for (int g = 0; g < chars.Length; g++)
                {
                    if (chars[i] < chars[g])
                    { 
                        char temp = chars[i];
                        chars[i] = chars[g];
                        chars[g] = temp;
                    }
                }
            }

            foreach (var item in chars)
            {
                Console.WriteLine(item);
            }
        }
    }
}
