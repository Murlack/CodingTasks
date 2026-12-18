namespace Task_17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Создай массив одномерный, размер 300, заполни его с помощью random.next(-800,800);
            //и сделай поиск по этому массиву найди элементы "-6,90,666,-300,26,-26",
            //посчитай каждый и выведи сколько раз встречались в массиве.
            int[] numbers = new int[300];
            Random random = new Random();
            int index_6=0, index_90=0, index_666 = 0, index_300 =0, index_26=0, index26=0;

            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = random.Next(-800, 800);

                switch (numbers[i])
                {
                    case -6:
                        index_6++;
                        break;
                    case 90:
                        index_90++;
                        break;
                    case 666:
                        index_666++;
                        break;
                    case -300:
                        index_300++;
                        break;
                    case 26:
                        index_26++;
                        break;
                    case -26:
                        index26++;
                        break;
                }

            }

            Console.WriteLine($" 90: {index_90}\n -6: {index_6}\n -26: {index26}\n 26: {index_26}\n -300: {index_300}\n 666: {index_666}\n");

        }
    }
}
