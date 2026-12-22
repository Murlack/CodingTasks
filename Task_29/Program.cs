namespace Task_29
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Создай абстрактный класс Vehicle (Транспортное средство).
            //Добавь в него инкапсулированные свойства: Model (название) и BaseDailyRate (базовая стоимость аренды в сутки, decimal).
            //Сделай так, чтобы стоимость нельзя было установить меньше нуля.
            //Добавь виртуальный метод decimal CalculateRentalCost(int days), который просто умножает дни на базовую стоимость.
            //Создай класс-наследник Car (Автомобиль).
            //Переопредели (override) метод расчета стоимости: если машина арендуется более чем на 7 дней, дается скидка 10%.
            //Создай класс-наследник Motorcycle (Мотоцикл).
            //Переопредели метод расчета стоимости: к итоговой сумме всегда добавляется фиксированная стоимость страховки за весь период (например, +500 рублей).
            //Проверка: В методе Main создай Vehicle[], добавь туда машину и мотоцикл.
            //Запусти цикл и выведи стоимость аренды каждого транспорта на 10 дней.
            Car car = new Car("GOBS", 500);
            Motorcycle motorcycle = new Motorcycle("Motorcycle", 500);

            for (int i = 1; i < 11; i++)
            {
                Console.WriteLine($"i={i}");
                Console.WriteLine($"CAR model{car.Model} BaseDailyRate{car.BaseDailyRate} CalculateRentalCost{car.CalculateRentalCost(i)}");
                Console.WriteLine($"CAR model{motorcycle.Model} BaseDailyRate{motorcycle.BaseDailyRate} CalculateRentalCost{motorcycle.CalculateRentalCost(i)}");
            }
        }
    }
}
