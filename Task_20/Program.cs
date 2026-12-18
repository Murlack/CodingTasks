namespace Task_20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Создай метод, который сортирует двумерный массив типа string по длине каждого элемента массива по убыванию.
            //Создай метод, который выводит каждый элемент двумерного массива типа string.
            //Создай подходящий массив и передай в эти методы.

            string[,] names = {
                {"1234", "01234", "56", "5","0" },
                {"-1234", "90", "12", "9000","0"  },
                {"-90000", "-111", "2", "5","0"  }
            };

            names = Convert(
                strArr: Sort(Convert(names)),
                x: names.GetLength(0),
                y: names.GetLength(1));

            Print(names);
        }

        static void Print(string[,] arr)
        {
            int index = 0;

            foreach (var item in arr)
            { 
                Console.WriteLine(item);
            }
        }

        static string[] Sort(string[] strArr)
        {
            for (int i = 0; i < strArr.Length; i++)
            {
                for (int l = 0; l < strArr.Length; l++)
                {
                    if (strArr[i].Length < strArr[l].Length)
                    { 
                        var temp = strArr[i];
                        strArr[i] = strArr[l];
                        strArr[l] = temp;
                    }
                }
            }

            return strArr;
        }
        static string[] Convert(string[,] strArr)
        {
            string[] str = new string[strArr.Length];
            int index = 0;

            for (int i = 0; i < strArr.GetLength(0); i++)
            {
                for (int l = 0; l < strArr.GetLength(1); l++)
                {
                    str[index++] = strArr[i,l];
                }
            }

            return str;
        }
        static string[,] Convert(string[] strArr,int x,int y)
        {
            string[,] str = new string[x,y];
            int index = 0;

            for (int i = 0; i < str.GetLength(0); i++)
            {
                for (int l = 0; l < str.GetLength(1); l++)
                {
                    str[i, l] = strArr[index++];
                }
            }

            return str;
        }
    }
}
