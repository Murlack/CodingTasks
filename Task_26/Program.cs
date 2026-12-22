namespace Task_26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Игра с врагами. 
            // Базовый класс Enemy с атрибутами health и damage переопределите метод атаки в class Goblin, Dragon.
            // Создайте наследников Goblin и Dragon.
            Goblin goblin = new Goblin(12,100, "GOBLIN");
            Dragon dragon = new Dragon(200,1000, "DRAGON");
            goblin.Attack(dragon);
            goblin.Attack(dragon);
            goblin.Attack(dragon);
            goblin.Attack(dragon);
        }
    }
}
