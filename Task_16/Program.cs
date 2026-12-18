namespace Task_16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Создай метод в main, который выводит двумерный массив float.
            //Создай метод, который сортирует двумерный массив по возрастанию.
            //Создай массив и передай в эти методы.

            float[,] arr = {
                {1,2,3,90,-90,-3333,8 },
                {0,12,23,45,56,67,78 }
            };

            SortArr();
            PrintArr();

            void PrintArr()
            {
                foreach (int i in arr)
                {
                    Console.WriteLine(i);
                }
            }
            void SortArr()
            {
                float[] Num = new float[arr.Length];

                int index = 0;

                foreach (var item in arr)
                {
                    Num[index++] = item;
                }
                index = 0;

                for (int i = 0; i < Num.Length; i++)
                {
                    for (int l = 0; l < Num.Length; l++)
                    {
                        if (Num[i] > Num[l])
                        {
                            var temp = Num[i];
                            Num[i] = Num[l];
                            Num[l] = temp;
                        }
                    }
                }

                for (int i = 0; i < arr.GetLength(0); i++)
                {
                    for (int l = 0; l < arr.GetLength(1); l++)
                    {
                        arr[i, l] = Num[index++];
                    }
                }
            }
        }
    }
}
