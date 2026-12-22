using System;
using System.Collections.Generic;
using System.Text;

namespace Task_25
{
    internal class Product
    {
        // Товар на складе. Напишите класс Product с полями name, price, quantity.
        // Добавьте методы для изменения количества и расчёта общей стоимости партии.
        // реализовать защиту от дурака.
        readonly string _name;
        private decimal _price;
        private int _quantity;

        public Product(string name, decimal price, int quantity)
        {
            _name = name;
            _price = price;
            _quantity = quantity;
        }

        public void ChangeQuantity(int value)
        {
            if (value < 0)
                return;
            
            _quantity = value;
        }

        public void ChangePrice(decimal value)
        {
            if (value < 0)
                return;

            _price = value;
        }
    }
}
