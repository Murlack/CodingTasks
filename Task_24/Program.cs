namespace Task_24
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Банковский счёт. Создайте класс BankAccount с приватным полем balance.
            //Реализуйте методы deposit() и withdraw() с валидацией
            //(нельзя вносить/снимать отрицательные суммы, нельзя снимать больше, чем есть на счёте).
            //Добавьте метод getBalance(), реализовать защиту от дурака

            BankAccount bankAccount = new BankAccount();
            Console.WriteLine(bankAccount.GetBalance());
            bankAccount.Deposit(500.5m);
            Console.WriteLine(bankAccount.GetBalance());
        }
    }
}
