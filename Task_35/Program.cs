namespace Task_35
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Условие: Обобщения могут принимать несколько параметров типа.
            //Создай класс Pair<TFirst, TSecond>, который связывает два объекта разных типов вместе.
            //У класса должно быть два свойства: First типа TFirst и Second типа TSecond, а также конструктор, который их принимает.
            //Реализуй метод void PrintPair(), который просто выводит в консоль оба значения.
            //Пример использования: Ты сможешь создать пару, где первый элемент — это int (ID сотрудника), а второй — string (его имя): new Pair<int, string>(101, "Иван")

            Pair<int, string>[] pair = { 
                new Pair<int, string>(0, "DImoooooon тутуру руру тутуру руру"),
                new Pair<int, string>(1, "DImoooooon "),
                new Pair<int, string>(2, "руру тутуру руру"),
                new Pair<int, string>(3, "тутуру руру"),
            };

            foreach (var item in pair)
            {
                item.PrintPair(); 
            }
        }
    }
}
