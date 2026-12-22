namespace Task_25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Товар на складе. Напишите класс Product с полями name, price, quantity.
            // Добавьте методы для изменения количества и расчёта общей стоимости партии.
            // реализовать защиту от дурака.
            Product product = new Product("banana",100,500);
            product.ChangeQuantity(100);
            product.ChangePrice(120);
        }
    }
}
