namespace Task_34
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Условие: Представь, что у тебя есть базовый класс Vehicle (Транспортное средство) с полем public string Model { get; set; }.
            //И от него унаследованы два класса: Car и Bike.
            //Создай обобщенный класс Garage<T>, где тип T ограничен этим базовым классом (where T : Vehicle).
            //Внутри гаража сделай метод void InspectVehicle(T vehicle).
            //Благодаря ограничению where, внутри этого метода тебе будет доступно поле .Model.
            //Выведи в консоль сообщение: "Проверяем транспортное средство модели: [Имя Модели]".
            //Попробуй в основном коде передать в гараж обычную строку string - компилятор должен выдать ошибку.

            Bike bike = new Bike("Bike123");
            Car car = new Car("Car123");
            Garage<Vehicle> garage = new Garage<Vehicle>();
            garage.InspectVehicle(car);
            garage.InspectVehicle(bike);
            //garage.InspectVehicle("bike"); error
        }
    }
}
