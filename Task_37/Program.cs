namespace Task_37
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Умная торговая площадка (Marketplace Notification Hub)Суть: Напиши систему, где пользователи могут подписываться на изменение цен определенных товаров.
            //ООП: Базовый абстрактный класс Product (свойства Name, Price) и его наследники (например, Electronics, Clothing).
            //Абстрактный класс User и наследники (PremiumUser, RegularUser).
            //Обобщения: Создай класс PriceMonitor<TProduct> (где TProduct ограничен базовым классом Product).
            //Делегаты и События: Внутри PriceMonitor объяви событие PriceChanged.
            //Для него используй обобщенный делегат Action<TProduct, decimal> (передает сам товар и его старую цену).
            //При изменении цены товара монитор вызывает событие, а подписанные пользователи выводят в консоль кастомное сообщение.
            Electronics[] electronics = { 
                new Electronics(12000, "Стиральная Машинка"), 
                new Electronics(1500, "Зарядник")
            };
            User[] premiumUsers = { 
                new PremiumUser("ANTONmozgoeb"),
                new PremiumUser("ZOmb"),
                new RegularUser("Taburetka"),
                new RegularUser("Tapochka")
            };

            PriceMonitor<Electronics> priceMonitor = new PriceMonitor<Electronics>();

            foreach (var item in premiumUsers)
            {
                priceMonitor.PriceChanged += item.PriceChange;
            }

            priceMonitor.PriceChange(electronics[0], 15000);

        }
    }
}
