using System;
using System.Collections.Generic;
using System.Text;

namespace Task_29
{
    internal class Car : Vehicle
    {
        public Car(string model, decimal baseDailyRate) : base(model, baseDailyRate){ }
        public override decimal CalculateRentalCost(int days)
        {
            decimal result = base.CalculateRentalCost(days);

            if(days > 7)
                return result - (result / 10);

            return result;
        }
    }
}
