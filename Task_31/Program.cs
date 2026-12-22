namespace Task_31
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Создай абстрактный класс Player.
            // У него должно быть имя и абстрактный метод string MakeMove().
            // Создай класс HumanPlayer : Player.
            // Его метод MakeMove() должен спрашивать ход у живого пользователя через Console.ReadLine() (ввод: камень, ножницы или бумага).
            // Создай класс RandomBot : Player.
            // Его метод выбирает ход случайно из трех вариантов.
            // Создай класс RockBot : Player.
            // Этот бот жульничает или просто всегда выбирает "камень".
            // Создай класс GameArena.
            // У нее должен быть метод void Fight(Player p1, Player p2), который берет двух любых игроков, вызывает у каждого MakeMove(), сравнивает результаты и объявляет победителя.
            // Проверка: Ты должен иметь возможность запустить в GameArena бой между HumanPlayer и RandomBot, или между RandomBot и RockBot.
            // Сама арена не должна знать, кто компьютер, а кто человек — она работает только с абстракцией Player.

            GameArena arena = new GameArena();
            Random random = new Random();
            int index1 = 0,index2 = 0;
            Player[] players = { 
                new RandomBot(), 
                new RockBot(), 
                new HumanPlayer("Murlack") 
            };
            
            for (int i = 0; i < 10; i++)
            {
                index1 = random.Next(0,3);
                index2 = random.Next(0,3);

                arena.Fight(players[index1], players[index2]);
            }
        }
    }
}
