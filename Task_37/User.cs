using System;
using System.Collections.Generic;
using System.Text;

namespace Task_37
{
    internal abstract class User
    {
        private string _name;
        public string Name
        {
            get => _name;
            set => _name = (value.Length > 1) ? value : default;
        }
        public User(string name)
        { 
            Name = name;
        }
        public abstract void PriceChange(Product product, decimal oldPrice);
    }
}
