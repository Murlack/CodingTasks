namespace Task_30
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Создай базовый класс Wallet (Кошелек).
            //Внутри класса должно быть скрытое поле _balance (private или protected).
            //Пополнять и списывать деньги можно только через методы Deposit(decimal amount) и Withdraw(decimal amount).
            //Реализуй проверку: нельзя снять больше денег, чем есть на балансе, и нельзя оперировать отрицательными суммами.
            //Сделай метод Withdraw виртуальным.
            //Создай класс BusinessWallet.
            //У него за каждое снятие денег (Withdraw) удерживается комиссия 2% от снимаемой суммы.
            BusinessWallet businessWallet = new BusinessWallet(100);
            Wallet wallet = new Wallet(100);

            for (int i =1; i < 11; i++)
            {
                Console.WriteLine($"walet balance {wallet.GetBalance()}; сняли деньгу {wallet.Withdraw(i)}; i={i}; ");
                Console.WriteLine($"businessWallet balance {businessWallet.GetBalance()}; сняли деньгу {businessWallet.Withdraw(i)}; i={i}; ");
            }
        }
    }
}
