namespace Task_14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Создай двумерный массив размером 4х4, заполни его с консоли и выведи;
            //используй тип данных float для массива.
            //Отсортируй его по возрастанию.

            float[,] numbers = new float[4, 4];
            float[] numbersCL = new float[numbers.Length];

            for (int i = 0; i < numbers.GetLength(0); i++)
            {
                for (int l = 0; l < numbers.GetLength(1); l++)
                {
                    float.TryParse(Console.ReadLine(), out numbers[i,l]);
                }
            }
            int k = 0;
            for (int i = 0; i < numbers.GetLength(0); i++)
            {
                for (int l = 0; l < numbers.GetLength(1); l++)
                {
                    numbersCL[k++] = numbers[i,l];
                }
            }

            for (int i = 0; i < numbersCL.Length; i++)
            {
                for (int l = 0; l < numbersCL.Length-1; l++)
                {
                    if (numbersCL[l] > numbersCL[l + 1])
                    {
                        float temp = numbersCL[l];
                        numbersCL[l] = numbersCL[l+1];
                        numbersCL[l + 1] = temp;
                    }
                }
            }

            k = 0;
            for (int i = 0; i < numbers.GetLength(0); i++)
            {
                for (int l = 0; l < numbers.GetLength(1); l++)
                {
                    numbers[i, l] = numbersCL[k++];
                }
            }

            for (int i = 0; i < numbers.GetLength(0); i++)
            {
                for (int l = 0; l < numbers.GetLength(1); l++)
                {
                    Console.Write(numbers[i,l] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
