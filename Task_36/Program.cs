namespace Task_36
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Условие: Напиши свой упрощенный аналог динамического списка List<T>.
            //Внутри класса SimpleList<T> должен храниться обычный массив T[] фиксированного размера (например, на 10 элементов)
            //и счетчик int count, показывающий, сколько элементов сейчас реально добавлено.
            //Наложи ограничение: тип T должен быть классом и иметь конструктор по умолчанию (where T : class, new()).
            //Реализуй методы:void Add(T item) — добавляет элемент в массив на место count и увеличивает счетчик.
            //T CreateAndAdd() — этот метод должен сам создать объект с помощью new T(),
            //добавить его в массив и вернуть созданный объект наружу.
            //Создай свой класс  SimpleListException и в случай ошибочного ввода данных выбрасывай данный тип исключений
            SimpleListException[] simpleListException = new SimpleListException[3];
            SimpleList<SimpleListException> simpleList = new SimpleList<SimpleListException>(simpleListException);
            simpleList.Add(new SimpleListException());
            simpleList.Add(new SimpleListException());
            simpleList.Add(new SimpleListException());
            simpleList.Add(new SimpleListException());
        }
    }
}
