using System;
using System.Collections.Generic;
using System.Text;

namespace Task_37
{
    internal class Product
    {
        private string _name;
        private decimal _price;
        public string Name {
            get => _name;
            set => _name = (value.Length > 1) ? value : default;
        }
        public decimal Price
        {
            get => _price;
            set => _price = (value >= 0) ? value : 0;
        }
        public Product(decimal price, string name)
        {
            Price = price;
            Name = name;
        }
        public Product()
        {
            Price = 0;
            Name = default;
        }
    }
}
