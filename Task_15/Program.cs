namespace Task_15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Создай метод в main, который выводит одномерный массив.
            // Создай метод, который сортирует одномерный массив.
            // Создай массив и передай в эти методы.

            int[] arr = { 0,23,5,666,777,888,999,0,-90};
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
                for (int i = 0; i < arr.Length; i++)
                {
                    for (int l = 0; l < arr.Length; l++)
                    {
                        if (arr[i] > arr[l])
                        {
                            var temp = arr[i];
                            arr[i] = arr[l];
                            arr[l] = temp;
                        }
                    }
                }
            }
        }
    }
}
