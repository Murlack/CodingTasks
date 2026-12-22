namespace Task_32
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Условие: Создай обобщенный класс Box<T>, который представляет собой коробку для хранения одного предмета.
            // У класса должно быть приватное поле для хранения объекта и конструктор, принимающий этот объект.
            // Реализуй методы void Put(T item) (положить вещь, если коробка пуста) и T Take() (забрать вещь, очистив коробку).
            // Если коробка уже полная или пустая, выбрасывай соответствующее исключение BoxException созданное вами

            Box<string> box = new Box<string>();

            box.Put("name");
            box.Put("name");
            box.Put("name");
            box.Put("gdsgdgsdgsdg");
            box.Take();
            box.Take();
            box.Put("dfghjmnbvd23456");
        }
    }
}
