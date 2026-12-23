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
            User[] Users = { 
                new PremiumUser("ANTONmozgoeb"),
                new PremiumUser("ZOmb"),
                new RegularUser("Taburetka"),
                new RegularUser("Tapochka")
            };

            PriceMonitor<Electronics> priceMonitor0 = new PriceMonitor<Electronics>();
            PriceMonitor<Electronics> priceMonitor1 = new PriceMonitor<Electronics>();

            foreach (var item in Users)
            {
                priceMonitor0.PriceChanged += item.PriceChange;
            }
            priceMonitor1.PriceChanged += Users[0].PriceChange;
            priceMonitor1.PriceChanged += Users[1].PriceChange;

            priceMonitor0.PriceChange(electronics[0], 15000);
            priceMonitor1.PriceChange(electronics[1], 15000);

        }
    }
}
