using System;
using System.Collections.Generic;
using System.Text;

namespace Task_29
{
    internal class Motorcycle : Vehicle
    {
        public Motorcycle(string model, decimal baseDailyRate) : base(model, baseDailyRate) { }
        public override decimal CalculateRentalCost(int days) => base.CalculateRentalCost(days) + 500;
    }
}
