using System;
using System.Collections.Generic;
using System.Text;

namespace Task_29
{
    internal abstract class Vehicle
    {
        private string _model;
        private decimal _baseDailyRate;
        public string Model { 
            get=>_model;
            set=>_model = (value.Length > 1)? value: "default";
        }
        public decimal BaseDailyRate {
            get=>_baseDailyRate;
            set => _baseDailyRate = (value >= 0) ? value : 0;
        }
        public Vehicle(string model, decimal baseDailyRate)
        {
            Model = model;
            BaseDailyRate = baseDailyRate;
        }
        public virtual decimal CalculateRentalCost(int days) => days * BaseDailyRate;
    }
}
