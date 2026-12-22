using System;
using System.Collections.Generic;
using System.Text;

namespace Task_34
{
    internal class Garage<T> where T: Vehicle
    {
        public void InspectVehicle(T vehicle)
        {
            Console.WriteLine($"Проверка транспорта {vehicle.Model}");
        }
    }
}
